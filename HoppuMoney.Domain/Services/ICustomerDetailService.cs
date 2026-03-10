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
    public interface ICustomerDetailService
    {
        Task<IEnumerable<CustomerDetailOutput>> GetAsync();
        Task<CustomerDetailOutput> GetByIdAsync(Guid id);
        Task<CustomerDetailOutput> CreateAsync(CustomerDetailInput input);
        Task<CustomerDetailOutput> UpdateAsync(Guid id, CustomerDetailInput input);

    }

    public class CustomerDetailService : ICustomerDetailService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerDetailService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<CustomerDetailOutput>> GetAsync()
        {
            return await _context.CustomerDetails
                .Select(o => new CustomerDetailOutput
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    DateOfBirth = o.DateOfBirth,
                    Anniversary = o.Anniversary,
                    BloodGroup = o.BloodGroup,
                    FamilyMembers = o.FamilyMembers,
                    RegisterDate = o.RegisterDate,
                    ProfilePath = o.ProfilePath,
                    ReferredBy = o.ReferredBy,
                    RegisterBy = o.RegisterBy,
                })
                .ToListAsync();
        }

        public async Task<CustomerDetailOutput> GetByIdAsync(Guid id)
        {
            var customer = await _context.CustomerDetails.FindAsync(id);
            if (customer == null) return null;

            return new CustomerDetailOutput
            {
                Id = customer.Id,
                UserId = customer.UserId,
                DateOfBirth = customer.DateOfBirth,
                Anniversary = customer.Anniversary,
                BloodGroup = customer.BloodGroup,
                FamilyMembers = customer.FamilyMembers,
                RegisterDate = customer.RegisterDate,
                ProfilePath = customer.ProfilePath,
                ReferredBy = customer.ReferredBy,
                RegisterBy = customer.RegisterBy,
            };
        }


        public async Task<CustomerDetailOutput> CreateAsync(CustomerDetailInput input)
        {
            var customer = new CustomerDetails
            {
                Id = Guid.NewGuid(),
                UserId = input.UserId,
                DateOfBirth = input.DateOfBirth,
                Anniversary = input.Anniversary,
                BloodGroup = input.BloodGroup,
                FamilyMembers = input.FamilyMembers,
                RegisterDate = input.RegisterDate,
                ProfilePath = input.ProfilePath,
                ReferredBy = input.ReferredBy,
                RegisterBy = input.RegisterBy,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.CustomerDetails.Add(customer);
            await _context.SaveChangesAsync();

            return new CustomerDetailOutput
            {
                Id = customer.Id,
                UserId = input.UserId,
                DateOfBirth = input.DateOfBirth,
                Anniversary = input.Anniversary,
                BloodGroup = input.BloodGroup,
                FamilyMembers = input.FamilyMembers,
                RegisterDate = input.RegisterDate,
                ProfilePath = input.ProfilePath,
                ReferredBy = input.ReferredBy,
                RegisterBy = input.RegisterBy,
                // CreatedDate = DateTime.UtcNow
            };
        }

        public async Task<CustomerDetailOutput> UpdateAsync(Guid id, CustomerDetailInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC CustomerDetailsUpdate @Id, @UserId,@DateOfBirth, @Anniversary,@BloodGroup,@FamilyMembers,@RegisterDate,@ProfilePath,@ReferredBy,@RegisterBy,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@UserId", input.UserId),
                 new SqlParameter("@DateOfBirth", input.DateOfBirth),
                 new SqlParameter("@Anniversary", input.Anniversary),
                 new SqlParameter("@BloodGroup", input.BloodGroup),
                 new SqlParameter("@FamilyMembers", input.FamilyMembers),
                 new SqlParameter("@RegisterDate", input.RegisterDate),
                  new SqlParameter("@ProfilePath", input.ProfilePath),
                new SqlParameter("@ReferredBy", input.ReferredBy),
                new SqlParameter("@RegisterBy", input.RegisterBy),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new CustomerDetailOutput
            {
                Id = id,
                UserId = input.UserId,
                DateOfBirth = input.DateOfBirth,
                Anniversary = input.Anniversary,
                BloodGroup = input.BloodGroup,
                FamilyMembers = input.FamilyMembers,
                RegisterDate = input.RegisterDate,
                ProfilePath = input.ProfilePath,
                ReferredBy = input.ReferredBy,
                RegisterBy = input.RegisterBy,
            };
        }
    }
}
