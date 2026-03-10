using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("CustomerMealTime")]
    public class CustomerMealTime : DateEntity
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid MealTimeId { get; set; }

        public TimeSpan? CustomTime { get; set; }

        public bool IsActive { get; set; }

        // Navigation Properties (Recommended)
        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("MealTimeId")]
        public virtual MealTimeMaster MealTimeMaster { get; set; }
    }
}
