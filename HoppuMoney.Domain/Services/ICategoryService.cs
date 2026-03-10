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
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryOutput>> GetAsync();
        Task<CategoryOutput> GetByIdAsync(Guid id);
        Task<CategoryOutput> CreateAsync(CategoryInput input);
        Task<CategoryOutput> UpdateAsync(Guid id, CategoryInput input);
    }

    public class CategoryService : ICategoryService
    {
        private readonly HoppuMoneyContext _context;

        public CategoryService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CategoryOutput>> GetAsync()
        {
            return await _context.Categories
                .Select(o => new CategoryOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                    IconPath = o.IconPath,
                })
                .ToListAsync();
        }

        public async Task<CategoryOutput> GetByIdAsync(Guid id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return null;

            return new CategoryOutput
            {
                Id = category.Id,
                Name = category.Name,
                IsActive = category.IsActive,
                IconPath = category.IconPath,
            };
        }


        public async Task<CategoryOutput> CreateAsync(CategoryInput input)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                IconPath = input.IconPath,
                CreatedDate = DateTime.UtcNow

            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return new CategoryOutput
            {
                Id = category.Id,
                Name = category.Name,
                IsActive = category.IsActive,
                IconPath = category.IconPath,
            };
        }

        public async Task<CategoryOutput> UpdateAsync(Guid id, CategoryInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CategoryUpdate @Id, @Name, @IsActive, @IconPath, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive),
                new SqlParameter("@IconPath", input.IconPath ?? (object)DBNull.Value),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CategoryOutput
            {
                Id = id,
                Name = input.Name,
                IsActive = input.IsActive,
                IconPath = input.IconPath
            };
        }
    }


}
