using System;

namespace HoppuMoney.Models.Output
{
    public class CustomerMedicineOutput
    {
        public Guid Id { get; set; }

        public Guid UserId { get; set; }

        public Guid MedicineId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public int QuantityPerDose { get; set; }

        public bool IsActive { get; set; }
    }
}
