using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;
using Smart_Pharmacy_Management_System.Services;

namespace Smart_Pharmacy_Management_System.Controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PharmacyInventoryService _inventoryService;

        public PurchasesController(ApplicationDbContext context , PharmacyInventoryService inventoryService)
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

        public async Task<IActionResult> Index()
        {
            var purchases = await _context.PurchaseInvoices
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            var itemCounts = purchases.ToDictionary(
                p => p.Id,
                p => p.Items?.Count ?? 0
            );

            var computedTotals = purchases.ToDictionary(
                p => p.Id,
                p =>
                {
                    var itemsSum = p.Items?.Sum(i => i.Quantity * i.UnitCost) ?? 0m;
                    return itemsSum > 0m ? itemsSum : p.TotalAmount;
                }
            );

            ViewBag.ItemCounts = itemCounts;
            ViewBag.ComputedTotals = computedTotals;

            return View(purchases);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var invoice = await _context.PurchaseInvoices
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Medicine)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        public IActionResult Create()
        {
            ViewBag.Suppliers = new SelectList(_context.Suppliers.OrderBy(s => s.Name), "Id", "Name");
            ViewBag.Medicines = new SelectList(_context.Medicines.OrderBy(m => m.Name), "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseInvoice invoice)
        {
            var isAr = IsArabic();

            if (invoice.Items == null || !invoice.Items.Any())
            {
                ModelState.AddModelError("", isAr
                    ? "يرجى إضافة صنف واحد على الأقل إلى الفاتورة."
                    : "Please add at least one item to the invoice.");
            }
            else
            {
                // تنظيف رقم الباتش ومنع تكرار نفس الدواء بنفس رقم الباتش داخل الفاتورة نفسها
                var seenMedBatches = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in invoice.Items)
                {
                    item.BatchNumber = (item.BatchNumber ?? string.Empty).Trim();
                    var batchKey = $"{item.MedicineId}::{item.BatchNumber}";

                    if (item.MedicineId > 0 && !string.IsNullOrWhiteSpace(item.BatchNumber))
                    {
                        if (!seenMedBatches.Add(batchKey))
                        {
                            ModelState.AddModelError("", isAr
                                ? $"لا يمكن إضافة نفس الدواء برقم تشغيلة مكرر ({item.BatchNumber}) في نفس الفاتورة."
                                : $"Cannot add the same medicine with duplicate batch number ({item.BatchNumber}) in the same invoice.");
                            break;
                        }
                    }
                }
            }

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    invoice.TotalAmount = invoice.Items!.Sum(i => i.Quantity * i.UnitCost);
                    _context.PurchaseInvoices.Add(invoice);
                    await _context.SaveChangesAsync();

                    foreach (var item in invoice.Items!)
                    {
                        var medicine = await _context.Medicines.FindAsync(item.MedicineId);
                        if (medicine == null)
                        {
                            throw new Exception(isAr
                                ? $"الدواء برقم {item.MedicineId} غير موجود."
                                : $"Medicine with ID {item.MedicineId} was not found.");
                        }

                        medicine.StockQuantity += item.Quantity;

                        var normalizedBatch = (item.BatchNumber ?? string.Empty).Trim();
                        var existingBatch = await _context.MedicineBatches.FirstOrDefaultAsync(b =>
                            b.MedicineId == item.MedicineId &&
                            b.BatchNumber.ToLower() == normalizedBatch.ToLower() &&
                            b.ExpiryDate.Date == item.ExpiryDate.Date);

                        if (existingBatch != null)
                        {
                            existingBatch.Quantity += item.Quantity;
                            existingBatch.UnitCost = item.UnitCost;
                            if (invoice.SupplierId > 0)
                            {
                                existingBatch.SupplierId = invoice.SupplierId;
                            }
                        }
                        else
                        {
                            var newBatch = new MedicineBatch
                            {
                                MedicineId = item.MedicineId,
                                BatchNumber = normalizedBatch,
                                ExpiryDate = item.ExpiryDate,
                                Quantity = item.Quantity,
                                UnitCost = item.UnitCost,
                                ReceivedDate = invoice.InvoiceDate == default ? DateTime.Now : invoice.InvoiceDate,
                                SupplierId = invoice.SupplierId
                            };
                            _context.MedicineBatches.Add(newBatch);
                        }
                    }

                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["SuccessMessage"] = isAr
                        ? "تم حفظ فاتورة الشراء وتحديث المخزون بنجاح."
                        : "Purchase invoice saved and stock updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", isAr
                        ? $"حدث خطأ أثناء حفظ الفاتورة: {ex.Message}"
                        : $"Error saving invoice: {ex.Message}");
                }
            }

            ViewBag.Suppliers = new SelectList(_context.Suppliers.OrderBy(s => s.Name), "Id", "Name", invoice.SupplierId);
            ViewBag.Medicines = new SelectList(_context.Medicines.OrderBy(m => m.Name), "Id", "Name");
            return View(invoice);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var invoice = await _context.PurchaseInvoices
                .AsNoTracking()
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var isAr = IsArabic();
            var invoice = await _context.PurchaseInvoices.FindAsync(id);
            if (invoice != null)
            {
                _context.PurchaseInvoices.Remove(invoice);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = isAr
                    ? "تم حذف فاتورة الشراء بنجاح."
                    : "Purchase invoice deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}