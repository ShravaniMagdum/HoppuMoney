using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using HoppuMoney.Models.Output;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Domain.Services
{
    public interface ICustomerBillingService
    {
        Task<IEnumerable<CustomerBillingOutput>> GetAsync();
        Task<CustomerBillingOutput> GetByIdAsync(Guid id);
        Task<CustomerBillingOutput> CreateAsync(CustomerBillingInput input);
        Task<CustomerBillingOutput> UpdateAsync(Guid id, CustomerBillingInput input);
    }

    public class CustomerBillingService : ICustomerBillingService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerBillingService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CustomerBillingOutput>> GetAsync()
        {
            return await _context.CustomerBillings
                .Select(o => new CustomerBillingOutput
                {
                    Id = o.Id,
                    BillNumber = o.BillNumber,
                    TransactionDate = o.TransactionDate,                   
                    ShopId = o.ShopId,
                    UserId = o.UserId,
                    PointDef = o.PointDef,
                    PointGain = o.PointGain,
                    PointLoose = o.PointLoose,
                    PointsToAdmin = o.PointsToAdmin,
                    Comments = o.Comments,
                    ReceivedCash = o.ReceivedCash,
                    CurrentPointingSystem = o.CurrentPointingSystem,
                    PointBalance = o.PointBalance,
                    SalesmanId = o.SalesmanId,



                })
                .ToListAsync();
        }

        public async Task<CustomerBillingOutput> GetByIdAsync(Guid id)
        {
            var customerBilling = await _context.CustomerBillings.FindAsync(id);
            if (customerBilling == null) return null;

            return new CustomerBillingOutput
            {
                Id = customerBilling.Id,
                BillNumber = customerBilling.BillNumber,
                TransactionDate = customerBilling.TransactionDate,                   
                ShopId = customerBilling.ShopId,
                UserId = customerBilling.UserId,
                PointDef = customerBilling.PointDef,
                PointGain = customerBilling.PointGain,
                PointLoose = customerBilling.PointLoose,
                PointsToAdmin = customerBilling.PointsToAdmin,
                Comments = customerBilling.Comments,
                ReceivedCash = customerBilling.ReceivedCash,
                CurrentPointingSystem = customerBilling.CurrentPointingSystem,
                PointBalance = customerBilling.PointBalance,
                SalesmanId = customerBilling.SalesmanId,
            };
        }


        public async Task<CustomerBillingOutput> CreateAsync(CustomerBillingInput input)
        {
            var customerBilling = new CustomerBilling
            {
                Id = Guid.NewGuid(),
                BillNumber = input.BillNumber,
                TransactionDate = input.TransactionDate,
                ShopId = input.ShopId,
                UserId = input.UserId,
                PointDef = input.PointDef,
                PointGain = input.PointGain,
                PointLoose = input.PointLoose,
                PointsToAdmin = input.PointsToAdmin,
                Comments = input.Comments,
                ReceivedCash = input.ReceivedCash,
                CurrentPointingSystem = input.CurrentPointingSystem,
                PointBalance = input.PointBalance,
                SalesmanId = input.SalesmanId,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.CustomerBillings.Add(customerBilling);
            await _context.SaveChangesAsync();

            return new CustomerBillingOutput
            {
                Id = customerBilling.Id,
                BillNumber = customerBilling.BillNumber,
                TransactionDate = customerBilling.TransactionDate,
                ShopId = customerBilling.ShopId,
                UserId = customerBilling.UserId,
                PointDef = customerBilling.PointDef,
                PointGain = customerBilling.PointGain,
                PointLoose = customerBilling.PointLoose,
                PointsToAdmin = customerBilling.PointsToAdmin,
                Comments = customerBilling.Comments,
                ReceivedCash = customerBilling.ReceivedCash,
                CurrentPointingSystem = customerBilling.CurrentPointingSystem,
                PointBalance = customerBilling.PointBalance,
                SalesmanId = customerBilling.SalesmanId,
            };
        }
        public async Task<CustomerBillingOutput> UpdateAsync(Guid id, CustomerBillingInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CustomerBillingUpdate @Id, @BillNumber, @TransactionDate,@ShopId,@UserId,@PointDef,@PointGain,@PointLoose,@PointsToAdmin,@Comments,@ReceivedCash,@CurrentPointingSystem,@PointBalance,@SalesmanId, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@BillNumber", input.BillNumber),
                new SqlParameter("@TransactionDate", input.TransactionDate),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@UserId", input.UserId),
                new SqlParameter("@PointDef", input.PointDef),
                new SqlParameter("@PointGain", input.PointGain),
                new SqlParameter("@PointLoose", input.PointLoose),
                new SqlParameter("@PointsToAdmin", input.PointsToAdmin),
                new SqlParameter("@Comments", input.Comments),
                new SqlParameter("@ReceivedCash", input.ReceivedCash),
                new SqlParameter("@CurrentPointingSystem", input.CurrentPointingSystem),
                new SqlParameter("@PointBalance", input.PointBalance),
                new SqlParameter("@SalesmanId", input.SalesmanId),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CustomerBillingOutput
            {
                Id = id,
                BillNumber = input.BillNumber,
                TransactionDate = input.TransactionDate,
                ShopId = input.ShopId,
                UserId = input.UserId,
                PointDef = input.PointDef,
                PointGain = input.PointGain,
                PointLoose = input.PointLoose,
                PointsToAdmin = input.PointsToAdmin,
                Comments = input.Comments,
                ReceivedCash = input.ReceivedCash,
                CurrentPointingSystem = input.CurrentPointingSystem,
                PointBalance = input.PointBalance,
                SalesmanId = input.SalesmanId,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
