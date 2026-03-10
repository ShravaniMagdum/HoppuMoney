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
    public interface IStateService
    {
        Task<IEnumerable<StateOutput>> GetAsync();
        Task<StateOutput> GetByIdAsync(Guid id);
        Task<StateOutput> CreateAsync(StateInput input);
        Task<StateOutput> UpdateStateASync(Guid id, StateInput input);

    }

    public class StateService : IStateService
    {
        private readonly HoppuMoneyContext _context;

        public StateService(HoppuMoneyContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<StateOutput>> GetAsync()
        {
            return await _context.States
                .Select(o => new StateOutput
                {
                    Id = o.Id,
                    Name = o.Name,
                    IsActive = o.IsActive,
                })
                .ToListAsync();
        }

        public async Task<StateOutput> GetByIdAsync(Guid id)
        {
            var state = await _context.States.FindAsync(id);
            if (state == null) return null;

            return new StateOutput
            {
                Id = state.Id,
                Name = state.Name,
                IsActive = state.IsActive,
            };
        }


        public async Task<StateOutput> CreateAsync(StateInput input)
        {
            var state = new State
            {
                Id = Guid.NewGuid(),
                Name = input.Name,
                IsActive = input.IsActive,
                CreatedDate = DateTime.UtcNow
            };

            _context.States.Add(state);
            await _context.SaveChangesAsync();

            return new StateOutput
            {
                Id = state.Id,
                Name = state.Name,
                IsActive = state.IsActive,
            };
        }

        public async Task<StateOutput> UpdateStateASync(Guid id, StateInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC StateUpdate @Id, @Name, @IsActive, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@Name", input.Name),
                new SqlParameter("@IsActive", input.IsActive ? 1 : 0),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)
            );

            return new StateOutput
            {
                Id = id,
                Name = input.Name,
                IsActive = input.IsActive,
                //UpdatedDate = DateTime.UtcNow
            };
        }
    }

}
