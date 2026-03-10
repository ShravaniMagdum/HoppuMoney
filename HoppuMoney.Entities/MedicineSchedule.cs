using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("MedicineSchedule")]
    public class MedicineSchedule : DateEntity
    {
        public Guid Id { get; set; }

        public Guid CustomerMedicineId { get; set; }

        public Guid MealTimeId { get; set; }

        public int MinutesOffset { get; set; }

        public bool IsActive { get; set; }

        // 🔗 Navigation properties

        [ForeignKey(nameof(MealTimeId))]
        public virtual MealTimeMaster MealTime { get; set; }

        // Uncomment when CustomerMedicine entity exists
        // [ForeignKey(nameof(CustomerMedicineId))]
        // public virtual CustomerMedicine CustomerMedicine { get; set; }
    }
}
