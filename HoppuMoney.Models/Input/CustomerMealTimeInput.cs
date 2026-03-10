using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class CustomerMealTimeInput
    {
        public Guid Id { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid MealTimeId { get; set; }

        // TIME in SQL → TimeSpan in C#
        public TimeSpan? CustomTime { get; set; }

        public bool IsActive { get; set; }
    }
}
