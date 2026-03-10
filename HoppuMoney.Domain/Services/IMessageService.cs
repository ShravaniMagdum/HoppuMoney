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
    public interface IMessageService
    {
        Task<IEnumerable<MessageOutput>> GetAsync();
        Task<MessageOutput> GetByIdAsync(Guid id);
        Task<MessageOutput> CreateAsync(MessageInput input);
        Task<MessageOutput> UpdateMessageASync(Guid id, MessageInput input);
    }

    public class MessageService : IMessageService
    {
        private readonly HoppuMoneyContext _context;

        public MessageService(HoppuMoneyContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MessageOutput>> GetAsync()
        {
            return await _context.Messages
                .Select(o => new MessageOutput
                {
                    Id = o.Id,
                    Birthday = o.Birthday,
                    Anniversary = o.Anniversary
                })
                .ToListAsync();
        }

        public async Task<MessageOutput> GetByIdAsync(Guid id)
        {
            var message = await _context.Messages.FindAsync(id);
            if (message == null) return null;

            return new MessageOutput
            {
                Id = message.Id,
                Birthday = message.Birthday,
                Anniversary = message.Anniversary
            };
        }

        public async Task<MessageOutput> CreateAsync(MessageInput input)
        {
            var message = new Message
            {
                Id = Guid.NewGuid(),
                Birthday = input.Birthday,
                Anniversary = input.Anniversary,
                CreatedDate = DateTime.UtcNow

            };

            _context.Messages.Add(message);
            await _context.SaveChangesAsync();

            return new MessageOutput
            {
                Id = message.Id,
                Birthday = message.Birthday,
                Anniversary = message.Anniversary,
                CreatedDate = message.CreatedDate

            };
        }

        public async Task<MessageOutput> UpdateMessageASync(Guid id, MessageInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC MessageUpdate @Id, @Birthday, @Anniversary, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Birthday", input.Birthday),
                new SqlParameter("@Anniversary", input.Anniversary),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new MessageOutput
            {
                Id = id,
                Birthday = input.Birthday,
                Anniversary = input.Anniversary,
                //UpdatedDate = DateTime.UtcNow
            };
        }

    }
}
