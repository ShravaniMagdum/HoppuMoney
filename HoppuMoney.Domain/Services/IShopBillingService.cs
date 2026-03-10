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
    public interface IShopBillingService
    {
        Task<IEnumerable<ShopBillingOutput>> GetAsync();
        Task<ShopBillingOutput> GetByIdAsync(Guid id);
        Task<ShopBillingOutput> CreateAsync(ShopBillingInput input);
        Task<ShopBillingOutput> UpdateAsync(Guid id, ShopBillingInput input);

    }

    public class ShopBillingService : IShopBillingService
    {
        private readonly HoppuMoneyContext _context;

        public ShopBillingService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ShopBillingOutput>> GetAsync()
        {
            return await _context.ShopBillings
                .Select(o => new ShopBillingOutput
                {
                    Id = o.Id,
                    ShopId = o.ShopId,
                    UserId = o.UserId,
                    Amount = o.Amount,
                })
                .ToListAsync();
        }

        public async Task<ShopBillingOutput> GetByIdAsync(Guid id)
        {
            var shopBilling = await _context.ShopBillings.FindAsync(id);
            if (shopBilling == null) return null;

            return new ShopBillingOutput
            {
                Id = shopBilling.Id,
                ShopId = shopBilling.ShopId,
                UserId = shopBilling.UserId,
                Amount = shopBilling.Amount,
            };
        }


        public async Task<ShopBillingOutput> CreateAsync(ShopBillingInput input)
        {
            var shopBilling = new ShopBilling
            {
                Id = Guid.NewGuid(),
                ShopId = input.ShopId,
                UserId = input.UserId,
                Amount = input.Amount,
                CreatedDate = DateTime.UtcNow

            };

            _context.ShopBillings.Add(shopBilling);
            await _context.SaveChangesAsync();

            return new ShopBillingOutput
            {
                Id = shopBilling.Id,
                ShopId = shopBilling.ShopId,
                UserId = shopBilling.UserId,
                Amount = input.Amount,
            };
        }

        public async Task<ShopBillingOutput> UpdateAsync(Guid id, ShopBillingInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC ShopBillingUpdate @Id,@ShopId,@UserId,@Amount,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@UserId", input.UserId),
                new SqlParameter("@Amount", input.Amount),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new ShopBillingOutput
            {
                Id = id,
                ShopId = input.ShopId,
                UserId = input.UserId,
                Amount = input.Amount,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }


}
