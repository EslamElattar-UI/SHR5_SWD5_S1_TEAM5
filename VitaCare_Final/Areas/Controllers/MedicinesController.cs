using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using Smart_Pharmacy_Management_System.Services;

namespace Smart_Pharmacy_Management_System.Controllers
{
    public class MedicinesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PharmacyInventoryService _inventoryService;

        public MedicinesController(ApplicationDbContext context, PharmacyInventoryService inventoryService)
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

        private static string? GetBatchValue(Medicine medicine)
        {
            var batchProp = typeof(Medicine).GetProperty("BatchNumber")
                            ?? typeof(Medicine).GetProperty("BatchNo")
                            ?? typeof(Medicine).GetProperty("Batch");
            return batchProp?.GetValue(medicine)?.ToString()?.Trim();
        }

        private async Task<bool> IsDuplicateNameAndBatchAsync(string? name, string? batch, int? excludeId = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                return false;

            var normalizedName = name.Trim().ToLowerInvariant();
            var batchProp = typeof(Medicine).GetProperty("BatchNumber")
                            ?? typeof(Medicine).GetProperty("BatchNo")
                            ?? typeof(Medicine).GetProperty("Batch");

            var sameNameItems = await _context.Medicines
                .Where(m => (!excludeId.HasValue || m.Id != excludeId.Value) &&
                            m.Name.ToLower() == normalizedName)
                .ToListAsync();

            if (!sameNameItems.Any())
                return false;

            if (batchProp != null)
            {
                var normalizedBatch = (batch ?? string.Empty).Trim().ToLowerInvariant();
                if (string.IsNullOrEmpty(normalizedBatch))
                    return false;

                return sameNameItems.Any(m =>
                {
                    var existingBatch = (batchProp.GetValue(m)?.ToString() ?? string.Empty).Trim().ToLowerInvariant();
                    return existingBatch == normalizedBatch;
                });
            }

            return true;
        }

        // GET: Medicines
        public async Task<IActionResult> Index(string? search, string? searchString)
        {
            var term = (search ?? searchString)?.Trim();
            ViewBag.Search = term;
            ViewData["CurrentFilter"] = term;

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
                    (m.Barcode != null && m.Barcode.Contains(term)) ||
                    (m.Category != null && m.Category.Name.Contains(term)) ||
                    (m.Supplier != null && m.Supplier.Name.Contains(term)));
            }

            var medicines = await query
                .OrderBy(m => m.Name)
                .ThenBy(m => m.ExpiryDate)
                .ToListAsync();

            return View(medicines);
        }

        // GET: Medicines/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            return View(medicine);
        }

        // GET: Medicines/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();

            var model = new Medicine
            {
                ExpiryDate = DateTime.Today.AddYears(1),
                ReorderLevel = 10
            };

            return View(model);
        }

        // POST: Medicines/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine medicine)
        {
            var isAr = IsArabic();
            var batchValue = GetBatchValue(medicine);

            if (await IsDuplicateNameAndBatchAsync(medicine.Name, batchValue))
            {
                ModelState.AddModelError(string.Empty, isAr
                    ? "لا يمكن إضافة نفس اسم الدواء بنفس رقم الباتش (Batch) مرة أخرى."
                    : "Cannot add the same medicine name with the same batch number again.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(medicine);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = isAr ? "تم إضافة الدواء بنجاح." : "Medicine added successfully.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(medicine.CategoryId, medicine.SupplierId);
            return View(medicine);
        }

        // GET: Medicines/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines.FindAsync(id);
            if (medicine == null)
                return NotFound();

            await PopulateDropdownsAsync(medicine.CategoryId, medicine.SupplierId);
            return View(medicine);
        }

        // POST: Medicines/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine medicine)
        {
            if (id != medicine.Id)
                return NotFound();

            var isAr = IsArabic();
            var batchValue = GetBatchValue(medicine);

            if (await IsDuplicateNameAndBatchAsync(medicine.Name, batchValue, medicine.Id))
            {
                ModelState.AddModelError(string.Empty, isAr
                    ? "يوجد دواء آخر بنفس الاسم ونفس رقم الباتش (Batch)."
                    : "Another medicine already exists with the same name and batch number.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicine);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = isAr ? "تم تعديل بيانات الدواء بنجاح." : "Medicine updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await MedicineExistsAsync(medicine.Id))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(medicine.CategoryId, medicine.SupplierId);
            return View(medicine);
        }

        // GET: Medicines/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var medicine = await _context.Medicines
                .Include(m => m.Category)
                .Include(m => m.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (medicine == null)
                return NotFound();

            return View(medicine);
        }

        // POST: Medicines/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var isAr = IsArabic();
            var medicine = await _context.Medicines.FindAsync(id);

            if (medicine != null)
            {
                try
                {
                    _context.Medicines.Remove(medicine);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = isAr ? "تم حذف الدواء بنجاح." : "Medicine deleted successfully.";
                }
                catch (DbUpdateException)
                {
                    TempData["ErrorMessage"] = isAr
                        ? "لا يمكن حذف هذا الدواء لارتباطه بتشغيلات أو فواتير."
                        : "Cannot delete this medicine because it is linked to batches or invoices.";
                }
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedCategoryId = null, int? selectedSupplierId = null)
        {
            var categories = await _context.Categories
                .OrderBy(c => c.Name)
                .ToListAsync();

            var suppliers = await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();

            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedCategoryId);
            ViewBag.Suppliers = new SelectList(suppliers, "Id", "Name", selectedSupplierId);
        }

        private Task<bool> MedicineExistsAsync(int id)
        {
            return _context.Medicines.AnyAsync(m => m.Id == id);
        }
    }
}