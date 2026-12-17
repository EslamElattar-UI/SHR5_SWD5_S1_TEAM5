using Microsoft.EntityFrameworkCore;
using Smart_Pharmacy_Management_System.Data;
using Smart_Pharmacy_Management_System.Models;

namespace Smart_Pharmacy_Management_System.Services
{
    public class PharmacyInventoryService
    {
        private readonly ApplicationDbContext _context;

        public PharmacyInventoryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public static bool IsExpired(DateTime expiryDate, DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.Today).Date;
            return expiryDate.Date < today;
        }

        public static bool IsExpiringSoon(DateTime expiryDate, int days = 30, DateTime? referenceDate = null)
        {
            var today = (referenceDate ?? DateTime.Today).Date;
            return !IsExpired(expiryDate, today) && expiryDate.Date <= today.AddDays(days);
        }

        /// <summary>
        /// ينشئ تشغيلة افتتاحية تلقائياً إذا كان للدواء رصيد بدون تشغيلات مسجلة
        /// </summary>
        public async Task EnsureInitialBatchIfNeededAsync(int medicineId, bool saveChanges = true)
        {
            var medicine = await _context.Medicines
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == medicineId);

            if (medicine == null || medicine.StockQuantity <= 0 || medicine.Batches.Any())
                return;

            var expiry = medicine.ExpiryDate.Date > DateTime.Today
                ? medicine.ExpiryDate.Date
                : DateTime.Today.AddMonths(6);

            var supplierId = medicine.SupplierId > 0
     ? (int?)medicine.SupplierId
     : await _context.Suppliers
         .OrderBy(s => s.Id)
         .Select(s => (int?)s.Id)
         .FirstOrDefaultAsync();

            var initialBatch = new MedicineBatch
            {
                MedicineId = medicine.Id,
                BatchNumber = $"INIT-{medicine.Id:000}",
                Quantity = medicine.StockQuantity,
                UnitCost = medicine.Price,
                ExpiryDate = expiry,
                ReceivedDate = DateTime.Now,
                SupplierId = supplierId
            };

            _context.MedicineBatches.Add(initialBatch);

            if (saveChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// يزامن رصيد الدواء وأقرب تاريخ صلاحية غير منتهية من جدول التشغيلات (MedicineBatches)
        /// </summary>
        public async Task SyncMedicineFromBatchesAsync(int medicineId, bool saveChanges = true)
        {
            var medicine = await _context.Medicines
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == medicineId);

            if (medicine == null)
                return;

            if (!medicine.Batches.Any() && medicine.StockQuantity > 0)
            {
                await EnsureInitialBatchIfNeededAsync(medicineId, saveChanges: false);
                medicine = await _context.Medicines
                    .Include(m => m.Batches)
                    .FirstOrDefaultAsync(m => m.Id == medicineId);

                if (medicine == null)
                    return;
            }

            var today = DateTime.Today;
            var validBatches = medicine.Batches
                .Where(b => b.Quantity > 0 && b.ExpiryDate.Date >= today)
                .OrderBy(b => b.ExpiryDate)
                .ToList();

            medicine.StockQuantity = validBatches.Sum(b => b.Quantity);

            if (validBatches.Any())
            {
                medicine.ExpiryDate = validBatches.First().ExpiryDate;
            }
            else if (medicine.Batches.Any())
            {
                medicine.ExpiryDate = medicine.Batches
                    .OrderByDescending(b => b.ExpiryDate)
                    .First().ExpiryDate;
            }

            if (saveChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// يصرف كمية من دواء معين بنظام FEFO (الأقرب انتهاءً أولاً) ويحدّث رصيد الدواء تلقائياً
        /// </summary>
        public async Task<(bool Success, string Message, List<(int? BatchId, int Quantity, decimal UnitPrice)> Allocations)> DispenseFefoAsync(
            int medicineId,
            int requestedQuantity,
            bool saveChanges = true)
        {
            var allocations = new List<(int? BatchId, int Quantity, decimal UnitPrice)>();

            if (requestedQuantity <= 0)
            {
                return (false, "الكمية المطلوبة يجب أن تكون أكبر من صفر.", allocations);
            }

            var medicine = await _context.Medicines
                .Include(m => m.Batches)
                .FirstOrDefaultAsync(m => m.Id == medicineId);

            if (medicine == null)
            {
                return (false, "الصنف الدوائي غير موجود.", allocations);
            }

            var today = DateTime.Today;
            var availableBatches = medicine.Batches
                .Where(b => b.Quantity > 0 && b.ExpiryDate.Date >= today)
                .OrderBy(b => b.ExpiryDate)
                .ThenBy(b => b.Id)
                .ToList();

            int totalAvailable = availableBatches.Sum(b => b.Quantity);
            if (totalAvailable < requestedQuantity)
            {
                return (false, $"الرصيد الصالح المتاح للصنف ({medicine.Name}) هو {totalAvailable} وحدة فقط.", allocations);
            }

            int remaining = requestedQuantity;
            foreach (var batch in availableBatches)
            {
                if (remaining <= 0)
                    break;

                int take = Math.Min(batch.Quantity, remaining);
                batch.Quantity -= take;
                remaining -= take;

                allocations.Add((batch.Id, take, medicine.Price));
            }

            await SyncMedicineFromBatchesAsync(medicine.Id, saveChanges: false);

            if (saveChanges)
            {
                await _context.SaveChangesAsync();
            }

            return (true, "تم صرف الكمية بنجاح وفق نظام FEFO.", allocations);
        }
    }
}