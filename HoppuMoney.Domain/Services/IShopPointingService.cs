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
    public interface IShopPointingService
    {
        Task<IEnumerable<ShopPointingOutput>> GetAsync();
        Task<ShopPointingOutput> GetByIdAsync(Guid id);
        Task<ShopPointingOutput> CreateAsync(ShopPointingInput input);
        Task<ShopPointingOutput> UpdateAsync(Guid id, ShopPointingInput input);
    }
    public class ShopPointingService : IShopPointingService
    {
        private readonly HoppuMoneyContext _context;
        public ShopPointingService(HoppuMoneyContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ShopPointingOutput>> GetAsync()
        {
            return await _context.ShopPointings
               .Select(o => new ShopPointingOutput
               {
                   Id = o.Id,
                   Category = o.Category,
                   Points = o.Points,
                   PointsToAdmin = o.PointsToAdmin,
                   Rupees = o.Rupees,
                   ShopId = o.ShopId,
                   PerPaise = o.PerPaise,
                   Status = o.Status,
               })
               .ToListAsync();
        }
        public async Task<ShopPointingOutput> GetByIdAsync(Guid id)
        {
            var shoppointing = await _context.ShopPointings.FindAsync(id);
            if (shoppointing == null) return null;

            return new ShopPointingOutput
            {
                Id = shoppointing.Id,
                Category = shoppointing.Category,
                Points = shoppointing.Points,
                PointsToAdmin = shoppointing.PointsToAdmin,
                Rupees = shoppointing.Rupees,
                ShopId = shoppointing.ShopId,
                PerPaise = shoppointing.PerPaise,
                Status = shoppointing.Status,
            };
        }
        public async Task<ShopPointingOutput> CreateAsync(ShopPointingInput input)
        {
            var shoppointing = new ShopPointing
            {
                Id = Guid.NewGuid(),
                Category = input.Category,
                Points = input.Points,
                PointsToAdmin = input.PointsToAdmin,
                Rupees = input.Rupees,
                ShopId = input.ShopId,
                PerPaise = input.PerPaise,
                Status = input.Status,
                CreatedDate = DateTime.UtcNow
            };
            _context.ShopPointings.Add(shoppointing);
            await _context.SaveChangesAsync();

            return new ShopPointingOutput
            {
                Id = shoppointing.Id,
                Category = shoppointing.Category,
                Points = shoppointing.Points,
                PointsToAdmin = shoppointing.PointsToAdmin,
                Rupees = shoppointing.Rupees,
                ShopId = shoppointing.ShopId,
                PerPaise = shoppointing.PerPaise,
                Status = shoppointing.Status,
            };
        }

        public async Task<ShopPointingOutput> UpdateAsync(Guid id, ShopPointingInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC ShopPointingUpdate @Id, @Category, @Points, @PointsToAdmin, @Rupees, @ShopId, @PerPaise, @Status, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Category", input.Category),
                new SqlParameter("@Points", input.Points),
                new SqlParameter("@PointsToAdmin", input.PointsToAdmin),
                new SqlParameter("@Rupees", input.Rupees),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@PerPaise", input.PerPaise),
                new SqlParameter("@Status", input.Status),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new ShopPointingOutput
            {
                Id = id,
                Category = input.Category,
                Points = input.Points,
                PointsToAdmin = input.PointsToAdmin,
                Rupees = input.Rupees,
                ShopId = input.ShopId,
                PerPaise = input.PerPaise,
                Status = input.Status
            };
        }
    }
}
