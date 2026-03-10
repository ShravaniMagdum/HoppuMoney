using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class MedicineScheduleInput
    {
        public Guid Id { get; set; }

        public Guid CustomerMedicineId { get; set; }

        public Guid MealTimeId { get; set; }

        // Minutes before (-) or after (+) meal
        public int MinutesOffset { get; set; }

        public bool IsActive { get; set; }
    }
}
