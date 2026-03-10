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
    public interface IAdvertisementService
    {
        Task<IEnumerable<AdvertisementOutput>> GetAsync();
        Task<AdvertisementOutput> GetByIdAsync(Guid id);

        Task<AdvertisementOutput> CreateAsync(AdvertisementInput input);

        Task<AdvertisementOutput> UpdateAsync(Guid id, AdvertisementInput input);
    }

    public class AdvertisementService : IAdvertisementService
    {
        private readonly HoppuMoneyContext _context;

        public AdvertisementService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<AdvertisementOutput>> GetAsync()
        {
            return await _context.Advertisements.Select(o => new AdvertisementOutput
            {
                Id = o.Id,
                Title = o.Title,
                Description = o.Description,
                ImagePath = o.ImagePath,
                ShopId = o.ShopId,
                StartDate = o.StartDate,
                EndDate = o.EndDate,
                Rank = o.Rank,
                IsActive = o.IsActive,
                IsApprove = o.IsApprove,
                IsExpired = o.IsExpired,
            })
                .ToListAsync();
        }

        public async Task<AdvertisementOutput> GetByIdAsync(Guid id)
        {
            var advertisement = await _context.Advertisements.FindAsync(id);
            if (advertisement == null) return null;

            return new AdvertisementOutput
            {
                Id = advertisement.Id,
                Title = advertisement.Title,
                Description = advertisement.Description,
                ImagePath = advertisement.ImagePath,
                ShopId = advertisement.ShopId,
                StartDate = advertisement.StartDate,
                EndDate = advertisement.EndDate,
                Rank = advertisement.Rank,
                IsActive = advertisement.IsActive,
                IsApprove = advertisement.IsApprove,
                IsExpired = advertisement.IsExpired,

            };
        }

        public async Task<AdvertisementOutput> CreateAsync(AdvertisementInput input)
        {
            var advertisement = new Advertisement
            {
                Id = Guid.NewGuid(),
                Title = input.Title,
                Description = input.Description,
                ImagePath = input.ImagePath,
                ShopId = input.ShopId,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                Rank = input.Rank,
                IsActive = input.IsActive,
                IsApprove = input.IsApprove,
                IsExpired = input.IsExpired,
                CreatedDate = DateTime.UtcNow,
            };

            _context.Advertisements.Add(advertisement);
            await _context.SaveChangesAsync();

            return new AdvertisementOutput
            {
                Id = advertisement.Id,
                Title = advertisement.Title,
                Description = advertisement.Description,
                ImagePath = advertisement.ImagePath,
                ShopId = advertisement.ShopId,
                StartDate = advertisement.StartDate,
                EndDate = advertisement.EndDate,
                Rank = advertisement.Rank,
                IsActive = advertisement.IsActive,
                IsApprove = advertisement.IsApprove,
                IsExpired = advertisement.IsExpired,

            };
        }

        public async Task<AdvertisementOutput> UpdateAsync(Guid id, AdvertisementInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC AdvertisementUpdate @Id, @Title, @Description, @ImagePath, @ShopId, @StartDate, @EndDate, @Rank, @IsActive, @IsApprove, @IsExpired, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Title", input.Title),
                new SqlParameter("@Description", input.Description),
                new SqlParameter("@ImagePath", input.ImagePath),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@StartDate", input.StartDate),
                new SqlParameter("@EndDate", input.EndDate),
                new SqlParameter("@Rank", input.Rank),
                new SqlParameter("@IsActive", input.IsActive),
                new SqlParameter("@IsApprove", input.IsApprove),
                new SqlParameter("@IsExpired", input.IsExpired),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new AdvertisementOutput
            {
                Id = id,
                Title = input.Title,
                Description = input.Description,
                ImagePath = input.ImagePath,
                ShopId = input.ShopId,
                StartDate = input.StartDate,
                EndDate = input.EndDate,
                Rank = input.Rank,
                IsActive = input.IsActive,
                IsApprove = input.IsApprove,
                IsExpired = input.IsExpired
            };
        }

    }
}