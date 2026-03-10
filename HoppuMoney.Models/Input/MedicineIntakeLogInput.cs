using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class MedicineIntakeLogInput
    {
        public Guid CustomerMedicineId { get; set; }

        public DateTime ScheduledTime { get; set; }

        public DateTime? TakenTime { get; set; }

        [StringLength(20)]
        public string Status { get; set; }
        // "Scheduled", "Taken", "Missed"
    }
}
