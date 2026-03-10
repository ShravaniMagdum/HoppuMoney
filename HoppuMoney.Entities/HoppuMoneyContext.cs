using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace HoppuMoney.Entities
{
    public class HoppuMoneyContext : DbContext
    {
        public HoppuMoneyContext() 
        {            
        }

        public HoppuMoneyContext(DbContextOptions<HoppuMoneyContext> options) : base(options)
        {
        }

        public virtual DbSet<Advertisement> Advertisements { get; set; }

        public virtual DbSet<Alerts> Alerts { get; set; }

        public virtual DbSet<Category> Categories { get; set; }

        public virtual DbSet<City> Cities { get; set; }

        public virtual DbSet<CityOffer> CityOffers { get; set; }

        public virtual DbSet<CustomerBilling> CustomerBillings { get; set; }

        public virtual DbSet<CustomerDetails> CustomerDetails { get; set; }

        public virtual DbSet<CustomerOffer> CustomerOffers { get; set; }

        public virtual DbSet<CustomerTotalPoint> CustomerTotalPoints { get; set; }

       

        public virtual DbSet<District> Districts { get; set; }

        public virtual DbSet<ErrorLog> ErrorLogs { get; set; }

        public virtual DbSet<Message> Messages { get; set; }

        public virtual DbSet<Offers> Offers { get; set; }

        public virtual DbSet<OpeningBalance> OpeningBalances { get; set; }

        public virtual DbSet<OTP> OTPs { get; set; }

        public virtual DbSet<PointHistory> PointHistories { get; set; }

        public virtual DbSet<RefferalBonus> RefferalBonus { get; set; }

        public virtual DbSet<Role> Roles { get; set; }

        public virtual DbSet<Salesman> Salesmen { get; set; }

        public virtual DbSet<SearchOfferList> SearchOfferList { get; set; }

        public virtual DbSet<Settings> Settings { get; set; }

        public virtual DbSet<ShopAccount> ShopAccounts { get; set; }

        public virtual DbSet<ShopAccountTransaction> ShopAccountTransactions { get; set; }

        public virtual DbSet<ShopBilling> ShopBillings { get; set; }

        public virtual DbSet<ShopDetails> ShopDetails { get; set; }

        public virtual DbSet<ShopPointing> ShopPointings { get; set; }

        public virtual DbSet<State> States { get; set; }

        public virtual DbSet<Summary> Summaries { get; set; }

        public virtual DbSet<Taluka> Talukas { get; set; }

        public virtual DbSet<User> Users { get; set; }
        public DbSet<MedicineMaster> MedicineMasters { get; set; }

        public DbSet<MealTimeMaster> MealTimeMasters { get; set; }
        public DbSet<MedicineSchedule> MedicineSchedules { get; set; }

        public DbSet<CustomerMedicine> CustomerMedicines { get; set; }
        public DbSet<MedicineIntakeLog> MedicineIntakeLogs { get; set; }

        public DbSet<CustomerReminderSettings> CustomerReminderSettings { get; set; }
        public DbSet<CustomerMealTime> CustomerMealTimes { get; set; }


    }
}
