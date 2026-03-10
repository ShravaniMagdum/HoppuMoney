using HoppuMoney.Domain.Services;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Domain.Services
{
    public interface IUserService
    {

        Task<UserOutput> CreateAsync(UserInput input);
        Task<string> LoginWithOTPAsync(LoginInputDto input);
      
        Task<IEnumerable<UserOutput>> GetAsync();
        Task<UserOutput> GetByIdAsync(Guid id);
        Task<UserOutput> UpdateAsync(Guid id, UserInput input);

        Task<LoginOutput?> VerifyOTPAsync(OTPVerifyInput input);


    }
    public class UserService : IUserService
    {
        private readonly HoppuMoneyContext _context;
        private readonly IConfiguration _configuration;
        public UserService(HoppuMoneyContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }


        public async Task<IEnumerable<UserOutput>> GetAsync()
        {
            return await _context.Users
                .Select(o => new UserOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    MobileNumber = o.MobileNumber,
                    Email = o.Email,
                    Username = o.Username,
                    Password = o.Password,
                    CityId = o.CityId,
                    Address = o.Address,
                    IsActive = o.IsActive,
                    RoleId = o.RoleId,
                    Verified = o.Verified,
                    IsDelete = o.IsDelete,
                })
                .ToListAsync();
        }
        public async Task<UserOutput> GetByIdAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return new UserOutput
            {
                Id = id,
                Name = user.Name,
                MobileNumber = user.MobileNumber,
                Email = user.Email,
                Username = user.Username,
                Password = user.Password,
                CityId = user.CityId,
                Address = user.Address,
                IsActive = user.IsActive,
                RoleId = user.RoleId,
                Verified = user.Verified,
                IsDelete = user.IsDelete,

            };
        }

        public async Task<UserOutput> CreateAsync(UserInput input)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                MobileNumber = input.MobileNumber,
                Email = input.Email,
                Username = input.Username,
                Password = input.Password,
                CityId = input.CityId,
                Address = input.Address,
                IsActive = input.IsActive,
                RoleId = input.RoleId,
                Verified = input.Verified,
                IsDelete = input.IsDelete,
                CreatedDate = DateTime.UtcNow

            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserOutput
            {
                Id = user.Id,
                Name = user.Name,
                MobileNumber = user.MobileNumber,
                Email = user.Email,
                Username = user.Username,
                Password = user.Password,
                CityId = user.CityId,
                Address = user.Address,
                IsActive = user.IsActive,
                RoleId = user.RoleId,
                Verified = user.Verified,
                IsDelete = user.IsDelete,
            };
        }

        public async Task<UserOutput> UpdateAsync(Guid id, UserInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC UserUpdate @Id, @Name,@MobileNumber, @Email,@Username,@Password,@CityId,@Address,@IsActive,@RoleId,@Verified, @IsDelete,@UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", input.Name),
                 new SqlParameter("@MobileNumber", input.MobileNumber),
                 new SqlParameter("@Email", input.Email),
                 new SqlParameter("@Username", input.Username),
                 new SqlParameter("@Password", input.Password),
                 new SqlParameter("@CityId", input.CityId),
                  new SqlParameter("@Address", input.Address),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@RoleId", input.RoleId),
                new SqlParameter("@Verified", input.Verified),
                new SqlParameter("@IsDelete", input.IsDelete),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new UserOutput
            {
                Id = id,
                Name = input.Name,
                MobileNumber = input.MobileNumber,
                Email = input.Email,
                Username = input.Username,
                Password = input.Password,
                CityId = input.CityId,
                Address = input.Address,
                IsActive = input.IsActive,
                RoleId = input.RoleId,
                Verified = input.Verified,
                IsDelete = input.IsDelete
                //UpdatedDate = DateTime.UtcNow
            };
        }

        public async Task<string> LoginWithOTPAsync(LoginInputDto input)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == input.MobileNumber);
            if (user == null)
                return "User not found";

            var otpCode = new Random().Next(100000, 999999).ToString();

            var otp = new OTP
            {
                Id = Guid.NewGuid(),
                MobileNumber = input.MobileNumber,
                Otp = otpCode,
                OTPType = "Login",
                IsRead = false,
                CreatedDate = DateTime.UtcNow
            };

            _context.OTPs.Add(otp);
            await _context.SaveChangesAsync();


            return $"OTP sent successfully: {otpCode}";
        }

        public async Task<LoginOutput?> VerifyOTPAsync(OTPVerifyInput input)
        {
            var otp = await _context.OTPs
                .Where(o => o.MobileNumber == input.MobileNumber && o.Otp == input.Otp && !o.IsRead)
                .OrderByDescending(o => o.CreatedDate)
                .FirstOrDefaultAsync();

            if (otp == null || (DateTime.UtcNow - otp.CreatedDate).TotalMinutes > 5)
                return null;

            otp.IsRead = true;

            otp.UpdatedDate = DateTime.UtcNow;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.MobileNumber == input.MobileNumber);
            if (user == null) return null;

            user.Verified = true;
            user.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var expiry = DateTime.Now.AddHours(1);
            var token = GenerateJwtToken(user, expiry);

            return new LoginOutput
            {
                Token = token,
                Username = user.Username,
                UserId = user.Id,
                RoleId = user.RoleId,
                Expiry = expiry
            };
        }

        private string GenerateJwtToken(User user, DateTime expiry)
        {
            var claims = new[]
            {
        new Claim(JwtRegisteredClaimNames.Sub, user.MobileNumber),
        new Claim("UserId", user.Id.ToString()),
        new Claim("RoleId", user.RoleId.ToString()),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: expiry,
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
