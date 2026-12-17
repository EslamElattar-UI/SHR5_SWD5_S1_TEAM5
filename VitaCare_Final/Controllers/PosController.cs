using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using System.Data;
using Smart_Pharmacy_Management_System.ViewModels.Pos;
using Smart_Pharmacy_Management_System.Services;

namespace Smart_Pharmacy_Management_System.Controllers;

// Role-based access (Cashier / Pharmacist / Admin) is applied by the UI & Roles owner.
// When it lands, add:  [Authorize(Roles = "Cashier,Pharmacist,Admin")]
public class PosController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly PharmacyInventoryService _inventoryService;

    public PosController(ApplicationDbContext context, PharmacyInventoryService inventoryService)
    {
        _context = context;
        _inventoryService = inventoryService;
    }

    /// <summary>
    /// The ONLY place that decides which Medicine property is the selling price.
    /// If the property in Models/Medicine.cs is named differently, change it here.
    /// </summary>
    private static decimal SellingPrice(Medicine m) => m.Price;

    // ------------------------------------------------------------------
    // Page
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index(string? searchString)
    {
        var term = searchString?.Trim();
        ViewBag.SearchString = term ?? string.Empty;

        var query = _context.Medicines
            .AsNoTracking()
            .Include(m => m.Category)
            .Include(m => m.Supplier)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(m =>
                m.Name.Contains(term) ||
                (m.ActiveIngredient != null && m.ActiveIngredient.Contains(term)) ||
                (m.Barcode != null && m.Barcode.Contains(term)));
        }

        var medicines = await query
            .OrderBy(m => m.Name)
            .ThenBy(m => m.ExpiryDate)
            .Take(50)
            .ToListAsync();

        var ids = medicines.Select(m => m.Id).ToList();
        var batchStock = await GetAvailableStockAsync(ids);

        foreach (var med in medicines)
        {
            if (batchStock.TryGetValue(med.Id, out var validQty))
            {
                med.StockQuantity = validQty;
            }
        }

        return View(medicines);
    }

    // ------------------------------------------------------------------
    // 1) Search by name or barcode
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Search(string? q)
    {
        q = q?.Trim();
        if (string.IsNullOrEmpty(q))
            return Json(Array.Empty<MedicineSearchResultDto>());

        var byBarcode = await _context.Medicines.AsNoTracking()
            .Where(m => m.Barcode == q)
            .ToListAsync();

        var medicines = byBarcode.Count > 0
            ? byBarcode
            : await _context.Medicines.AsNoTracking()
                .Where(m => m.Name.Contains(q) || (m.ActiveIngredient != null && m.ActiveIngredient.Contains(q)))
                .OrderBy(m => m.Name)
                .Take(20)
                .ToListAsync();

        return Json(await ToResultsAsync(medicines));
    }

    // ------------------------------------------------------------------
    // 2) Alternatives: same ActiveIngredient, in stock, cheapest first
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Alternatives(int medicineId)
    {
        var medicine = await _context.Medicines.AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == medicineId);
        if (medicine == null)
            return NotFound(new { error = "الدواء غير موجود." });

        var ingredient = medicine.ActiveIngredient?.Trim();
        if (string.IsNullOrEmpty(ingredient))
            return Json(Array.Empty<MedicineSearchResultDto>());

        var lowered = ingredient.ToLower();
        var candidates = await _context.Medicines.AsNoTracking()
            .Where(m => m.Id != medicineId
                        && m.ActiveIngredient != null
                        && m.ActiveIngredient.ToLower() == lowered)
            .ToListAsync();

        var results = (await ToResultsAsync(candidates))
            .Where(r => r.Available > 0)
            .OrderBy(r => r.Price)
            .ToList();

        return Json(results);
    }

    // ------------------------------------------------------------------
    // 3) Drug interactions + prescription (Rx) warnings for the cart
    // ------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Warnings([FromQuery] List<int> ids)
    {
        var distinct = ids.Distinct().ToList();
        return Json(await BuildWarningsAsync(distinct));
    }

    // ------------------------------------------------------------------
    // 4) Checkout: Sale + SaleDetails (per batch, FEFO) + stock deduction
    // ------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest? request)
    {
        var lines = (request?.Items ?? new())
            .Where(i => i.Quantity > 0)
            .GroupBy(i => i.MedicineId)
            .Select(g => new CartLineRequest { MedicineId = g.Key, Quantity = g.Sum(x => x.Quantity) })
            .ToList();

        if (lines.Count == 0)
            return BadRequest(new { error = "السلة فارغة." });

        var ids = lines.Select(l => l.MedicineId).ToList();

        var warnings = await BuildWarningsAsync(ids);
        if (warnings.HasWarnings && !(request?.Acknowledged ?? false))
        {
            return Conflict(new
            {
                error = "يوجد تنبيهات (تداخلات دوائية أو أدوية بروشتة). يجب تأكيدها قبل إتمام البيع.",
                warnings
            });
        }

        await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var medicines = await _context.Medicines
            .Where(m => ids.Contains(m.Id))
            .ToDictionaryAsync(m => m.Id);

        if (medicines.Count != ids.Count)
            return BadRequest(new { error = "أحد الأصناف في السلة غير موجود." });

        var today = DateTime.Today;

        var batches = await _context.MedicineBatches
            .Where(b => ids.Contains(b.MedicineId) && b.Quantity > 0 && b.ExpiryDate >= today)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();

        var batchesByMedicine = batches
            .GroupBy(b => b.MedicineId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var details = new List<SaleDetail>();
        decimal total = 0m;

        foreach (var line in lines)
        {
            var medicine = medicines[line.MedicineId];
            var price = SellingPrice(medicine);
            var medicineBatches = batchesByMedicine.GetValueOrDefault(medicine.Id) ?? new List<MedicineBatch>();

            var available = medicineBatches.Sum(b => b.Quantity);
            if (available < line.Quantity)
            {
                return BadRequest(new
                {
                    error = $"الكمية المتاحة من «{medicine.Name}» هي {available} فقط.",
                    medicineId = medicine.Id
                });
            }

            var remaining = line.Quantity;
            foreach (var batch in medicineBatches)
            {
                if (remaining == 0) break;

                var take = Math.Min(batch.Quantity, remaining);
                batch.Quantity -= take;
                remaining -= take;

                details.Add(new SaleDetail
                {
                    MedicineId = medicine.Id,
                    MedicineBatchId = batch.Id,
                    Quantity = take,
                    UnitPrice = price
                });
                total += take * price;
            }

            await _inventoryService.SyncMedicineFromBatchesAsync(medicine.Id, saveChanges: false);
        }

        var sale = new Sale
        {
            SaleDate = DateTime.Now,
            TotalAmount = total
        };
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        foreach (var d in details)
            d.SaleId = sale.Id;
        _context.SaleDetails.AddRange(details);

        try
        {
            await _context.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { error = "تغيّر المخزون أثناء إتمام العملية. راجع السلة وحاول مرة أخرى." });
        }

        return Ok(new CheckoutResultDto { SaleId = sale.Id, TotalAmount = total });
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    /// <summary>Available (sellable) quantity per medicine = sum of non-expired batch quantities.</summary>
    private async Task<Dictionary<int, int>> GetAvailableStockAsync(List<int> medicineIds)
    {
        var today = DateTime.Today;
        return await _context.MedicineBatches.AsNoTracking()
            .Where(b => medicineIds.Contains(b.MedicineId) && b.Quantity > 0 && b.ExpiryDate >= today)
            .GroupBy(b => b.MedicineId)
            .Select(g => new { MedicineId = g.Key, Qty = g.Sum(b => b.Quantity) })
            .ToDictionaryAsync(x => x.MedicineId, x => x.Qty);
    }

    private async Task<List<MedicineSearchResultDto>> ToResultsAsync(List<Medicine> medicines)
    {
        var stock = await GetAvailableStockAsync(medicines.Select(m => m.Id).ToList());

        return medicines.Select(m => new MedicineSearchResultDto
        {
            Id = m.Id,
            Name = m.Name,
            Barcode = m.Barcode,
            ActiveIngredient = m.ActiveIngredient,
            Price = SellingPrice(m),
            Available = stock.GetValueOrDefault(m.Id, m.StockQuantity),
            RequiresPrescription = m.RequiresPrescription
        }).ToList();
    }

    private async Task<PosWarningsDto> BuildWarningsAsync(List<int> medicineIds)
    {
        var result = new PosWarningsDto();
        if (medicineIds.Count == 0) return result;

        var medicines = await _context.Medicines.AsNoTracking()
            .Where(m => medicineIds.Contains(m.Id))
            .ToListAsync();

        result.PrescriptionItems = medicines
            .Where(m => m.RequiresPrescription)
            .Select(m => new PrescriptionWarningDto { Id = m.Id, Name = m.Name })
            .ToList();

        if (medicineIds.Count < 2) return result;

        var ingredientGroups = medicines
            .Where(m => !string.IsNullOrWhiteSpace(m.ActiveIngredient))
            .GroupBy(m => m.ActiveIngredient!.Trim().ToLower())
            .ToDictionary(g => g.Key, g => g.ToList());

        var ingredients = ingredientGroups.Keys.ToList();
        if (ingredients.Count < 2) return result;

        var allInteractions = await _context.DrugInteractions.AsNoTracking().ToListAsync();

        var matched = allInteractions.Where(d =>
        {
            var a = d.ActiveIngredientA?.Trim().ToLower();
            var b = d.ActiveIngredientB?.Trim().ToLower();
            if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
                return false;

            return ingredients.Contains(a) && ingredients.Contains(b);
        });

        var interactionWarnings = new List<InteractionWarningDto>();
        foreach (var d in matched)
        {
            var a = d.ActiveIngredientA!.Trim().ToLower();
            var b = d.ActiveIngredientB!.Trim().ToLower();

            var medsA = ingredientGroups.GetValueOrDefault(a) ?? new List<Medicine>();
            var medsB = ingredientGroups.GetValueOrDefault(b) ?? new List<Medicine>();

            foreach (var m1 in medsA)
            {
                foreach (var m2 in medsB)
                {
                    if (m1.Id == m2.Id) continue;

                    interactionWarnings.Add(new InteractionWarningDto
                    {
                        Medicine1Id = m1.Id,
                        Medicine1Name = m1.Name,
                        Medicine2Id = m2.Id,
                        Medicine2Name = m2.Name,
                        Severity = d.Severity ?? string.Empty,
                        Description = d.Description ?? string.Empty
                    });
                }
            }
        }

        result.Interactions = interactionWarnings;
        return result;
    }
}