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
    public interface ICustomerMedicineService
    {
        Task<IEnumerable<CustomerMedicineOutput>> GetAsync();
        Task<CustomerMedicineOutput> GetByIdAsync(Guid id);
        Task<CustomerMedicineOutput> CreateAsync(CustomerMedicineInput input);


        Task<CustomerMedicineBulkOutput> AddBulkAsync(CustomerMedicineBulkInput input);
        Task<CustomerMedicineOutput> UpdateAsync(Guid id, CustomerMedicineInput input);
    }

    public class CustomerMedicineService : ICustomerMedicineService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerMedicineService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get all customer medicines
        public async Task<IEnumerable<CustomerMedicineOutput>> GetAsync()
        {
            return await _context.CustomerMedicines
                .Select(o => new CustomerMedicineOutput
                {
                    Id = o.Id,                
                    UserId = o.UserId,
                    MedicineId = o.MedicineId,
                    StartDate = o.StartDate,
                    EndDate = o.EndDate,
                    QuantityPerDose = o.QuantityPerDose,
                    IsActive = o.IsActive
                })
                .ToListAsync();
        }

        // ✅ Get by Id
        public async Task<CustomerMedicineOutput> GetByIdAsync(Guid id)
        {
            var entity = await _context.CustomerMedicines.FindAsync(id);
            if (entity == null) return null;

            return new CustomerMedicineOutput
            {
                Id = entity.Id,             
                UserId = entity.UserId,
                MedicineId = entity.MedicineId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                QuantityPerDose = entity.QuantityPerDose,
                IsActive = entity.IsActive
            };
        }

        // ✅ Create
        public async Task<CustomerMedicineOutput> CreateAsync(CustomerMedicineInput input)
        {
            var entity = new CustomerMedicine
            {
                Id = Guid.NewGuid(),             
                UserId = input.UserId!.Value,
                MedicineId = input.MedicineId,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                QuantityPerDose = input.QuantityPerDose,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.CustomerMedicines.Add(entity);
            await _context.SaveChangesAsync();

            return new CustomerMedicineOutput
            {
                Id = entity.Id,             
                UserId = entity.UserId,
                MedicineId = entity.MedicineId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                QuantityPerDose = entity.QuantityPerDose,
                IsActive = entity.IsActive
            };
        }

        //create bulk async
        public async Task<CustomerMedicineBulkOutput> AddBulkAsync(CustomerMedicineBulkInput input)
        {
            if (input.Medicines == null || !input.Medicines.Any())
                throw new ArgumentException("Medicines list is empty");

            var customerMedicineEntities = new List<CustomerMedicine>();
            var scheduleEntities = new List<MedicineSchedule>();

            foreach (var medicine in input.Medicines)
            {
                var customerMedicine = new CustomerMedicine
                {
                    Id = Guid.NewGuid(),
                    UserId = input.UserId,
                    MedicineId = medicine.MedicineId,
                    StartDate = medicine.StartDate,
                    EndDate = medicine.EndDate,
                    QuantityPerDose = medicine.QuantityPerDose,
                    IsActive = medicine.IsActive,
                    CreatedDate = DateTime.UtcNow
                };

                customerMedicineEntities.Add(customerMedicine);

                // ✅ ADD SCHEDULES
                if (medicine.Schedules != null && medicine.Schedules.Any())
                {
                    foreach (var schedule in medicine.Schedules)
                    {
                        scheduleEntities.Add(new MedicineSchedule
                        {
                            Id = Guid.NewGuid(),
                            CustomerMedicineId = customerMedicine.Id, // VERY IMPORTANT
                            MealTimeId = schedule.MealTimeId,
                            MinutesOffset = schedule.MinutesOffset,
                            IsActive = schedule.IsActive,
                            CreatedDate = DateTime.UtcNow
                        });
                    }
                }
            }

            await _context.CustomerMedicines.AddRangeAsync(customerMedicineEntities);
            await _context.MedicineSchedules.AddRangeAsync(scheduleEntities);

            await _context.SaveChangesAsync();

            return new CustomerMedicineBulkOutput
            {
                TotalAdded = customerMedicineEntities.Count,
                MedicineIds = customerMedicineEntities.Select(e => e.Id).ToList()
            };
        }


       

        // ✅ Update
        public async Task<CustomerMedicineOutput> UpdateAsync(Guid id, CustomerMedicineInput input)
        {
            var entity = await _context.CustomerMedicines.FindAsync(id);
            if (entity == null) return null;

            
            entity.UserId = input.UserId!.Value;
            entity.MedicineId = input.MedicineId;
            entity.StartDate = input.StartDate;
            entity.EndDate = input.EndDate;
            entity.QuantityPerDose = input.QuantityPerDose;
            entity.IsActive = input.IsActive;
            entity.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CustomerMedicineOutput
            {
                Id = entity.Id,              
                UserId = entity.UserId,
                MedicineId = entity.MedicineId,
                StartDate = entity.StartDate,
                EndDate = entity.EndDate,
                QuantityPerDose = entity.QuantityPerDose,
                IsActive = entity.IsActive
            };
        }
    }
}
