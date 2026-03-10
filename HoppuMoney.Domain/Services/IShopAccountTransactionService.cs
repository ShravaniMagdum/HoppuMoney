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
    public interface IShopAccountTransactionService
    {
        Task<IEnumerable<ShopAccountTransactionOutput>> GetAsync();
        Task<ShopAccountTransactionOutput> GetByIdAsync(Guid id);
        Task<ShopAccountTransactionOutput> CreateAsync(ShopAccountTransactionInput input);
        Task<ShopAccountTransactionOutput> UpdateAsync(Guid id, ShopAccountTransactionInput input);

    }

    public class ShopAccountTransactionService : IShopAccountTransactionService
    {
        private readonly HoppuMoneyContext _context;

        public ShopAccountTransactionService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ShopAccountTransactionOutput>> GetAsync()
        {
            return await _context.ShopAccountTransactions
                .Select(o => new ShopAccountTransactionOutput
                {
                    Id = o.Id,
                    ShopId = o.ShopId,
                    SettlementType = o.SettlementType,
                    Amount = o.Amount,
                    TransactionType = o.TransactionType,
                    RefNo = o.RefNo,
                    Remark = o.Remark,
                    FromDate = o.FromDate,
                    ToDate = o.ToDate,

                })
                .ToListAsync();
        }

        public async Task<ShopAccountTransactionOutput> GetByIdAsync(Guid id)
        {
            var shopAccTrans = await _context.ShopAccountTransactions.FindAsync(id);
            if (shopAccTrans == null) return null;

            return new ShopAccountTransactionOutput
            {
                Id = shopAccTrans.Id,
                ShopId = shopAccTrans.ShopId,
                SettlementType = shopAccTrans.SettlementType,
                Amount = shopAccTrans.Amount,
                TransactionType = shopAccTrans.TransactionType,
                RefNo = shopAccTrans.RefNo,
                Remark = shopAccTrans.Remark,
                FromDate = shopAccTrans.FromDate,
                ToDate = shopAccTrans.ToDate,
            };
        }


        public async Task<ShopAccountTransactionOutput> CreateAsync(ShopAccountTransactionInput input)
        {
            var shopAccTrans = new ShopAccountTransaction
            {
                Id = Guid.NewGuid(),
                ShopId = input.ShopId,
                SettlementType = input.SettlementType,
                Amount = input.Amount,
                TransactionType = input.TransactionType,
                RefNo = input.RefNo,
                Remark = input.Remark,
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                CreatedDate = DateTime.UtcNow

            };

            _context.ShopAccountTransactions.Add(shopAccTrans);
            await _context.SaveChangesAsync();

            return new ShopAccountTransactionOutput
            {
                Id = shopAccTrans.Id,
                ShopId = shopAccTrans.ShopId,
                SettlementType = input.SettlementType,
                Amount = input.Amount,
                TransactionType = input.TransactionType,
                RefNo = input.RefNo,
                Remark = input.Remark,
                FromDate = input.FromDate,
                ToDate = input.ToDate,

            };
        }

        public async Task<ShopAccountTransactionOutput> UpdateAsync(Guid id, ShopAccountTransactionInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC ShopAccountTransactionUpdate @Id,@ShopId,@SettlementType,@Amount,@TransactionType,@RefNo,@Remark,@FromDate,@ToDate,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@SettlementType", input.SettlementType),
                new SqlParameter("@Amount", input.Amount),
                new SqlParameter("@TransactionType", input.TransactionType),
                new SqlParameter("@RefNo", input.RefNo),
                new SqlParameter("@Remark", input.Remark),
                new SqlParameter("@FromDate", input.FromDate),
                new SqlParameter("@ToDate", input.ToDate),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new ShopAccountTransactionOutput
            {
                Id = id,
                ShopId = input.ShopId,
                SettlementType = input.SettlementType,
                Amount = input.Amount,
                TransactionType = input.TransactionType,
                RefNo = input.RefNo,
                Remark = input.Remark,
                FromDate = input.FromDate,
                ToDate = input.ToDate,

                //UpdatedDate = DateTime.UtcNow
            };
        }
    }


}
