using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("MealTimeMaster")]
    public class MealTimeMaster : DateEntity
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public TimeSpan DefaultTime { get; set; }

        public bool IsActive { get; set; }
    }
}
