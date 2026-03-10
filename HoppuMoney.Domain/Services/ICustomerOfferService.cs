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
    public interface ICustomerOfferService
    {
        Task<IEnumerable<CustomerOfferOutput>> GetAsync();
        Task<CustomerOfferOutput> GetByIdAsync(Guid id);
        Task<CustomerOfferOutput> CreateAsync(CustomerOfferInput input);
        Task<CustomerOfferOutput> UpdateAsync(Guid id, CustomerOfferInput input);

    }

    public class CustomerOfferService : ICustomerOfferService
    {
        private readonly HoppuMoneyContext _context;
        public CustomerOfferService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CustomerOfferOutput>> GetAsync()
        {
            return await _context.CustomerOffers
                .Select(o => new CustomerOfferOutput
                {
                    Id = o.Id,
                    OfferId = o.OfferId,
                    UserId = o.UserId,
                    ShopId = o.ShopId,
                    Date = o.Date,
                    IsActive = o.IsActive,
                    SalesmanId = o.SalesmanId,
                    IsRedeem = o.IsRedeem,

                })
                .ToListAsync();
        }

        public async Task<CustomerOfferOutput> GetByIdAsync(Guid id)
        {
            var offer = await _context.CustomerOffers.FindAsync(id);
            if (offer == null) return null;

            return new CustomerOfferOutput
            {
                Id = offer.Id,
                OfferId = offer.OfferId,
                UserId = offer.UserId,
                ShopId = offer.ShopId,
                Date = offer.Date,
                IsActive = offer.IsActive,
                SalesmanId = offer.SalesmanId,
                IsRedeem= offer.IsRedeem,

            };
        }

        public async Task<CustomerOfferOutput> CreateAsync(CustomerOfferInput input)
        {
            var offer = new CustomerOffer
            {
                Id = Guid.NewGuid(),
                OfferId = input.OfferId,
                UserId = input.UserId,
                ShopId = input.ShopId,
                Date = input.Date,
                IsActive = input.IsActive,
                SalesmanId = input.SalesmanId,
                IsRedeem= input.IsRedeem,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.CustomerOffers.Add(offer);
            await _context.SaveChangesAsync();

            return new CustomerOfferOutput
            {
                Id = offer.Id,
                OfferId = offer.OfferId,
                UserId = offer.UserId,
                ShopId = offer.ShopId,
                Date = offer.Date,
                IsActive = offer.IsActive,
                SalesmanId = offer.SalesmanId,
                IsRedeem = offer.IsRedeem,  
            };
        }

        public async Task<CustomerOfferOutput> UpdateAsync(Guid id, CustomerOfferInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CustomerOfferUpdate @Id,@OfferId,@UserId,@ShopId,@Date,@IsActive,@SalesmanId,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@OfferId", input.OfferId),
                new SqlParameter("@UserId", input.UserId),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@Date", input.Date),
                new SqlParameter("@IsActive", input.IsActive),
                new SqlParameter("@SalesmanId", input.SalesmanId),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CustomerOfferOutput
            {
                Id = id,
                OfferId = input.OfferId,
                UserId = input.UserId,
                ShopId = input.ShopId,
                Date = input.Date,
                IsActive = input.IsActive,
                SalesmanId = input.SalesmanId,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }
}

