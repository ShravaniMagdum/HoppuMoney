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
    public interface IAlertService
    {
        Task<IEnumerable<AlertOutput>> GetAsync();
        Task<AlertOutput> GetByIdAsync(Guid id);
        Task<AlertOutput> CreateAsync(AlertInput input);
        Task<AlertOutput> UpdateAsync(Guid id, AlertInput input);
    }
    public class AlertService : IAlertService
    {
        private readonly HoppuMoneyContext _context;

        public AlertService(HoppuMoneyContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AlertOutput>> GetAsync()
        {
            return await _context.Alerts
                .Select(o => new AlertOutput
                {
                    Id = o.Id,
                    Type = o.Type,
                    Date = o.Date,
                    SendTo = o.SendTo,
                    Config = o.Config,
                    Subject = o.Subject,
                    IsRead = o.IsRead,
                    IsSent = o.IsSent,

                })
                .ToListAsync();
        }

        public async Task<AlertOutput> GetByIdAsync(Guid id)
        {
            var alert = await _context.Alerts.FindAsync(id);
            if (alert == null) return null;

            return new AlertOutput
            {
                Id = alert.Id,
                Type = alert.Type,
                Date = alert.Date,
                SendTo = alert.SendTo,
                Config = alert.Config,
                Subject = alert.Subject,
                IsRead = alert.IsRead,
                IsSent = alert.IsSent,

            };
        }
        public async Task<AlertOutput> CreateAsync(AlertInput input)
        {
            var alert = new Alerts
            {
                Id = Guid.NewGuid(),
                Type = input.Type,
                Date = input.Date,
                SendTo = input.SendTo,
                Config = input.Config,
                Subject = input.Subject,
                IsRead = input.IsRead,
                IsSent = input.IsSent,
                CreatedDate = DateTime.UtcNow
            };
            _context.Alerts.Add(alert);
            await _context.SaveChangesAsync();

            return new AlertOutput
            {
                Id = alert.Id,
                Type = alert.Type,
                Date = alert.Date,
                SendTo = alert.SendTo,
                Config = alert.Config,
                Subject = alert.Subject,
                IsRead = alert.IsRead,
                IsSent = alert.IsSent,

            };
        }

        public async Task<AlertOutput> UpdateAsync(Guid id, AlertInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC AlertsUpdate @Id, @Type,@Date,@SendTo,@Config,@Subject,@IsRead,@IsSent, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Type", input.Type),
                new SqlParameter("@Date", input.@Date),
                new SqlParameter("@SendTo", input.SendTo),
                new SqlParameter("@Config", input.Config),
                new SqlParameter("@Subject", input.Subject),
                new SqlParameter("@IsRead", input.IsRead),
                new SqlParameter("@IsSent", input.IsSent),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new AlertOutput
            {
                Id = id,
                Type = input.Type,
                Date = input.Date,
                SendTo = input.SendTo,
                Config = input.Config,
                Subject = input.Subject,
                IsRead = input.IsRead,
                IsSent = input.IsSent,

                //UpdatedDate = DateTime.UtcNow
            };
        }
    }
}
