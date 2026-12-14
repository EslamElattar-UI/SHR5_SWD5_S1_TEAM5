using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using project_course.Data;
using project_course.Models;

namespace project_course.controllers
{
    public class PurchasesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchasesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var purchases = _context.PurchaseInvoices
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.Id);

            return View(await purchases.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var invoice = await _context.PurchaseInvoices
                .Include(p => p.Supplier)
                .Include(p => p.Items)
                    .ThenInclude(i => i.Medicine)
                .Include(p => p.Items)
                    .ThenInclude(i => i.MedicineBatch)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        public IActionResult Create()
        {
            ViewBag.Suppliers = new SelectList(_context.Suppliers, "Id", "Name");
            ViewBag.Medicines = new SelectList(_context.Medicines, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseInvoice invoice)
        {
            if (invoice.Items == null || !invoice.Items.Any())
            {
                ModelState.AddModelError("", "Please add at least one item to the invoice.");
            }

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    invoice.TotalAmount = invoice.Items.Sum(i => i.Quantity * i.UnitCost);
                    _context.PurchaseInvoices.Add(invoice);
                    await _context.SaveChangesAsync();

                    foreach (var item in invoice.Items)
                    {
                        var medicine = await _context.Medicines.FindAsync(item.MedicineId);
                        if (medicine == null)
                        {
                            throw new Exception($"Medicine with ID {item.MedicineId} was not found.");
                        }

                        medicine.StockQuantity += item.Quantity;

                        var existingBatch = await _context.MedicineBatches.FirstOrDefaultAsync(b =>
                            b.MedicineId == item.MedicineId &&
                            b.BatchNumber == item.BatchNumber &&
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
                                BatchNumber = item.BatchNumber,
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

                    TempData["SuccessMessage"] = "Purchase invoice saved and stock updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", $"Error saving invoice: {ex.Message}");
                }
            }

            ViewBag.Suppliers = new SelectList(_context.Suppliers, "Id", "Name", invoice.SupplierId);
            ViewBag.Medicines = new SelectList(_context.Medicines, "Id", "Name");
            return View(invoice);
        
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var invoice = await _context.PurchaseInvoices
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (invoice == null)
                return NotFound();

            return View(invoice);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var invoice = await _context.PurchaseInvoices.FindAsync(id);
            if (invoice != null)
            {
                _context.PurchaseInvoices.Remove(invoice);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Purchase invoice deleted successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
