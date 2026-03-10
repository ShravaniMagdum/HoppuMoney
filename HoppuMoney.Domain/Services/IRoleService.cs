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
    public interface IRoleService
    {
        Task<IEnumerable<RoleOutput>> GetAsync();
        Task<RoleOutput> GetByIdAsync(Guid id);
        Task<RoleOutput> CreateAsync(RoleInput input);

        Task<RoleOutput> UpdateAsync(Guid id, RoleInput input);
        Task<bool> DeleteAsync(Guid id);

    }

    public class RoleService : IRoleService
    {
        private readonly HoppuMoneyContext _context;

        public RoleService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<RoleOutput>> GetAsync()
        {
            return await _context.Roles
                .Select(o => new RoleOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                })
                .ToListAsync();
        }

        public async Task<RoleOutput> GetByIdAsync(Guid id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return null;

            return new RoleOutput
            {
                Id = role.Id,
                Name = role.Name,
                IsActive = role.IsActive,
            };
        }


        public async Task<RoleOutput> CreateAsync(RoleInput input)
        {
            var role = new Role
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

            return new RoleOutput
            {
                Id = role.Id,
                Name = role.Name,
                IsActive = role.IsActive,
            };
        }


        public async Task<RoleOutput> UpdateAsync(Guid id, RoleInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC RoleUpdate @Id, @Name, @IsActive, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new RoleOutput
            {
                Id = id,
                Name = input.Name,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null) return false;

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
