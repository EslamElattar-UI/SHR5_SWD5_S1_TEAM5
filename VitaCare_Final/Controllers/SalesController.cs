using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using Smart_Pharmacy_Management_System.Services;
using System.Data;

namespace Smart_Pharmacy_Management_System.Controllers
{
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PharmacyInventoryService _inventoryService;

        public SalesController(ApplicationDbContext context, PharmacyInventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        private bool IsArabic()
        {
            var cookieLang = Request.Cookies["PharmaLang"]?.Trim().ToLowerInvariant();
            if (!string.IsNullOrEmpty(cookieLang))
                return cookieLang.StartsWith("ar");

            return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName
                .Equals("ar", StringComparison.OrdinalIgnoreCase);
        }

        // Display Sales Invoices List
        [HttpGet]
        public async Task<IActionResult> Index(string? searchString)
        {
            var term = searchString?.Trim();
            ViewBag.SearchString = term ?? string.Empty;

            var query = _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Medicine)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(term))
            {
                if (int.TryParse(term, out int saleId))
                {
                    query = query.Where(s =>
                        s.Id == saleId ||
                        (s.CustomerName != null && s.CustomerName.Contains(term)));
                }
                else
                {
                    query = query.Where(s =>
                        (s.CustomerName != null && s.CustomerName.Contains(term)) ||
                        s.SaleDetails.Any(d => d.Medicine != null && d.Medicine.Name.Contains(term)));
                }
            }

            var sales = await query
                .OrderByDescending(s => s.SaleDate)
                .ThenByDescending(s => s.Id)
                .ToListAsync();

            return View(sales);
        }

        // Display Single Sale Invoice Details
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var sale = await _context.Sales
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.Medicine)
                .Include(s => s.SaleDetails)
                    .ThenInclude(d => d.MedicineBatch)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sale == null)
                return NotFound();

            return View(sale);
        }

        // Display Sales Page
        [HttpGet]
        public async Task<IActionResult> Create(int? medicineId = null)
        {
            await LoadMedicines(medicineId);

            return View();
        }

        // Process Sale Using FEFO
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int medicineId,
            int quantity,
            string? customerName,
            bool hasPrescription,
            string? prescriptionNotes)
        {
            var isAr = IsArabic();

            if (medicineId <= 0)
            {
                ModelState.AddModelError(
                    "medicineId",
                    isAr ? "يرجى اختيار الدواء." : "Please select a medicine.");
            }

            if (quantity <= 0)
            {
                ModelState.AddModelError(
                    "quantity",
                    isAr ? "يجب أن تكون الكمية أكبر من صفر." : "Quantity must be greater than zero.");
            }

            if (!ModelState.IsValid)
            {
                await LoadMedicines(medicineId);
                return View();
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            try
            {
                var medicine = await _context.Medicines
                    .FirstOrDefaultAsync(m => m.Id == medicineId);

                if (medicine == null)
                {
                    await transaction.RollbackAsync();
                    return NotFound();
                }

                if (medicine.RequiresPrescription && !hasPrescription)
                {
                    ModelState.AddModelError(
                        "hasPrescription",
                        isAr ? "هذا الدواء يتطلب روشتة طبية." : "This medicine requires a prescription.");

                    await transaction.RollbackAsync();
                    await LoadMedicines(medicineId);
                    return View();
                }

                await _inventoryService.EnsureInitialBatchIfNeededAsync(medicine.Id, saveChanges: false);

                // Get available, non-expired batches ordered by FEFO
                var batches = await _context.MedicineBatches
                    .Where(b =>
                        b.MedicineId == medicineId &&
                        b.Quantity > 0 &&
                        b.ExpiryDate >= DateTime.Today)
                    .OrderBy(b => b.ExpiryDate)
                    .ThenBy(b => b.ReceivedDate)
                    .ToListAsync();

                int availableQuantity = batches.Sum(b => b.Quantity);

                if (availableQuantity < quantity)
                {
                    ModelState.AddModelError(
                        "quantity",
                        isAr
                            ? $"الكمية غير كافية في المخزون. المتاح حالياً: {availableQuantity}"
                            : $"Not enough stock. Available quantity: {availableQuantity}");

                    await transaction.RollbackAsync();
                    await LoadMedicines(medicineId);
                    return View();
                }

                var sale = new Sale
                {
                    SaleDate = DateTime.Now,
                    CustomerName = string.IsNullOrWhiteSpace(customerName) ? null : customerName.Trim(),
                    HasPrescription = hasPrescription,
                    PrescriptionNotes = string.IsNullOrWhiteSpace(prescriptionNotes) ? null : prescriptionNotes.Trim(),
                    TotalAmount = 0
                };

                int remainingQuantity = quantity;

                // FEFO: consume the nearest expiry date first
                foreach (var batch in batches)
                {
                    if (remainingQuantity == 0)
                        break;

                    int quantityToTake = Math.Min(
                        batch.Quantity,
                        remainingQuantity);

                    batch.Quantity -= quantityToTake;

                    sale.SaleDetails.Add(new SaleDetail
                    {
                        MedicineId = medicine.Id,
                        MedicineBatchId = batch.Id,
                        Quantity = quantityToTake,
                        UnitPrice = medicine.Price
                    });

                    sale.TotalAmount += quantityToTake * medicine.Price;

                    remainingQuantity -= quantityToTake;
                }

                _context.Sales.Add(sale);
                await _context.SaveChangesAsync();

                await _inventoryService.SyncMedicineFromBatchesAsync(medicine.Id, saveChanges: true);
                await transaction.CommitAsync();

                TempData["SuccessMessage"] = isAr
                    ? $"تم إصدار الفاتورة #{sale.Id} بنجاح. إجمالي الفاتورة: {sale.TotalAmount:N2}"
                    : $"Invoice #{sale.Id} completed successfully. Total: {sale.TotalAmount:N2}";

                return RedirectToAction(nameof(Details), new { id = sale.Id });
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    isAr
                        ? "حدث خطأ أثناء تنفيذ عملية البيع."
                        : "An error occurred while processing the sale.");

                await LoadMedicines(medicineId);
                return View();
            }
        }

        // Load Medicines Dropdown (Alphabetical first, then nearest expiry date)
        private async Task LoadMedicines(int? selectedMedicineId = null)
        {
            var medicines = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.StockQuantity > 0)
                .OrderBy(m => m.Name)
                .ThenBy(m => m.ExpiryDate)
                .ToListAsync();

            ViewBag.Medicines = new SelectList(
                medicines,
                "Id",
                "Name",
                selectedMedicineId);

            ViewBag.MedicinePrices = medicines.ToDictionary(
                m => m.Id.ToString(),
                m => m.Price.ToString("0.00", CultureInfo.InvariantCulture));

            ViewBag.MedicineExpiries = medicines.ToDictionary(
                m => m.Id.ToString(),
                m => m.ExpiryDate.ToString("yyyy-MM-dd"));
        }
    }
}