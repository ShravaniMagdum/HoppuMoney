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
    public interface ICustomerMealTimeService
    {
        Task<IEnumerable<CustomerMealTimeOutput>> GetAsync();
        Task<CustomerMealTimeOutput> GetByIdAsync(Guid id);
        Task<CustomerMealTimeOutput> CreateAsync(CustomerMealTimeInput input);
        Task<CustomerMealTimeOutput> UpdateAsync(Guid id, CustomerMealTimeInput input);
    }

    public class CustomerMealTimeService : ICustomerMealTimeService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerMealTimeService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get All
        public async Task<IEnumerable<CustomerMealTimeOutput>> GetAsync()
        {
            return await _context.CustomerMealTimes
                .Select(o => new CustomerMealTimeOutput
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    MealTimeId = o.MealTimeId,
                    CustomTime = o.CustomTime,
                    IsActive = o.IsActive
                })
                .ToListAsync();
        }

        // ✅ Get By Id
        public async Task<CustomerMealTimeOutput> GetByIdAsync(Guid id)
        {
            var entity = await _context.CustomerMealTimes.FindAsync(id);
            if (entity == null)
                return null;

            return new CustomerMealTimeOutput
            {
                Id = entity.Id,
                UserId = entity.UserId,
                MealTimeId = entity.MealTimeId,
                CustomTime = entity.CustomTime,
                IsActive = entity.IsActive
            };
        }

        // ✅ Create
        public async Task<CustomerMealTimeOutput> CreateAsync(CustomerMealTimeInput input)
        {
            var entity = new CustomerMealTime
            {
                Id = Guid.NewGuid(),
                UserId = input.UserId,
                MealTimeId = input.MealTimeId,
                CustomTime = input.CustomTime,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.CustomerMealTimes.Add(entity);
            await _context.SaveChangesAsync();

            return new CustomerMealTimeOutput
            {
                Id = entity.Id,
                UserId = entity.UserId,
                MealTimeId = entity.MealTimeId,
                CustomTime = entity.CustomTime,
                IsActive = entity.IsActive
            };
        }

        // ✅ Update
        public async Task<CustomerMealTimeOutput> UpdateAsync(Guid id, CustomerMealTimeInput input)
        {
            var entity = await _context.CustomerMealTimes.FindAsync(id);
            if (entity == null)
                return null;

            entity.UserId = input.UserId;
            entity.MealTimeId = input.MealTimeId;
            entity.CustomTime = input.CustomTime;
            entity.IsActive = input.IsActive;
            entity.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CustomerMealTimeOutput
            {
                Id = entity.Id,
                UserId = entity.UserId,
                MealTimeId = entity.MealTimeId,
                CustomTime = entity.CustomTime,
                IsActive = entity.IsActive
            };
        }
    }
}
