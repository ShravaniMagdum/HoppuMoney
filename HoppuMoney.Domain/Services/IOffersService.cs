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
    public interface IOffersService
    {
        Task<IEnumerable<OffersOutput>> GetAsync();
        Task<OffersOutput> GetByIdAsync(Guid id);
      
        Task<OffersOutput> CreateAsync(OffersInput input, string fileName);
        Task<OffersOutput> UpdateAsync(Guid id, OffersInput input, string? fileName);

    }
    public class OffersService : IOffersService
    {
        private readonly HoppuMoneyContext _context;

        public OffersService(HoppuMoneyContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<OffersOutput>> GetAsync()
        {
            return await _context.Offers
                .Select(o => new OffersOutput
                {
                    Id = o.Id,
                    Description = o.Description,
                    Status = o.Status,
                    Image = o.Image,

                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<OffersOutput> GetByIdAsync(Guid id)
        {
            var offers = await _context.Offers.FindAsync(id);
            if (offers == null) return null;

            return new OffersOutput
            {
                Id = offers.Id,
                Description = offers.Description,
                Status = offers.Status,
                Image = offers.Image,

                CreatedDate = offers.CreatedDate
            };
        }

        public async Task<OffersOutput> CreateAsync(OffersInput input, string fileName)
        {
            var offers = new Offers
            {
                Id = Guid.NewGuid(),
                Description = input.Description,
                Status = input.Status,
                Image = fileName, 

                CreatedDate = DateTime.UtcNow
            };

            _context.Offers.Add(offers);
            await _context.SaveChangesAsync();

            return new OffersOutput
            {
                Id = offers.Id,
                Description = offers.Description,
                Status = offers.Status,
                Image = fileName, 

                CreatedDate = offers.CreatedDate
            };
        }
        public async Task<OffersOutput> UpdateAsync(Guid id, OffersInput input, string? fileName)
        {
            // Check if the offer exists
            var offer = await _context.Offers.FindAsync(id);
            if (offer == null)
            {
                return null;
            }

            // Use the existing file name if no new file is uploaded
            string offerImageFileName = fileName ?? offer.Image;

            // Execute the stored procedure to update the record
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [dbo].[OffersUpdate] @Id, @Description, @Status, @Image, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Description", input.Description),
                new SqlParameter("@Status", input.Status),
                new SqlParameter("@Image", string.IsNullOrEmpty(offerImageFileName) ? DBNull.Value : (object)offerImageFileName),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            // Return the updated data
            return new OffersOutput
            {
                Id = id,
                Description = input.Description,
                Status = input.Status,
                Image = offerImageFileName,
                CreatedDate = offer.CreatedDate // Keep the original CreatedDate
            };
        }


    }

}