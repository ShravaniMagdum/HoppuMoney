using System;

namespace HoppuMoney.Models.Output
{
    public class MedicineIntakeLogOutput
    {
        public Guid Id { get; set; }

        public Guid CustomerMedicineId { get; set; }

        public DateTime ScheduledTime { get; set; }

        public DateTime? TakenTime { get; set; }

        public string Status { get; set; }
    }
}
