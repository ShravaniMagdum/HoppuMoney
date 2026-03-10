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
    public interface IOpeningBalanceService
    {
        Task<IEnumerable<OpeningBalanceOutput>> GetAsync();
        Task<OpeningBalanceOutput> GetByIdAsync(Guid id);

        Task<OpeningBalanceOutput> CreateAsync(OpeningBalanceInput input);

        Task<OpeningBalanceOutput> UpdateAsync(Guid id, OpeningBalanceInput input);
    }

    public class OpeningBalanceService : IOpeningBalanceService
    {
        private readonly HoppuMoneyContext _context;

        public OpeningBalanceService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<OpeningBalanceOutput>> GetAsync()
        {
            return await _context.OpeningBalances.Select(o => new OpeningBalanceOutput
            {
                Id = o.Id,
                ShopId = o.ShopId,
                PointsType = o.PointsType,
                FromDate = o.FromDate,
                Points = o.Points,
                ActualAmount = o.ActualAmount,
                CreatedBy = o.CreatedBy,
                IsActive = o.IsActive,
            })
                .ToListAsync();
        }

        public async Task<OpeningBalanceOutput> GetByIdAsync(Guid id)
        {
            var openingBalance = await _context.OpeningBalances.FindAsync(id);
            if (openingBalance == null) return null;

            return new OpeningBalanceOutput
            {
                Id = openingBalance.Id,
                ShopId = openingBalance.ShopId,
                PointsType = openingBalance.PointsType,
                FromDate = openingBalance.FromDate,
                Points = openingBalance.Points,
                ActualAmount = openingBalance.ActualAmount,
                CreatedBy = openingBalance.CreatedBy,
                IsActive = openingBalance.IsActive,

            };
        }

        public async Task<OpeningBalanceOutput> CreateAsync(OpeningBalanceInput input)
        {
            var openingBalance = new OpeningBalance
            {
                Id = Guid.NewGuid(),
                ShopId = input.ShopId,
                PointsType = input.PointsType,
                FromDate = input.FromDate,
                Points = input.Points,
                ActualAmount = input.ActualAmount,
                CreatedBy = input.CreatedBy,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow,
            };

            _context.OpeningBalances.Add(openingBalance);
            await _context.SaveChangesAsync();

            return new OpeningBalanceOutput
            {
                Id = openingBalance.Id,
                ShopId = openingBalance.ShopId,
                PointsType = openingBalance.PointsType,
                FromDate = openingBalance.FromDate,
                Points
                = openingBalance.Points,
                ActualAmount = openingBalance.ActualAmount,
                CreatedBy = openingBalance.CreatedBy,
                IsActive = openingBalance.IsActive,
            };
        }

        public async Task<OpeningBalanceOutput> UpdateAsync(Guid id, OpeningBalanceInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC OpeningBalanceUpdate @Id, @ShopId, @PointsType, @FromDate, @Points, @ActualAmount, @CreatedBy, @IsActive, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@PointsType", input.PointsType),
                new SqlParameter("@FromDate", input.FromDate),
                new SqlParameter("@Points", input.Points),
                new SqlParameter("@ActualAmount", input.ActualAmount),
                new SqlParameter("@CreatedBy", input.CreatedBy),
                new SqlParameter("@IsActive", input.IsActive),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new OpeningBalanceOutput
            {
                Id = id,
                ShopId = input.ShopId,
                PointsType = input.PointsType,
                FromDate = input.FromDate,
                Points = input.Points,
                ActualAmount = input.ActualAmount,
                CreatedBy = input.CreatedBy,
                IsActive = input.IsActive
            };
        }


    }

}