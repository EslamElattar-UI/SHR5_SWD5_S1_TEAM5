using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using System.Data;

namespace vitacare.Controllers
{
    public class SalesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SalesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Sales Page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadMedicines();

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
            if (quantity <= 0)
            {
                ModelState.AddModelError(
                    "quantity",
                    "Quantity must be greater than zero.");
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
                        "This medicine requires a prescription.");

                    await transaction.RollbackAsync();
                    await LoadMedicines(medicineId);
                    return View();
                }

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
                        $"Not enough stock. Available quantity: {availableQuantity}");

                    await transaction.RollbackAsync();
                    await LoadMedicines(medicineId);
                    return View();
                }

                if (medicine.StockQuantity < quantity)
                {
                    ModelState.AddModelError(
                        "quantity",
                        "Medicine stock does not match available batch quantities. Please check inventory.");

                    await transaction.RollbackAsync();
                    await LoadMedicines(medicineId);
                    return View();
                }

                var sale = new Sale
                {
                    SaleDate = DateTime.Now,
                    CustomerName = customerName,
                    HasPrescription = hasPrescription,
                    PrescriptionNotes = prescriptionNotes,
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

                // Update total medicine stock
                medicine.StockQuantity -= quantity;

                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["SuccessMessage"] =
                    $"Sale completed successfully. Invoice total: {sale.TotalAmount:N2}";

                return RedirectToAction(nameof(Create));
            }
            catch
            {
                await transaction.RollbackAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "An error occurred while processing the sale.");

                await LoadMedicines(medicineId);
                return View();
            }
        }

        // Load Medicines Dropdown
        private async Task LoadMedicines(int? selectedMedicineId = null)
        {
            var medicines = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.StockQuantity > 0)
                .OrderBy(m => m.Name)
                .ToListAsync();

            ViewBag.Medicines = new SelectList(
                medicines,
                "Id",
                "Name",
                selectedMedicineId);
        }
    }
}