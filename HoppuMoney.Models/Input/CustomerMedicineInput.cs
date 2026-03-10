using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class CustomerMedicineInput
    {
        public Guid? UserId { get; set; }

        public Guid MedicineId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        [Range(1, 1000)]
        public int QuantityPerDose { get; set; }

        public bool IsActive { get; set; }

        public List<MedicineScheduleInput>? Schedules { get; set; }
    }
}
