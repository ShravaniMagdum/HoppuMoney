using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface IMedicineScheduleService
    {
        Task<IEnumerable<MedicineScheduleOutput>> GetAsync();
        Task<MedicineScheduleOutput> GetByIdAsync(Guid id);
        Task<MedicineScheduleOutput> CreateAsync(MedicineScheduleInput input);
        Task<MedicineScheduleOutput> UpdateAsync(Guid id, MedicineScheduleInput input);

    }

    public class MedicineScheduleService : IMedicineScheduleService
    {
        private readonly HoppuMoneyContext _context;

        public MedicineScheduleService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get all schedules
        public async Task<IEnumerable<MedicineScheduleOutput>> GetAsync()
        {
            return await _context.MedicineSchedules
                .Select(o => new MedicineScheduleOutput
                {
                    Id = o.Id,
                    CustomerMedicineId = o.CustomerMedicineId,
                    MealTimeId = o.MealTimeId,
                    MinutesOffset = o.MinutesOffset,
                    IsActive = o.IsActive
                })
                .ToListAsync();
        }

        // ✅ Get schedule by Id
        public async Task<MedicineScheduleOutput> GetByIdAsync(Guid id)
        {
            var schedule = await _context.MedicineSchedules.FindAsync(id);
            if (schedule == null) return null;

            return new MedicineScheduleOutput
            {
                Id = schedule.Id,
                CustomerMedicineId = schedule.CustomerMedicineId,
                MealTimeId = schedule.MealTimeId,
                MinutesOffset = schedule.MinutesOffset,
                IsActive = schedule.IsActive
            };
        }

        // ✅ Create new schedule
        public async Task<MedicineScheduleOutput> CreateAsync(MedicineScheduleInput input)
        {
            var schedule = new MedicineSchedule
            {
                Id = Guid.NewGuid(),
                CustomerMedicineId = input.CustomerMedicineId,
                MealTimeId = input.MealTimeId,
                MinutesOffset = input.MinutesOffset,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.MedicineSchedules.Add(schedule);
            await _context.SaveChangesAsync();

            return new MedicineScheduleOutput
            {
                Id = schedule.Id,
                CustomerMedicineId = schedule.CustomerMedicineId,
                MealTimeId = schedule.MealTimeId,
                MinutesOffset = schedule.MinutesOffset,
                IsActive = schedule.IsActive
            };
        }

        // ✅ Update schedule
        public async Task<MedicineScheduleOutput> UpdateAsync(Guid id, MedicineScheduleInput input)
        {
            var schedule = await _context.MedicineSchedules.FindAsync(id);
            if (schedule == null) return null;

            schedule.CustomerMedicineId = input.CustomerMedicineId;
            schedule.MealTimeId = input.MealTimeId;
            schedule.MinutesOffset = input.MinutesOffset;
            schedule.IsActive = input.IsActive;
            schedule.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new MedicineScheduleOutput
            {
                Id = schedule.Id,
                CustomerMedicineId = schedule.CustomerMedicineId,
                MealTimeId = schedule.MealTimeId,
                MinutesOffset = schedule.MinutesOffset,
                IsActive = schedule.IsActive
            };
        }
    }
}
