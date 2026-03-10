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
    public interface ISettingService
    {
        Task<IEnumerable<SettingsOutput>> GetAsync();
        Task<SettingsOutput> GetByIdAsync(Guid id);
        Task<SettingsOutput> CreateAsync(SettingsInput input);
        Task<SettingsOutput> UpdateSettingASync(Guid id, SettingsInput input);
    }

    public class SettingService : ISettingService
    {
        private readonly HoppuMoneyContext _context;

        public SettingService(HoppuMoneyContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SettingsOutput>> GetAsync()
        {
            return await _context.Settings
                .Select(o => new SettingsOutput
                {
                    Id = o.Id,
                    Module = o.Module,
                    KeyName = o.KeyName,
                    KeyValue = o.KeyValue,
                    KeyDescription = o.KeyDescription,
                    IsActive = o.IsActive,
                    CreatedDate = o.CreatedDate
                })
                .ToListAsync();
        }

        public async Task<SettingsOutput> GetByIdAsync(Guid id)
        {
            var setting = await _context.Settings.FindAsync(id);
            if (setting == null) return null;

            return new SettingsOutput
            {
                Id = setting.Id,
                Module = setting.Module,
                KeyName = setting.KeyName,
                KeyValue = setting.KeyValue,
                KeyDescription = setting.KeyDescription,
                IsActive = setting.IsActive,
                CreatedDate = setting.CreatedDate
            };
        }
        public async Task<SettingsOutput> CreateAsync(SettingsInput input)
        {
            var setting = new Settings
            {
                Id = Guid.NewGuid(),
                Module = input.Module,
                KeyName = input.KeyName,
                KeyValue = input.KeyValue,
                KeyDescription = input.KeyDescription,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.Settings.Add(setting);
            await _context.SaveChangesAsync();

            return new SettingsOutput
            {
                Id = setting.Id,
                Module = setting.Module,
                KeyName = setting.KeyName,
                KeyValue = setting.KeyValue,
                KeyDescription = setting.KeyDescription,
                IsActive = setting.IsActive,
                CreatedDate = setting.CreatedDate
            };
        }


        public async Task<SettingsOutput> UpdateSettingASync(Guid id, SettingsInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC SettingsUpdate @Id, @Module, @KeyName,@KeyValue,@KeyDescription,@IsActive, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Module", input.Module),
                new SqlParameter("@KeyName", input.KeyName),
                new SqlParameter("@KeyValue", input.KeyValue),
                new SqlParameter("@KeyDescription", input.KeyDescription),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new SettingsOutput
            {
                Id = id,
                Module = input.Module,
                KeyName = input.KeyName,
                KeyValue = input.KeyValue,
                KeyDescription = input.KeyDescription,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
