using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Domain.Services
{
    public interface IRefferalBonusService
    {
        Task<IEnumerable<RefferalBonusOutput>> GetAsync();
        Task<RefferalBonusOutput> GetByIdAsync(Guid id);

        Task<RefferalBonusOutput> CreateAsync(RefferalBonusInput input);
        Task<RefferalBonusOutput> UpdateAsync(Guid id, RefferalBonusInput input);
    }

    public class RefferalBonusService : IRefferalBonusService
    {
        private readonly HoppuMoneyContext _context;

        public RefferalBonusService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<RefferalBonusOutput>> GetAsync()
        {
            return await _context.RefferalBonus.Select(o => new RefferalBonusOutput
            {
                Id = o.Id,
                CityId = o.CityId,
                FromDate = o.FromDate,
                ToDate = o.ToDate,
                Amount = o.Amount,
                IsActive = o.IsActive,
            })
                .ToListAsync();
        }

        public async Task<RefferalBonusOutput> GetByIdAsync(Guid id)
        {
            var refferalBonus = await _context.RefferalBonus.FindAsync(id);
            if (refferalBonus == null) return null;

            return new RefferalBonusOutput
            {
                Id = refferalBonus.Id,
                CityId = refferalBonus.CityId,
                FromDate = refferalBonus.FromDate,
                ToDate = refferalBonus.ToDate,
                Amount = refferalBonus.Amount,
                IsActive = refferalBonus.IsActive,
            };
        }

        public async Task<RefferalBonusOutput> CreateAsync(RefferalBonusInput input)
        {
            var refferalBonus = new RefferalBonus
            {
                Id = Guid.NewGuid(),
                CityId = input.CityId,
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                Amount = input.Amount,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow,
            };

            _context.RefferalBonus.Add(refferalBonus);
            await _context.SaveChangesAsync();

            return new RefferalBonusOutput
            {
                Id = refferalBonus.Id,
                CityId = refferalBonus.CityId,
                FromDate = refferalBonus.FromDate,
                ToDate = refferalBonus.ToDate,
                Amount = refferalBonus.Amount,
                IsActive = refferalBonus.IsActive,
            };
        }
        public async Task<RefferalBonusOutput> UpdateAsync(Guid id, RefferalBonusInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC RefferalBonusUpdate @Id, @CityId,@FromDate, @ToDate,@Amount,@IsActive,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@CityId", input.CityId),
                 new SqlParameter("@FromDate", input.FromDate),
                 new SqlParameter("@ToDate", input.ToDate),
                 new SqlParameter("@Amount", input.Amount),
                 new SqlParameter("@IsActive", input.IsActive),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new RefferalBonusOutput
            {
                Id = id,
                CityId = input.CityId,
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                Amount = input.Amount,
                IsActive = input.IsActive,

            };
        }


    }
}