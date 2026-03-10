using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration; 
using Microsoft.EntityFrameworkCore;
using HoppuMoney.Entities;

namespace HoppuMoney.Infrastructure.Utilities
{
    public static class InfrastructureExtensions
    {
        public static IServiceCollection AddHoppuMoneyDb(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var dbConfiguration = configuration.GetSection("Databases:HoppuMoney");
            var connectionString = dbConfiguration["ConnectionString"];
            return serviceCollection.AddDbContext<HoppuMoneyContext>(options => {
                _ = options.UseSqlServer(connectionString);
            });
        }
    }
}
