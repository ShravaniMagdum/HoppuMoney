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
    public interface ICustomerTotalPointService
    {
        Task<IEnumerable<CustomerTotalPointOutput>> GetAsync();
        Task<CustomerTotalPointOutput> GetByIdAsync(Guid id);
        Task<CustomerTotalPointOutput> CreateAsync(CustomerTotalPointInput input);
        Task<CustomerTotalPointOutput> UpdateAsync(Guid id, CustomerTotalPointInput input);
    }

    public class CustomerTotalPointService : ICustomerTotalPointService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerTotalPointService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CustomerTotalPointOutput>> GetAsync()
        {
            return await _context.CustomerTotalPoints
                .Select(o => new CustomerTotalPointOutput
                {
                    Id = o.Id,
                    Points = o.Points,
                    UserId = o.UserId,
                })
                .ToListAsync();
        }

        public async Task<CustomerTotalPointOutput> GetByIdAsync(Guid id)
        {
            var point = await _context.CustomerTotalPoints.FindAsync(id);
            if (point == null) return null;

            return new CustomerTotalPointOutput
            {
                Id = point.Id,
                Points = point.Points,
                UserId = point.UserId,
            };
        }


        public async Task<CustomerTotalPointOutput> CreateAsync(CustomerTotalPointInput input)
        {
            var point = new CustomerTotalPoint
            {
                Id = Guid.NewGuid(),
                Points = input.Points,
                UserId = input.UserId,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.CustomerTotalPoints.Add(point);
            await _context.SaveChangesAsync();

            return new CustomerTotalPointOutput
            {
                Id = point.Id,
                Points = point.Points,
                UserId = point.UserId,
            };
        }

        public async Task<CustomerTotalPointOutput> UpdateAsync(Guid id, CustomerTotalPointInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CustomerTotalPointUpdate @Id, @Points, @UserId, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Points", input.Points),
                new SqlParameter("@UserId", input.UserId),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CustomerTotalPointOutput
            {
                Id = id,
                Points = input.Points,
                UserId = input.UserId,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
