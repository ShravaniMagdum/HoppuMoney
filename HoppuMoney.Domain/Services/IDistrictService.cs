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
    public interface IDistrictService
    {
        Task<IEnumerable<DistrictOutput>> GetAsync();
        Task<DistrictOutput> GetByIdAsync(Guid id);
        Task<DistrictOutput> CreateAsync(DistrictInput input);
        Task<DistrictOutput> UpdateAsync(Guid id, DistrictInput input);

    }

    public class DistrictService : IDistrictService
    {
        private readonly HoppuMoneyContext _context;

        public DistrictService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<DistrictOutput>> GetAsync()
        {
            return await _context.Districts
                .Select(o => new DistrictOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                    StateId = o.StateId,
                })
                .ToListAsync();
        }

        public async Task<DistrictOutput> GetByIdAsync(Guid id)
        {
            var district = await _context.Districts.FindAsync(id);
            if (district == null) return null;

            return new DistrictOutput
            {
                Id = district.Id,
                Name = district.Name,
                IsActive = district.IsActive,
                StateId = district.StateId,
            };
        }


        public async Task<DistrictOutput> CreateAsync(DistrictInput input)
        {
            var district = new District
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                StateId = input.StateId,
                CreatedDate = DateTime.UtcNow

            };

            _context.Districts.Add(district);
            await _context.SaveChangesAsync();

            return new DistrictOutput
            {
                Id = district.Id,
                Name = district.Name,
                IsActive = district.IsActive,
                StateId = district.StateId
            };
        }


        public async Task<DistrictOutput> UpdateAsync(Guid id, DistrictInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC DistrictUpdate @Id,@StateId,@Name,@IsActive,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@StateId", input.StateId),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new DistrictOutput
            {
                Id = id,
                StateId = input.StateId,
                Name = input.Name,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }

}
