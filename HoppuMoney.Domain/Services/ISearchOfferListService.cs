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
    public interface ISearchOfferListService
    {
        Task<IEnumerable<SearchOfferListOutput>> GetAsync();
        Task<SearchOfferListOutput> GetByIdAsync(Guid id);
        Task<SearchOfferListOutput> CreateAsync(SearchOfferListInput input);
        Task<SearchOfferListOutput> UpdateAsync(Guid id, SearchOfferListInput input);

    }
    public class SearchOfferListService : ISearchOfferListService
    {
        private readonly HoppuMoneyContext _context;

        public SearchOfferListService(HoppuMoneyContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<SearchOfferListOutput>> GetAsync()
        {
            return await _context.SearchOfferList
                .Select(o => new SearchOfferListOutput
                {
                    Id = o.Id,
                    ReceiverCount = o.ReceiverCount,
                    Description = o.Description,
                    Status = o.Status,


                })
                .ToListAsync();
        }
        public async Task<SearchOfferListOutput> GetByIdAsync(Guid id)
        {
            var sfl = await _context.SearchOfferList.FindAsync(id);
            if (sfl == null) return null;

            return new SearchOfferListOutput
            {
                Id = sfl.Id,
                ReceiverCount = sfl.ReceiverCount,
                Description = sfl.Description,
                Status = sfl.Status,

            };
        }
        public async Task<SearchOfferListOutput> CreateAsync(SearchOfferListInput input)
        {
            var sfl = new SearchOfferList
            {

                Id = Guid.NewGuid(),
                ReceiverCount = input.ReceiverCount,
                Description = input.Description,
                Status = input.Status,


                CreatedDate = DateTime.UtcNow // Ensure CreatedDate is properly set
            };

            _context.SearchOfferList.Add(sfl);
            await _context.SaveChangesAsync();

            return new SearchOfferListOutput
            {
                Id = sfl.Id,
                ReceiverCount = sfl.ReceiverCount,
                Description = sfl.Description,
                Status = sfl.Status,

            };
        }
        public async Task<SearchOfferListOutput> UpdateAsync(Guid id, SearchOfferListInput input)
        {
            await _context.Database.ExecuteSqlRawAsync("EXEC SearchOfferListUpdate @Id, @ReceiverCount, @Description,@Status, @UpdatedDate",
                new SqlParameter("@Id", id),
                new SqlParameter("@ReceiverCount", input.ReceiverCount),
                new SqlParameter("@Description", input.Description),
                new SqlParameter("@Status", input.Status),
                new SqlParameter("@UpdatedDate", DateTime.UtcNow)

                );

            return new SearchOfferListOutput
            {
                Id = id,
                ReceiverCount = input.ReceiverCount,
                Description = input.Description,
                Status = input.Status,
                //UpdatedDate = DateTime.UtcNow
            };
        }

    }
}
