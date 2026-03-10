using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("MedicineIntakeLog")]
    public class MedicineIntakeLog : DateEntity
    {
        public Guid Id { get; set; }

        public Guid CustomerMedicineId { get; set; }

        public DateTime ScheduledTime { get; set; }

        public DateTime? TakenTime { get; set; }

        public string Status { get; set; }
        // Example values: "Scheduled", "Taken", "Missed"

        [ForeignKey(nameof(CustomerMedicineId))]
        public virtual CustomerMedicine CustomerMedicine { get; set; }
    }
}
