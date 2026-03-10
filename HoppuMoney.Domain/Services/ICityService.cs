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
    public interface ICityService
    {
        Task<IEnumerable<CityOutput>> GetAsync();
        Task<CityOutput> GetByIdAsync(Guid id);
        Task<CityOutput> CreateAsync(CityInput input);
        Task<CityOutput> UpdateAsync(Guid id, CityInput input);

    }

    public class CityService : ICityService
    {
        private readonly HoppuMoneyContext _context;

        public CityService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CityOutput>> GetAsync()
        {
            return await _context.Cities
                .Select(o => new CityOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                    TalukaId = o.TalukaId,
                })
                .ToListAsync();
        }

        public async Task<CityOutput> GetByIdAsync(Guid id)
        {
            var city = await _context.Cities.FindAsync(id);
            if (city == null) return null;

            return new CityOutput
            {
                Id = city.Id,
                Name = city.Name,
                IsActive = city.IsActive,
                TalukaId = city.TalukaId,
            };
        }


        public async Task<CityOutput> CreateAsync(CityInput input)
        {
            var city = new City
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                TalukaId = input.TalukaId,
                CreatedDate = DateTime.UtcNow

            };

            _context.Cities.Add(city);
            await _context.SaveChangesAsync();

            return new CityOutput
            {
                Id = city.Id,
                Name = city.Name,
                IsActive = city.IsActive,
                TalukaId = city.TalukaId
            };
        }

        public async Task<CityOutput> UpdateAsync(Guid id, CityInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CityUpdate @Id,@TalukaId,@Name,@IsActive,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@TalukaId", input.TalukaId),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CityOutput
            {
                Id = id,
                TalukaId = input.TalukaId,
                Name = input.Name,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }

}
