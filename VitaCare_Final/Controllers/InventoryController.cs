using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using Smart_Pharmacy_Management_System.Services;

namespace Smart_Pharmacy_Management_System.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PharmacyInventoryService _inventoryService;

        public InventoryController(ApplicationDbContext context, PharmacyInventoryService inventoryService)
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

            await _inventoryService.EnsureInitialBatchIfNeededAsync(medicine.Id);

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
            var isAr = IsArabic();
            var medicine = await _context.Medicines
                .Include(m => m.SaleDetails)
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            if (medicine.SaleDetails.Any() || medicine.Batches.Any())
            {
                TempData["ErrorMessage"] = isAr
                    ? "لا يمكن حذف هذا الدواء لارتباطه بسجلات مبيعات أو تشغيلات."
                    : "Cannot delete this medicine because it has sales or batch records.";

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
        public async Task<IActionResult> Batches(int? medicineId)
        {
            if (medicineId.HasValue)
            {
                var medicine = await _context.Medicines
                    .Include(m => m.Supplier)
                    .FirstOrDefaultAsync(m => m.Id == medicineId.Value);

                if (medicine == null)
                    return NotFound();

                await _inventoryService.EnsureInitialBatchIfNeededAsync(medicine.Id);

                var batches = await _context.MedicineBatches
                    .Include(b => b.Supplier)
                    .Include(b => b.Medicine)
                        .ThenInclude(m => m!.Supplier)
                    .AsNoTracking()
                    .Where(b => b.MedicineId == medicineId.Value)
                    .OrderBy(b => b.ExpiryDate)
                    .ToListAsync();

                ViewBag.SelectedMedicine = medicine;
                ViewBag.MedicineName = medicine.Name;
                ViewBag.MedicineId = medicine.Id;

                return View(batches);
            }

            var allBatches = await _context.MedicineBatches
                .Include(b => b.Supplier)
                .Include(b => b.Medicine)
                    .ThenInclude(m => m!.Supplier)
                .AsNoTracking()
                .OrderBy(b => b.ExpiryDate)
                .ToListAsync();

            ViewBag.SelectedMedicine = null;
            ViewBag.MedicineName = "All Medicines";
            ViewBag.MedicineId = null;

            return View(allBatches);
        }

        // Display Add Batch Page
        [HttpGet]
        public async Task<IActionResult> CreateBatch(int? medicineId)
        {
            var medicines = await _context.Medicines.OrderBy(m => m.Name).ToListAsync();
            var suppliers = await _context.Suppliers.OrderBy(s => s.Name).ToListAsync();

            if (medicineId.HasValue)
            {
                var medicine = medicines.FirstOrDefault(m => m.Id == medicineId.Value);
                if (medicine == null)
                    return NotFound();

                ViewBag.MedicineName = medicine.Name;
                ViewBag.MedicineId = medicine.Id;
                ViewBag.SelectedMedicineId = medicine.Id;
            }
            else
            {
                ViewBag.MedicineName = null;
                ViewBag.MedicineId = null;
                ViewBag.SelectedMedicineId = null;
            }

            ViewBag.Medicines = new SelectList(medicines, "Id", "Name", medicineId);
            ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name");

            return View();
        }

        // Save New Batch
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBatch(MedicineBatch batch)
        {
            var isAr = IsArabic();
            var normalizedBatch = (batch.BatchNumber ?? string.Empty).Trim();
            batch.BatchNumber = normalizedBatch;

            if (batch.MedicineId <= 0)
            {
                ModelState.AddModelError("MedicineId", isAr
                    ? "يرجى اختيار الدواء."
                    : "Please select a medicine.");
            }

            if (string.IsNullOrWhiteSpace(normalizedBatch))
            {
                ModelState.AddModelError("BatchNumber", isAr
                    ? "رقم التشغيلة مطلوب."
                    : "Batch number is required.");
            }

            if (batch.Quantity <= 0)
            {
                ModelState.AddModelError("Quantity", isAr
                    ? "يجب أن تكون الكمية أكبر من صفر."
                    : "Quantity must be greater than zero.");
            }

            if (batch.ExpiryDate.Date <= DateTime.Today)
            {
                ModelState.AddModelError("ExpiryDate", isAr
                    ? "يجب أن يكون تاريخ الانتهاء في المستقبل."
                    : "Expiry date must be in the future.");
            }

            var medicine = batch.MedicineId > 0
                ? await _context.Medicines.FirstOrDefaultAsync(m => m.Id == batch.MedicineId)
                : null;

            if (batch.MedicineId > 0 && medicine == null)
            {
                return NotFound();
            }

            if (batch.MedicineId > 0 && !string.IsNullOrWhiteSpace(normalizedBatch))
            {
                bool duplicateBatch = await _context.MedicineBatches.AnyAsync(b =>
                    b.MedicineId == batch.MedicineId &&
                    b.BatchNumber.ToLower() == normalizedBatch.ToLower());

                if (duplicateBatch)
                {
                    ModelState.AddModelError("BatchNumber", isAr
                        ? "لا يمكن إضافة نفس الدواء بنفس رقم التشغيلة (Batch) مرة أخرى."
                        : "Cannot add the same medicine with the same batch number again.");
                }
            }

            if (!ModelState.IsValid || medicine == null)
            {
                ViewBag.MedicineName = medicine?.Name;
                ViewBag.MedicineId = medicine?.Id;
                ViewBag.SelectedMedicineId = medicine?.Id;

                ViewBag.Medicines = new SelectList(
                    await _context.Medicines.OrderBy(m => m.Name).ToListAsync(),
                    "Id",
                    "Name",
                    batch.MedicineId);

                ViewBag.Suppliers = new SelectList(
                    await _context.Suppliers.OrderBy(s => s.Name).ToListAsync(),
                    "Id",
                    "Name",
                    batch.SupplierId);

                return View(batch);
            }

            batch.ReceivedDate = DateTime.Now;
            _context.MedicineBatches.Add(batch);
            await _context.SaveChangesAsync();

            await _inventoryService.SyncMedicineFromBatchesAsync(batch.MedicineId);

            TempData["SuccessMessage"] = isAr
                ? "تم إضافة التشغيلة وتحديث المخزون بنجاح."
                : "Medicine batch added successfully.";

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
                await _context.Suppliers.OrderBy(s => s.Name).ToListAsync(),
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
            var isAr = IsArabic();
            var batch = await _context.MedicineBatches
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
                return NotFound();

            if (batch.MedicineId != updatedBatch.MedicineId)
                return BadRequest();

            var normalizedBatch = (updatedBatch.BatchNumber ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(normalizedBatch))
                ModelState.AddModelError("BatchNumber", isAr ? "رقم التشغيلة مطلوب." : "Batch number is required.");

            if (updatedBatch.Quantity < 0)
                ModelState.AddModelError("Quantity", isAr ? "لا يمكن أن تكون الكمية سالبة." : "Quantity cannot be negative.");

            if (updatedBatch.UnitCost < 0)
                ModelState.AddModelError("UnitCost", isAr ? "لا يمكن أن يكون سعر التكلفة سالباً." : "Unit cost cannot be negative.");

            if (!string.IsNullOrWhiteSpace(normalizedBatch))
            {
                bool duplicateBatch = await _context.MedicineBatches.AnyAsync(b =>
                    b.Id != id &&
                    b.MedicineId == batch.MedicineId &&
                    b.BatchNumber.ToLower() == normalizedBatch.ToLower());

                if (duplicateBatch)
                {
                    ModelState.AddModelError("BatchNumber", isAr
                        ? "يوجد تشغيلة أخرى لنفس الدواء بهذا الرقم."
                        : "Another batch for this medicine already uses this batch number.");
                }
            }

            var medicine = await _context.Medicines
                .FirstOrDefaultAsync(m => m.Id == batch.MedicineId);

            if (medicine == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.MedicineName = medicine.Name;
                ViewBag.Suppliers = new SelectList(
                    await _context.Suppliers.OrderBy(s => s.Name).ToListAsync(),
                    "Id",
                    "Name",
                    updatedBatch.SupplierId);

                return View(updatedBatch);
            }

            batch.BatchNumber = normalizedBatch;
            batch.ExpiryDate = updatedBatch.ExpiryDate;
            batch.Quantity = updatedBatch.Quantity;
            batch.UnitCost = updatedBatch.UnitCost;
            batch.SupplierId = updatedBatch.SupplierId;

            await _context.SaveChangesAsync();
            await _inventoryService.SyncMedicineFromBatchesAsync(batch.MedicineId);

            TempData["SuccessMessage"] = isAr ? "تم تعديل التشغيلة بنجاح." : "Batch updated successfully.";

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
            var isAr = IsArabic();
            var batch = await _context.MedicineBatches
                .FirstOrDefaultAsync(b => b.Id == id);

            if (batch == null)
            {
                return NotFound();
            }

            bool isUsedInSales = await _context.SaleDetails
                .AnyAsync(sd => sd.MedicineBatchId == id);

            if (isUsedInSales)
            {
                TempData["ErrorMessage"] = isAr
                    ? "لا يمكن حذف هذه التشغيلة لأنها مرتبطة بعمليات بيع."
                    : "This batch cannot be deleted because it is linked to sales.";

                return RedirectToAction(nameof(Batches),
                    new { medicineId = batch.MedicineId });
            }

            var medicineId = batch.MedicineId;
            _context.MedicineBatches.Remove(batch);
            await _context.SaveChangesAsync();

            await _inventoryService.SyncMedicineFromBatchesAsync(medicineId);

            TempData["SuccessMessage"] = isAr ? "تم حذف التشغيلة بنجاح." : "Batch deleted successfully.";

            return RedirectToAction(nameof(Batches),
                new { medicineId });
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