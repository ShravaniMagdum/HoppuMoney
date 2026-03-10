using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class MealTimeMasterInput
    {
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        public TimeSpan DefaultTime { get; set; }

        public bool IsActive { get; set; }
    }
}
