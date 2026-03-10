using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Output
{
    public class MealTimeMasterOutput
    {
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        public TimeSpan DefaultTime { get; set; }

        public bool IsActive { get; set; }
    }
}
