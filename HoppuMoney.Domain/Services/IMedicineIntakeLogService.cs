using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Output;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface IMedicineIntakeLogService
    {
        Task<IEnumerable<MedicineIntakeLogOutput>> GetTodayByUserAsync(Guid userId);
        Task<MedicineIntakeLogOutput> UpdateStatusAsync(Guid id, string status);
    }

    public class MedicineIntakeLogService : IMedicineIntakeLogService
    {
        private readonly HoppuMoneyContext _context;

        public MedicineIntakeLogService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ GET TODAY LOGS
        public async Task<IEnumerable<MedicineIntakeLogOutput>> GetTodayByUserAsync(Guid userId)
        {
            await GenerateTodayLogsAsync(userId);

            var today = DateTime.UtcNow.Date;

            return await _context.MedicineIntakeLogs
                .Include(x => x.CustomerMedicine)
                .Where(x =>
                    x.CustomerMedicine.UserId == userId &&
                    x.ScheduledTime.Date == today
                )
                .OrderBy(x => x.ScheduledTime)
                .Select(o => new MedicineIntakeLogOutput
                {
                    Id = o.Id,
                    CustomerMedicineId = o.CustomerMedicineId,
                    ScheduledTime = o.ScheduledTime,
                    TakenTime = o.TakenTime,
                    Status = o.Status
                })
                .ToListAsync();
        }

        // ✅ UPDATE STATUS ONLY
        public async Task<MedicineIntakeLogOutput> UpdateStatusAsync(Guid id, string status)
        {
            var allowedStatuses = new[] { "Pending", "Taken", "Missed" };

            if (!allowedStatuses.Contains(status))
                throw new Exception("Invalid status value");

            var log = await _context.MedicineIntakeLogs.FindAsync(id);
            if (log == null)
                return null;

            log.Status = status;

            if (status == "Taken")
                log.TakenTime = DateTime.UtcNow;
            else
                log.TakenTime = null;

            log.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new MedicineIntakeLogOutput
            {
                Id = log.Id,
                CustomerMedicineId = log.CustomerMedicineId,
                ScheduledTime = log.ScheduledTime,
                TakenTime = log.TakenTime,
                Status = log.Status
            };
        }

        // 🔥 AUTO GENERATE TODAY LOGS
        private async Task GenerateTodayLogsAsync(Guid userId)
        {
            var today = DateTime.UtcNow.Date;

            var medicines = await _context.CustomerMedicines
                .Where(x =>
                    x.UserId == userId &&
                    x.IsActive &&
                    x.StartDate.Date <= today &&
                    (x.EndDate == null || x.EndDate.Value.Date >= today)
                )
                .ToListAsync();

            foreach (var medicine in medicines)
            {
                bool alreadyExists = await _context.MedicineIntakeLogs
                    .AnyAsync(x =>
                        x.CustomerMedicineId == medicine.Id &&
                        x.ScheduledTime.Date == today);

                if (!alreadyExists)
                {
                    var log = new MedicineIntakeLog
                    {
                        Id = Guid.NewGuid(),
                        CustomerMedicineId = medicine.Id,

                        // Default scheduled time 9 AM
                        ScheduledTime = today.AddHours(9),

                        Status = "Pending",
                        CreatedDate = DateTime.UtcNow
                    };

                    await _context.MedicineIntakeLogs.AddAsync(log);
                }
            }

            await _context.SaveChangesAsync();
        }
    }
}
