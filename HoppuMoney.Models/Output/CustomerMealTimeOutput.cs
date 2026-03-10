using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Output
{
    public class CustomerMealTimeOutput
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid MealTimeId { get; set; }

        public TimeSpan? CustomTime { get; set; }

        public bool IsActive { get; set; }
    }
}
