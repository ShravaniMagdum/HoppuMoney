using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;


using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface IOTPService
    {
        Task<IEnumerable<OTPOutput>> GetAsync();
        Task<OTPOutput> GetByIdAsync(Guid id);
        Task<OTPOutput> CreateAsync(OTPInput input);
        Task<OTPOutput> UpdateAsync(Guid id, OTPInput input);

    }

    public class OTPService : IOTPService
    {
        private readonly HoppuMoneyContext _context;

        public OTPService(HoppuMoneyContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<OTPOutput>> GetAsync()
        {
            return await _context.OTPs
                .Select(o => new OTPOutput
                {
                    Id = o.Id,
                    MobileNumber = o.MobileNumber,
                    Otp = o.Otp,
                    OTPType = o.OTPType,
                    IsRead = o.IsRead,
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<OTPOutput> GetByIdAsync(Guid id)
        {
            var otp = await _context.OTPs.FindAsync(id);
            if (otp == null) return null;

            return new OTPOutput
            {
                Id = otp.Id,
                MobileNumber = otp.MobileNumber,
                Otp = otp.Otp,
                OTPType = otp.OTPType,
                IsRead = otp.IsRead,
                CreatedDate = otp.CreatedDate
            };
        }

        public async Task<OTPOutput> CreateAsync(OTPInput input)
        {
            var otp = new OTP
            {
                Id = Guid.NewGuid(),
                MobileNumber = input.MobileNumber,
                Otp = input.Otp,
                OTPType = input.OTPType,
                IsRead = input.IsRead,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.OTPs.Add(otp);
            await _context.SaveChangesAsync();

            return new OTPOutput
            {
                Id = otp.Id,
                MobileNumber = otp.MobileNumber,
                Otp = otp.Otp,
                OTPType = otp.OTPType,
                IsRead = otp.IsRead,
                CreatedDate = otp.CreatedDate
            };
        }


        public async Task<OTPOutput> UpdateAsync(Guid id, OTPInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC OTPUpdate @Id, @MobileNumber, @Otp,@OTPType,@IsRead, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@MobileNumber", input.MobileNumber),
                new SqlParameter("@Otp", input.Otp),
                new SqlParameter("@OTPType", input.OTPType),
                new SqlParameter("@IsRead", input.IsRead),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new OTPOutput
            {
                Id = id,
                MobileNumber = input.MobileNumber,
                Otp = input.Otp,
                OTPType = input.OTPType,
                IsRead = input.IsRead,
                //UpdatedDate = DateTime.UtcNow
            };
        }

    }
}
