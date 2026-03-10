using HoppuMoney.Domain.Services;
using HoppuMoney.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Domain.Utilities
{
    public static class DomainExtensions
    {
        public static IServiceCollection AddDomainServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IAdvertisementService, AdvertisementService>();
            services.AddScoped<IAlertService, AlertService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<ICityService, CityService>();
            services.AddScoped<ICityOfferService, CityOfferService>();
            services.AddScoped<ICustomerBillingService, CustomerBillingService>();
            services.AddScoped<ICustomerDetailService, CustomerDetailService>();
            services.AddScoped<ICustomerOfferService, CustomerOfferService>();
            services.AddScoped<ICustomerTotalPointService, CustomerTotalPointService>();
            services.AddScoped<IDistrictService, DistrictService>();
            services.AddScoped<IErrorLogService, ErrorLogService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IOffersService, OffersService>();
            services.AddScoped<IOpeningBalanceService, OpeningBalanceService>();
            services.AddScoped<IOTPService, OTPService>();
            services.AddScoped<IPointHistoryService, PointHistoryService>();
            services.AddScoped<IRefferalBonusService, RefferalBonusService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<ISalesmanService, SalesmanService>();
            services.AddScoped<ISearchOfferListService, SearchOfferListService>();
            services.AddScoped<ISettingService, SettingService>();
            services.AddScoped<IShopAccountService, ShopAccountService>();
            services.AddScoped<IShopAccountTransactionService, ShopAccountTransactionService>();
            services.AddScoped<IShopBillingService, ShopBillingService>();
            services.AddScoped<IShopDetailService, ShopDetailService>();
            services.AddScoped<IShopPointingService, ShopPointingService>();
            services.AddScoped<IStateService, StateService>();
            services.AddScoped<ISummaryService, SummaryService>();
            services.AddScoped<ITalukaService, TalukaService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IMedicineMasterService, MedicineMasterService>();
            services.AddScoped<IMealTimeMasterService, MealTimeMasterService>();
            services.AddScoped<IMedicineScheduleService, MedicineScheduleService>();
            services.AddScoped<ICustomerMedicineService, CustomerMedicineService>();
            services.AddScoped<IMedicineIntakeLogService, MedicineIntakeLogService>();
            services.AddScoped<ICustomerReminderSettingsService, CustomerReminderSettingsService>();
            services.AddScoped<ICustomerMealTimeService, CustomerMealTimeService>();



            return services;
        }
    }
}
