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
    public interface IShopAccountService
    {
        Task<IEnumerable<ShopAccountOutput>> GetAsync();
        Task<ShopAccountOutput> GetByIdAsync(Guid id);
        Task<ShopAccountOutput> CreateAsync(ShopAccountInput input);
        Task<ShopAccountOutput> UpdateAsync(Guid id, ShopAccountInput input);

    }

    public class ShopAccountService : IShopAccountService
    {
        private readonly HoppuMoneyContext _context;

        public ShopAccountService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ShopAccountOutput>> GetAsync()
        {
            return await _context.ShopAccounts
                .Select(o => new ShopAccountOutput
                {
                    Id = o.Id,
                    ShopId = o.ShopId,
                    TotalBalance = o.TotalBalance,
                })
                .ToListAsync();
        }

        public async Task<ShopAccountOutput> GetByIdAsync(Guid id)
        {
            var shopAcc = await _context.ShopAccounts.FindAsync(id);
            if (shopAcc == null) return null;

            return new ShopAccountOutput
            {
                Id = shopAcc.Id,
                ShopId = shopAcc.ShopId,
                TotalBalance = shopAcc.TotalBalance,
            };
        }


        public async Task<ShopAccountOutput> CreateAsync(ShopAccountInput input)
        {
            var shopAcc = new ShopAccount
            {
                Id = Guid.NewGuid(),
                ShopId = input.ShopId,
                TotalBalance = input.TotalBalance,
                CreatedDate = DateTime.UtcNow

            };

            _context.ShopAccounts.Add(shopAcc);
            await _context.SaveChangesAsync();

            return new ShopAccountOutput
            {
                Id = shopAcc.Id,
                ShopId = shopAcc.ShopId,
                TotalBalance = input.TotalBalance,
            };
        }

        public async Task<ShopAccountOutput> UpdateAsync(Guid id, ShopAccountInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC ShopAccountUpdate @Id,@ShopId,@TotalBalance,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@TotalBalance", input.TotalBalance),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new ShopAccountOutput
            {
                Id = id,
                ShopId = input.ShopId,
                TotalBalance = input.TotalBalance,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }


}
