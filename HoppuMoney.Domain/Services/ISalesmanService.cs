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
    public interface ISalesmanService
    {
        Task<IEnumerable<SalesmanOutput>> GetAsync();
        Task<SalesmanOutput> GetByIdAsync(Guid id);

        Task<SalesmanOutput> CreateAsync(SalesmanInput input, string fileName);
        Task<SalesmanOutput> UpdateAsync(Guid id, SalesmanInput input, string? fileName);
    }

    public class SalesmanService : ISalesmanService
    {
        private readonly HoppuMoneyContext _context;

        public SalesmanService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<SalesmanOutput>> GetAsync()
        {
            return await _context.Salesmen.Select(o => new SalesmanOutput
            {
                Id = o.Id,
                ShopId = o.ShopId,
                RegisterDate = o.RegisterDate,
                ProfilePhoto = o.ProfilePhoto,
            })
                .ToListAsync();
        }

        public async Task<SalesmanOutput> GetByIdAsync(Guid id)
        {
            var salesman = await _context.Salesmen.FindAsync(id);
            if (salesman == null) return null;

            return new SalesmanOutput
            {
                Id = salesman.Id,
                ShopId = salesman.ShopId,
                RegisterDate = salesman.RegisterDate,
                ProfilePhoto = salesman.ProfilePhoto,
            };
        }

        public async Task<SalesmanOutput> CreateAsync(SalesmanInput input, string fileName)
        {
            var salesman = new Salesman
            {
                Id = Guid.NewGuid(),
                ShopId = input.ShopId,
                RegisterDate = input.RegisterDate,
                ProfilePhoto = fileName,
                CreatedDate = DateTime.UtcNow,
            };

            _context.Salesmen.Add(salesman);
            await _context.SaveChangesAsync();

            return new SalesmanOutput
            {
                Id = salesman.Id,
                ShopId = salesman.ShopId,
                RegisterDate = salesman.RegisterDate,
                ProfilePhoto = fileName,
            };
        }
        public async Task<SalesmanOutput> UpdateAsync(Guid id, SalesmanInput input, string? fileName)
        {
            var salesmen = await _context.Salesmen.FindAsync(id);
            if (salesmen == null)
            {
                return null;
            }

            // Use the existing file name if no new file is uploaded
            string profilePhotoFileName = fileName ?? salesmen.ProfilePhoto;
            // Ensure only the file name is stored
            profilePhotoFileName = Path.GetFileName(profilePhotoFileName);

            // Execute the stored procedure to update the record
            await _context.Database.ExecuteSqlRawAsync(
                "EXEC [dbo].[SalesmanUpdate] @Id, @ShopId, @RegisterDate, @ProfilePhoto, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ShopId", input.ShopId),
                new SqlParameter("@RegisterDate", DateTime.UtcNow),
                new SqlParameter("@ProfilePhoto", string.IsNullOrEmpty(profilePhotoFileName) ? DBNull.Value : (object)profilePhotoFileName),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            // Return the updated data
            return new SalesmanOutput
            {
                Id = id,
                ShopId = input.ShopId,
                RegisterDate = DateTime.UtcNow,
                ProfilePhoto = profilePhotoFileName
            };
        }

    }
}
