using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoppuMoney.Entities
{
    [Table("CustomerMedicine")]
    public class CustomerMedicine : DateEntity
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }
        public Guid MedicineId { get; set; }

        // 📅 Treatment Period
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // 💊 Dosage
        public int QuantityPerDose { get; set; }

        public bool IsActive { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; }

        [ForeignKey(nameof(MedicineId))]
        public MedicineMaster Medicine { get; set; }

      
    }
}
