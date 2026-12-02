using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;

namespace vitacare.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Display Medicines and Search
        public async Task<IActionResult> Index(string searchString)
        {
            var medicines = _context.Medicines
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                searchString = searchString.Trim();

                medicines = medicines.Where(m =>
                    m.Name.Contains(searchString) ||
                    (m.Barcode != null && m.Barcode.Contains(searchString)) ||
                    m.ActiveIngredient.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            return View(await medicines.ToListAsync());
        }

        // Display Create Page
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdowns();
            return View();
        }

        // Save New Medicine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine medicine)
        {
            if (!ModelState.IsValid)
            {
                await LoadDropdowns(medicine.CategoryId, medicine.SupplierId);
                return View(medicine);
            }

            _context.Medicines.Add(medicine);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Edit Page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine == null)
                return NotFound();

            await LoadDropdowns(medicine.CategoryId, medicine.SupplierId);
            return View(medicine);
        }

        // Save Edited Medicine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine)
        {
            if (id != medicine.Id)
                return NotFound();

            if (!ModelState.IsValid)
            {
                await LoadDropdowns(medicine.CategoryId, medicine.SupplierId);
                return View(medicine);
            }

            var existingMedicine = await _context.Medicines.FindAsync(id);

            if (existingMedicine == null)
                return NotFound();

            existingMedicine.Name = medicine.Name;
            existingMedicine.Barcode = medicine.Barcode;
            existingMedicine.ActiveIngredient = medicine.ActiveIngredient;
            existingMedicine.Price = medicine.Price;
            existingMedicine.StockQuantity = medicine.StockQuantity;
            existingMedicine.ReorderLevel = medicine.ReorderLevel;
            existingMedicine.ExpiryDate = medicine.ExpiryDate;
            existingMedicine.RequiresPrescription = medicine.RequiresPrescription;
            existingMedicine.CategoryId = medicine.CategoryId;
            existingMedicine.SupplierId = medicine.SupplierId;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Delete Confirmation Page
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var medicine = await _context.Medicines
                .Include(m => m.SaleDetails)
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            return View(medicine);
        }

        // Delete Medicine
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicine = await _context.Medicines
                .Include(m => m.SaleDetails)
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            if (medicine.SaleDetails.Any() || medicine.Batches.Any())
            {
                TempData["ErrorMessage"] =
                    "Cannot delete this medicine because it has sales or batch records.";

                return RedirectToAction(nameof(Index));
            }

            _context.Medicines.Remove(medicine);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Display Expiring and Expired Medicines
        public async Task<IActionResult> ExpiryAlerts()
        {
            var alertDate = DateTime.Today.AddDays(30);

            var medicines = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.ExpiryDate <= alertDate)
                .OrderBy(m => m.ExpiryDate)
                .ToListAsync();

            return View(medicines);
        }

        // Display Medicines with Low Stock
        public async Task<IActionResult> LowStock()
        {
            var lowStockMedicines = await _context.Medicines
                .AsNoTracking()
                .Where(m => m.StockQuantity <= m.ReorderLevel)
                .ToListAsync();

            return View(lowStockMedicines);
        }

        // Display Medicine Batches
        public async Task<IActionResult> Batches(int medicineId)
        {
            var medicine = await _context.Medicines
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == medicineId);

            if (medicine == null)
                return NotFound();

            var batches = await _context.MedicineBatches
                .AsNoTracking()
                .Where(b => b.MedicineId == medicineId)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();

            ViewBag.MedicineName = medicine.Name;
            ViewBag.MedicineId = medicine.Id;

            return View(batches);
        }
        // Display Add Batch Page
        [HttpGet]
        public async Task<IActionResult> CreateBatch(int medicineId)
        {
            var medicine = await _context.Medicines.FindAsync(medicineId);

            if (medicine == null)
            {
                return NotFound();
            }

            ViewBag.MedicineName = medicine.Name;
            ViewBag.MedicineId = medicine.Id;

            ViewBag.Suppliers = new SelectList(
                await _context.Suppliers.ToListAsync(),
                "Id",
                "Name");

            return View();
        }

        // Save New Batch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBatch(MedicineBatch batch)
        {
            if (batch.Quantity <= 0)
            {
                ModelState.AddModelError("Quantity", "Quantity must be greater than zero.");
            }

            if (batch.ExpiryDate.Date <= DateTime.Today)
            {
                ModelState.AddModelError("ExpiryDate", "Expiry date must be in the future.");
            }

            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == batch.MedicineId);

            if (medicine == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.MedicineName = medicine.Name;
                ViewBag.MedicineId = medicine.Id;

                ViewBag.Suppliers = new SelectList(
                    await _context.Suppliers.ToListAsync(),
                    "Id",
                    "Name",
                    batch.SupplierId);

                return View(batch);
            }

            batch.ReceivedDate = DateTime.Now;

            _context.MedicineBatches.Add(batch);

            medicine.StockQuantity += batch.Quantity;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Medicine batch added successfully.";

            return RedirectToAction(nameof(Batches), new { medicineId = batch.MedicineId });
        }
        // Display Edit Batch Page
        [HttpGet]
        public async Task<IActionResult> EditBatch(int id)
        {
            var batch = await _context.MedicineBatches
                .Include(b => b.Medicine)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
                return NotFound();

            ViewBag.MedicineName = batch.Medicine?.Name;
            ViewBag.Suppliers = new SelectList(
                await _context.Suppliers.ToListAsync(),
                "Id",
                "Name",
                batch.SupplierId);

            return View(batch);
        }

        // Save Edited Batch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditBatch(int id, MedicineBatch updatedBatch)
        {
            var batch = await _context.MedicineBatches
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
                return NotFound();

            if (batch.MedicineId != updatedBatch.MedicineId)
                return BadRequest();

            if (updatedBatch.Quantity < 0)
                ModelState.AddModelError("Quantity", "Quantity cannot be negative.");

            if (updatedBatch.UnitCost < 0)
                ModelState.AddModelError("UnitCost", "Unit cost cannot be negative.");

            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == batch.MedicineId);

            if (medicine == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.MedicineName = medicine.Name;
                ViewBag.Suppliers = new SelectList(
                    await _context.Suppliers.ToListAsync(),
                    "Id",
                    "Name",
                    updatedBatch.SupplierId);

                return View(updatedBatch);
            }

            // Calculate quantity difference
            int quantityDifference = updatedBatch.Quantity - batch.Quantity;

            // Update medicine stock
            medicine.StockQuantity += quantityDifference;

            // Update batch information
            batch.BatchNumber = updatedBatch.BatchNumber;
            batch.ExpiryDate = updatedBatch.ExpiryDate;
            batch.Quantity = updatedBatch.Quantity;
            batch.UnitCost = updatedBatch.UnitCost;
            batch.SupplierId = updatedBatch.SupplierId;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Batch updated successfully.";

            return RedirectToAction(nameof(Batches), new
            {
                medicineId = batch.MedicineId
            });
        }
        // Delete Medicine Batch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteBatch(int id)
        {
            var batch = await _context.MedicineBatches
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
            {
                return NotFound();
            }

            // Prevent deleting a batch used in sales
            bool isUsedInSales = await _context.SaleDetails
                .AnyAsync(sd => sd.MedicineBatchId == id);

            if (isUsedInSales)
            {
                TempData["ErrorMessage"] =
                    "This batch cannot be deleted because it is linked to sales.";

                return RedirectToAction(nameof(Batches),
                    new { medicineId = batch.MedicineId });
            }

            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == batch.MedicineId);

            if (medicine == null)
            {
                return NotFound();
            }

            // Update total medicine stock
            medicine.StockQuantity -= batch.Quantity;

            // Delete batch
            _context.MedicineBatches.Remove(batch);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Batch deleted successfully.";

            return RedirectToAction(nameof(Batches),
                new { medicineId = batch.MedicineId });
        }
        // Display Expired and Expiring Soon Batches
        public async Task<IActionResult> BatchExpiryAlerts()
        {
            var today = DateTime.Today;
            var alertDate = today.AddDays(30);

            var batches = await _context.MedicineBatches
                .Include(b => b.Medicine)
                .AsNoTracking()
                .Where(b =>
                    b.Quantity > 0 &&
                    b.ExpiryDate.Date <= alertDate)
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();

            return View(batches);
        }
        // Load Categories and Suppliers
        private async Task LoadDropdowns(
            int? categoryId = null,
            int? supplierId = null)
        {
            ViewBag.Categories = new SelectList(
                await _context.Categories.ToListAsync(),
                "Id",
                "Name",
                categoryId);

            ViewBag.Suppliers = new SelectList(
                await _context.Suppliers.ToListAsync(),
                "Id",
                "Name",
                supplierId);
        }
    }
}