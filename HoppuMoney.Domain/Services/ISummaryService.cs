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
    public interface ISummaryService
    {
        Task<IEnumerable<SummaryOutput>> GetAsync();
        Task<SummaryOutput> GetByIdAsync(Guid id);
        Task<SummaryOutput> CreateAsync(SummaryInput input);
        Task<SummaryOutput> UpdateAsync(Guid id, SummaryInput input);
    }

    public class SummaryService : ISummaryService
    {
        private readonly HoppuMoneyContext _context;

        public SummaryService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<SummaryOutput>> GetAsync()
        {
            return await _context.Summaries
                .Select(o => new SummaryOutput
                {
                    Id = o.Id,
                    RegisterCustomer = o.RegisterCustomer,
                    PointsOwnCustomer = o.PointsOwnCustomer,
                    OtherCustomer = o.OtherCustomer,
                    PointsOtherCustomer = o.PointsOtherCustomer,
                    TotalCount = o.TotalCount,
                    TotalPoints = o.TotalPoints
                })
                .ToListAsync();
        }


        public async Task<SummaryOutput> GetByIdAsync(Guid id)
        {
            var summary = await _context.Summaries.FindAsync(id);
            if (summary == null) return null;

            return new SummaryOutput
            {
                Id = summary.Id,
                RegisterCustomer = summary.RegisterCustomer,
                PointsOwnCustomer = summary.PointsOwnCustomer,
                OtherCustomer = summary.OtherCustomer,
                PointsOtherCustomer = summary.PointsOtherCustomer,
                TotalCount = summary.TotalCount,
                TotalPoints = summary.TotalPoints,
            };
        }


        public async Task<SummaryOutput> CreateAsync(SummaryInput input)
        {
            var summary = new Summary
            {
                Id = Guid.NewGuid(),
                RegisterCustomer = input.RegisterCustomer,
                PointsOwnCustomer = input.PointsOwnCustomer,
                OtherCustomer = input.OtherCustomer,
                PointsOtherCustomer = input.PointsOtherCustomer,
                TotalCount = input.TotalCount,
                TotalPoints = input.TotalPoints,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.Summaries.Add(summary);
            await _context.SaveChangesAsync();

            return new SummaryOutput
            {
                Id = summary.Id,
                RegisterCustomer = summary.RegisterCustomer,
                PointsOwnCustomer = summary.PointsOwnCustomer,
                OtherCustomer = summary.OtherCustomer,
                PointsOtherCustomer = summary.PointsOtherCustomer,
                TotalCount = summary.TotalCount,
                TotalPoints = summary.TotalPoints,
            };
        }

        public async Task<SummaryOutput> UpdateAsync(Guid id, SummaryInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC SummaryUpdate @Id, @RegisterCustomer, @PointsOwnCustomer,@OtherCustomer,@PointsOtherCustomer,@TotalCount,@TotalPoints, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@RegisterCustomer", input.RegisterCustomer),
                new SqlParameter("@PointsOwnCustomer", input.PointsOwnCustomer),
                new SqlParameter("@OtherCustomer", input.OtherCustomer),
                new SqlParameter("@PointsOtherCustomer", input.PointsOtherCustomer),
                new SqlParameter("@TotalCount", input.TotalCount),
                new SqlParameter("@TotalPoints", input.TotalPoints),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new SummaryOutput
            {
                Id = id,
                RegisterCustomer = input.RegisterCustomer,
                PointsOwnCustomer = input.PointsOwnCustomer,
                OtherCustomer = input.OtherCustomer,
                PointsOtherCustomer = input.PointsOtherCustomer,
                TotalCount = input.TotalCount,
                TotalPoints = input.TotalPoints,
                //UpdatedDate = DateTime.UtcNow
            };
        }

    }
}
