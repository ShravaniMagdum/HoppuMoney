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
    public interface IErrorLogService
    {
        Task<IEnumerable<ErrorLogOutput>> GetAsync();
        Task<ErrorLogOutput> GetByIdAsync(Guid id);
        Task<ErrorLogOutput> CreateAsync(ErrorLogInput input);
        Task<ErrorLogOutput> UpdateAsync(Guid id, ErrorLogInput input);
    }

    public class ErrorLogService : IErrorLogService
    {
        private readonly HoppuMoneyContext _context;

        public ErrorLogService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<ErrorLogOutput>> GetAsync()
        {
            return await _context.ErrorLogs
                .Select(o => new ErrorLogOutput
                {
                    Id = o.Id,
                    Method = o.Method,
                    Message = o.Message,
                    StackTrace = o.StackTrace,

                })
                .ToListAsync();
        }

        public async Task<ErrorLogOutput> GetByIdAsync(Guid id)
        {
            var errorLog = await _context.ErrorLogs.FindAsync(id);
            if (errorLog == null) return null;

            return new ErrorLogOutput
            {
                Id = errorLog.Id,
                Method = errorLog.Method,
                Message = errorLog.Message,
                StackTrace = errorLog.StackTrace,
            };
        }


        public async Task<ErrorLogOutput> CreateAsync(ErrorLogInput input)
        {
            var errorLOg = new ErrorLog
            {
                Id = Guid.NewGuid(),
                Method = input.Method,
                Message = input.Message,
                StackTrace = input.StackTrace,
                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.ErrorLogs.Add(errorLOg);
            await _context.SaveChangesAsync();

            return new ErrorLogOutput
            {
                Id = errorLOg.Id,
                Method = errorLOg.Method,
                Message = errorLOg.Message,
                StackTrace = errorLOg.StackTrace,
            };
        }

        public async Task<ErrorLogOutput> UpdateAsync(Guid id, ErrorLogInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC ErrorLogUpdate @Id, @Method, @Message, @StackTrace, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Method", input.Method),
                new SqlParameter("@Message", input.Message),
                new SqlParameter("@StackTrace", input.StackTrace ?? (object)DBNull.Value),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new ErrorLogOutput
            {
                Id = id,
                Method = input.Method,
                Message = input.Message,
                StackTrace = input.StackTrace
            };
        }
    }
}