using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface ITalukaService
    {
        Task<IEnumerable<TalukaOutput>> GetAsync();
        Task<TalukaOutput> GetByIdAsync(Guid id);
        Task<TalukaOutput> CreateAsync(TalukaInput input);
        Task<TalukaOutput> UpdateAsync(Guid id, TalukaInput input);

    }

    public class TalukaService : ITalukaService
    {
        private readonly HoppuMoneyContext _context;

        public TalukaService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<TalukaOutput>> GetAsync()
        {
            return await _context.Talukas
                .Select(o => new TalukaOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                    DistrictId = o.DistrictId,
                })
                .ToListAsync();
        }

        public async Task<TalukaOutput> GetByIdAsync(Guid id)
        {
            var taluka = await _context.Talukas.FindAsync(id);
            if (taluka == null) return null;

            return new TalukaOutput
            {
                Id = taluka.Id,
                Name = taluka.Name,
                IsActive = taluka.IsActive,
                DistrictId = taluka.DistrictId,
            };
        }


        public async Task<TalukaOutput> CreateAsync(TalukaInput input)
        {
            var taluka = new Taluka
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                DistrictId = input.DistrictId,
                CreatedDate = DateTime.UtcNow

            };

            _context.Talukas.Add(taluka);
            await _context.SaveChangesAsync();

            return new TalukaOutput
            {
                Id = taluka.Id,
                Name = taluka.Name,
                IsActive = taluka.IsActive,
                DistrictId = taluka.DistrictId
            };
        }

        public async Task<TalukaOutput> UpdateAsync(Guid id, TalukaInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC TalukaUpdate @Id,@DistrictId,@Name,@IsActive,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@DistrictId", input.DistrictId),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new TalukaOutput
            {
                Id = id,
                DistrictId = input.DistrictId,
                Name = input.Name,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }

}
