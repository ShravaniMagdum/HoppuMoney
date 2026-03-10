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
    public interface IPointHistoryService
    {
        Task<IEnumerable<PointHistoryOutput>> GetAsync();
        Task<PointHistoryOutput> GetByIdAsync(Guid id);
        Task<PointHistoryOutput> CreateAsync(PointHistoryInput input);

        Task<PointHistoryOutput> UpdateAsync(Guid id, PointHistoryInput input);
    }

    public class PointHistoryService : IPointHistoryService
    {
        private readonly HoppuMoneyContext _context;

        public PointHistoryService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<PointHistoryOutput>> GetAsync()
        {
            return await _context.PointHistories
                .Select(o => new PointHistoryOutput
                {
                    Id = o.Id,
                    Point = o.Point,
                    Rupees = o.Rupees,
                    ShopId = o.ShopId,
                    Date = o.Date,
                    SalesmanId = o.SalesmanId,
                })
                .ToListAsync();
        }

        public async Task<PointHistoryOutput> GetByIdAsync(Guid id)
        {
            var pointHistory = await _context.PointHistories.FindAsync(id);
            if (pointHistory == null) return null;

            return new PointHistoryOutput
            {
                Id = pointHistory.Id,
                Point = pointHistory.Point,
                Rupees = pointHistory.Rupees,
                ShopId = pointHistory.ShopId,
                Date = pointHistory.Date,
                SalesmanId = pointHistory.SalesmanId,
            };
        }


        public async Task<PointHistoryOutput> CreateAsync(PointHistoryInput input)
        {
            var pointHistory = new PointHistory
            {
                Id = Guid.NewGuid(),
                Point = input.Point,
                Rupees = input.Rupees,
                ShopId = input.ShopId,
                Date = input.Date,
                SalesmanId = input.SalesmanId,
                CreatedDate = DateTime.UtcNow
            };

            _context.PointHistories.Add(pointHistory);
            await _context.SaveChangesAsync();

            return new PointHistoryOutput
            {
                Id = pointHistory.Id,
                Point = pointHistory.Point,
                Rupees = pointHistory.Rupees,
                ShopId = pointHistory.ShopId,
                Date = pointHistory.Date,
                SalesmanId = pointHistory.SalesmanId,
            };
        }

        public async Task<PointHistoryOutput> UpdateAsync(Guid id, PointHistoryInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC PointHistoryUpdate @Id, @Point,@Rupees, @ShopId,@Date,@SalesmanId,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Point", input.Point),
                 new SqlParameter("@Rupees", input.Rupees),
                 new SqlParameter("@ShopId", input.ShopId),
                 new SqlParameter("@Date", input.Date),
                 new SqlParameter("@SalesmanId", input.SalesmanId),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new PointHistoryOutput
            {
                Id = id,
                Point = input.Point,
                Rupees = input.Rupees,
                ShopId = input.ShopId,
                Date = input.Date,
                SalesmanId = input.SalesmanId,

            };
        }
    }
}
