using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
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
    public interface ICityOfferService
    {
        Task<IEnumerable<CityOfferOutput>> GetAsync();
        Task<CityOfferOutput> GetByIdAsync(Guid id);
        Task<CityOfferOutput> CreateAsync(CityOfferInput input);
        Task<CityOfferOutput> UpdateAsync(Guid id, CityOfferInput input);

    }

    public class CityOfferService : ICityOfferService
    {
        private readonly HoppuMoneyContext _context;

        public CityOfferService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CityOfferOutput>> GetAsync()
        {
            return await _context.CityOffers
                .Select(o => new CityOfferOutput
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

        public async Task<CityOfferOutput> GetByIdAsync(Guid id)
        {
            var cityOffer = await _context.CityOffers.FindAsync(id);
            if (cityOffer == null) return null;

            return new CityOfferOutput
            {
                Id = cityOffer.Id,
                CityId = cityOffer.CityId,
                FromDate = cityOffer.FromDate,
                ToDate = cityOffer.ToDate,
                Amount = cityOffer.Amount,
                IsActive = cityOffer.IsActive,
            };
        }


        public async Task<CityOfferOutput> CreateAsync(CityOfferInput input)
        {
            var cityOffer = new CityOffer
            {
                Id = Guid.NewGuid(),
                CityId = input.CityId,
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                Amount = input.Amount,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.CityOffers.Add(cityOffer);
            await _context.SaveChangesAsync();

            return new CityOfferOutput
            {
                Id = cityOffer.Id,
                CityId = cityOffer.CityId,
                FromDate = cityOffer.FromDate,
                ToDate = cityOffer.ToDate,
                Amount = cityOffer.Amount,
                IsActive = cityOffer.IsActive,
            };
        }
        public async Task<CityOfferOutput> UpdateAsync(Guid id, CityOfferInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CityOfferUpdate @Id, @CityId,@FromDate,@ToDate,@Amount, @IsActive, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@CityId", input.CityId),
                new SqlParameter("@FromDate", input.FromDate),
                new SqlParameter("@ToDate", input.ToDate),
                new SqlParameter("@Amount", input.Amount),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CityOfferOutput
            {
                Id = id,
                CityId = input.CityId,
                FromDate = input.FromDate,
                ToDate = input.ToDate,
                Amount = input.Amount,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }

    }
}
