using System;

namespace HoppuMoney.Models.Output
{
    public class MedicineScheduleOutput
    {
        public Guid Id { get; set; }

        public Guid CustomerMedicineId { get; set; }

        public Guid MealTimeId { get; set; }

        public int MinutesOffset { get; set; }

        public bool IsActive { get; set; }
    }
}
