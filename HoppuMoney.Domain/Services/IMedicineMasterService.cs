using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface IMedicineMasterService
    {
        Task<IEnumerable<MedicineMasterOutput>> GetAsync();
        Task<MedicineMasterOutput> GetByIdAsync(Guid id);
        Task<MedicineMasterOutput> CreateAsync(MedicineMasterInput input);
        Task<MedicineMasterOutput> UpdateAsync(Guid id, MedicineMasterInput input);
    }

    public class MedicineMasterService : IMedicineMasterService
    {
        private readonly HoppuMoneyContext _context;

        public MedicineMasterService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get All
        public async Task<IEnumerable<MedicineMasterOutput>> GetAsync()
        {
            return await _context.MedicineMasters
                .Select(o => new MedicineMasterOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    Type = o.Type,
                    Strength = o.Strength,
                    IsActive = o.IsActive
                })
                .ToListAsync();
        }

        // ✅ Get By Id
        public async Task<MedicineMasterOutput> GetByIdAsync(Guid id)
        {
            var medicine = await _context.MedicineMasters.FindAsync(id);
            if (medicine == null) return null;

            return new MedicineMasterOutput
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Type = medicine.Type,
                Strength = medicine.Strength,
                IsActive = medicine.IsActive
            };
        }

        // ✅ Create
        public async Task<MedicineMasterOutput> CreateAsync(MedicineMasterInput input)
        {
            var medicine = new MedicineMaster
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                Type = input.Type,
                Strength = input.Strength,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.MedicineMasters.Add(medicine);
            await _context.SaveChangesAsync();

            return new MedicineMasterOutput
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Type = medicine.Type,
                Strength = medicine.Strength,
                IsActive = medicine.IsActive
            };
        }

        public async Task<MedicineMasterOutput> UpdateAsync(Guid id, MedicineMasterInput input)
        {
            var medicine = await _context.MedicineMasters.FindAsync(id);
            if (medicine == null)
                return null;

            // Update fields
            medicine.Name = input.Name;
            medicine.Type = input.Type;
            medicine.Strength = input.Strength;
            medicine.IsActive = input.IsActive;
            medicine.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new MedicineMasterOutput
            {
                Id = medicine.Id,
                Name = medicine.Name,
                Type = medicine.Type,
                Strength = medicine.Strength,
                IsActive = medicine.IsActive
            };
        }

    }
}
