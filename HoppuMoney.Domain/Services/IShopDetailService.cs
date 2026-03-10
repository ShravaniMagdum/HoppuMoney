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
    public interface IShopDetailService
    {
        Task<IEnumerable<ShopDetailOutput>> GetAsync();
        Task<ShopDetailOutput> GetByIdAsync(Guid id);
        Task<ShopDetailOutput> CreateAsync(ShopDetailInput input, string fileName);
        Task<ShopDetailOutput> UpdateAsync(Guid id, ShopDetailInput input, string? fileName);
    }
    public class ShopDetailService : IShopDetailService
    {
        private readonly HoppuMoneyContext _context;
        public ShopDetailService(HoppuMoneyContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ShopDetailOutput>> GetAsync()
        {
            return await _context.ShopDetails
                .Select(o => new ShopDetailOutput
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    OpeningDate = o.OpeningDate,
                    CategoryId = o.CategoryId,
                    Avatar = o.Avatar,
                    Latitude = o.Latitude,
                    Longitude = o.Longitude,
                    Location = o.Location,
                })
                .ToListAsync();
        }

        public async Task<ShopDetailOutput> GetByIdAsync(Guid id)
        {

            var shop = await _context.ShopDetails.FindAsync(id);
            if (shop == null) return null;

            return new ShopDetailOutput
            {
                Id = id,
                UserId = shop.UserId,
                OpeningDate = shop.OpeningDate,
                CategoryId = shop.CategoryId,
                Avatar = shop.Avatar,
                Latitude = shop.Latitude,
                Longitude = shop.Longitude,
                Location = shop.Location,

            };
        }
        public async Task<ShopDetailOutput> CreateAsync(ShopDetailInput input, string fileName)
        {
            var shop = new ShopDetails
            {
                Id = Guid.NewGuid(),
                UserId = input.UserId,
                OpeningDate = input.OpeningDate,
                CategoryId = input.CategoryId,
                Avatar = fileName,
                Latitude = input.Latitude,
                Longitude = input.Longitude,
                Location = input.Location,
                CreatedDate = DateTime.UtcNow
            };
            _context.ShopDetails.Add(shop);
            await _context.SaveChangesAsync();

            return new ShopDetailOutput
            {
                Id = shop.Id,
                UserId = shop.UserId,
                OpeningDate = shop.OpeningDate,
                CategoryId = shop.CategoryId,
                Avatar = fileName,
                Latitude = shop.Latitude,
                Longitude = shop.Longitude,
            };
        }
        public async Task<ShopDetailOutput> UpdateAsync(Guid id, ShopDetailInput input, string? fileName)
        {
            var shop = await _context.ShopDetails.FindAsync(id);
            if (shop == null)
            {
                return null;
            }

            // Use the existing file name if no new file is uploaded
            string avatarFileName = fileName ?? shop.Avatar;

            // Ensure only the file name is stored
            avatarFileName = Path.GetFileName(avatarFileName);

            // Execute the stored procedure to update the record
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [dbo].[ShopDetailUpdate] @Id, @UserId, @OpeningDate, @CategoryId, @Avatar, @Latitude, @Longitude, @Location, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@UserId", input.UserId),
                new SqlParameter("@OpeningDate", input.OpeningDate),
                new SqlParameter("@CategoryId", input.CategoryId),
                new SqlParameter("@Avatar", string.IsNullOrEmpty(avatarFileName) ? DBNull.Value : (object)avatarFileName),
                new SqlParameter("@Latitude", input.Latitude),
                new SqlParameter("@Longitude", input.Longitude),
                new SqlParameter("@Location", input.Location),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            // Return the updated data
            return new ShopDetailOutput
            {
                Id = id,
                UserId = input.UserId,
                OpeningDate = input.OpeningDate,
                CategoryId = input.CategoryId,
                Avatar = avatarFileName, // Ensure only the file name is returned
                Latitude = input.Latitude,
                Longitude = input.Longitude,
                Location = input.Location,
            };
        }
    }

}
