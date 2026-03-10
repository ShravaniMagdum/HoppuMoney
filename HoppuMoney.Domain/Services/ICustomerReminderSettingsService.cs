using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HoppuMoney.Entities;
using HoppuMoney.Models.Input;
using HoppuMoney.Models.Output;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Domain.Services
{
    public interface ICustomerReminderSettingsService
    {
        Task<IEnumerable<CustomerReminderSettingsOutput>> GetAsync();
        Task<CustomerReminderSettingsOutput> GetByIdAsync(Guid Id);
        Task<CustomerReminderSettingsOutput> CreateAsync(CustomerReminderSettingsInput input);
        Task<CustomerReminderSettingsOutput> UpdateAsync(Guid Id, CustomerReminderSettingsInput input);
    }

    public class CustomerReminderSettingsService : ICustomerReminderSettingsService
    {
        private readonly HoppuMoneyContext _context;

        public CustomerReminderSettingsService(HoppuMoneyContext context)
        {
            _context = context;
        }

        // ✅ Get All
        public async Task<IEnumerable<CustomerReminderSettingsOutput>> GetAsync()
        {
            return await _context.CustomerReminderSettings
                .Select(o => new CustomerReminderSettingsOutput
                {
                    Id = o.Id,
                    UserId = o.UserId,
                    DefaultOffsetMinutes = o.DefaultOffsetMinutes,
                    AlarmTone = o.AlarmTone,
                    Vibration = o.Vibration,
                    NotificationsEnabled = o.NotificationsEnabled
                })
                .ToListAsync();
        }

        // ✅ Get By UserId
        public async Task<CustomerReminderSettingsOutput> GetByIdAsync(Guid Id)
        {
            var settings = await _context.CustomerReminderSettings
                .FindAsync(Id);

            if (settings == null) return null;

            return new CustomerReminderSettingsOutput
            {
                Id = settings.Id,
                UserId = settings.UserId,
                DefaultOffsetMinutes = settings.DefaultOffsetMinutes,
                AlarmTone = settings.AlarmTone,
                Vibration = settings.Vibration,
                NotificationsEnabled = settings.NotificationsEnabled
            };
        }

        // ✅ Create
        public async Task<CustomerReminderSettingsOutput> CreateAsync(CustomerReminderSettingsInput input)
        {
            var settings = new CustomerReminderSettings
            {

                UserId = input.UserId,
                DefaultOffsetMinutes = input.DefaultOffsetMinutes,
                AlarmTone = input.AlarmTone,
                Vibration = input.Vibration,
                NotificationsEnabled = input.NotificationsEnabled,
                CreatedDate = DateTime.UtcNow
            };

            _context.CustomerReminderSettings.Add(settings);
            await _context.SaveChangesAsync();

            return new CustomerReminderSettingsOutput
            {
                Id = settings.Id,
                UserId = settings.UserId,
                DefaultOffsetMinutes = settings.DefaultOffsetMinutes,
                AlarmTone = settings.AlarmTone,
                Vibration = settings.Vibration,
                NotificationsEnabled = settings.NotificationsEnabled
            };
        }

        // ✅ Update
        public async Task<CustomerReminderSettingsOutput> UpdateAsync(Guid Id, CustomerReminderSettingsInput input)
        {
            var settings = await _context.CustomerReminderSettings.FindAsync(Id);
            if (settings == null)
                return null;

            settings.DefaultOffsetMinutes = input.DefaultOffsetMinutes;
            settings.AlarmTone = input.AlarmTone;
            settings.Vibration = input.Vibration;
            settings.NotificationsEnabled = input.NotificationsEnabled;
            settings.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new CustomerReminderSettingsOutput
            {
                Id = Id,
                UserId = settings.UserId,
                DefaultOffsetMinutes = settings.DefaultOffsetMinutes,
                AlarmTone = settings.AlarmTone,
                Vibration = settings.Vibration,
                NotificationsEnabled = settings.NotificationsEnabled
            };
        }
    }
}
