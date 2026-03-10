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
    public interface IMealTimeMasterService
    {
        Task<IEnumerable<MealTimeMasterOutput>> GetAsync();
        Task<MealTimeMasterOutput> GetByIdAsync(Guid id);
        Task<MealTimeMasterOutput> CreateAsync(MealTimeMasterInput input);
        Task<MealTimeMasterOutput> UpdateAsync(Guid id, MealTimeMasterInput input);
    }

    public class MealTimeMasterService : IMealTimeMasterService
    {
        private readonly HoppuMoneyContext _context;

        public MealTimeMasterService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get all meal times
        public async Task<IEnumerable<MealTimeMasterOutput>> GetAsync()
        {
            return await _context.MealTimeMasters
                .Select(o => new MealTimeMasterOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    DefaultTime = o.DefaultTime,
                    IsActive = o.IsActive
                })
                .ToListAsync();
        }

        // ✅ Get meal time by Id
        public async Task<MealTimeMasterOutput> GetByIdAsync(Guid id)
        {
            var mealTime = await _context.MealTimeMasters.FindAsync(id);
            if (mealTime == null) return null;

            return new MealTimeMasterOutput
            {
                Id = mealTime.Id,
                Name = mealTime.Name,
                DefaultTime = mealTime.DefaultTime,
                IsActive = mealTime.IsActive
            };
        }

        // ✅ Create new meal time
        public async Task<MealTimeMasterOutput> CreateAsync(MealTimeMasterInput input)
        {
            var mealTime = new MealTimeMaster
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                DefaultTime = input.DefaultTime,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.MealTimeMasters.Add(mealTime);
            await _context.SaveChangesAsync();

            return new MealTimeMasterOutput
            {
                Id = mealTime.Id,
                Name = mealTime.Name,
                DefaultTime = mealTime.DefaultTime,
                IsActive = mealTime.IsActive
            };
        }

        // ✅ Update existing meal time
        public async Task<MealTimeMasterOutput> UpdateAsync(Guid id, MealTimeMasterInput input)
        {
            var mealTime = await _context.MealTimeMasters.FindAsync(id);
            if (mealTime == null) return null;

            mealTime.Name = input.Name;
            mealTime.DefaultTime = input.DefaultTime;
            mealTime.IsActive = input.IsActive;
            mealTime.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new MealTimeMasterOutput
            {
                Id = mealTime.Id,
                Name = mealTime.Name,
                DefaultTime = mealTime.DefaultTime,
                IsActive = mealTime.IsActive
            };
        }
    }
}
