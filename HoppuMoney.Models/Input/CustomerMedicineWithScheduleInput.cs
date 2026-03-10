using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CustomerMedicineWithScheduleInput
    {
        public Guid UserId { get; set; }
        public List<CustomerMedicineWithScheduleItemInput> Medicines { get; set; } = [];
    }

    public class CustomerMedicineWithScheduleItemInput
    {
        public Guid MedicineId { get; set; }
        public int QuantityPerDose { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; }

        public List<MedicineScheduleInput> Schedules { get; set; } = [];
    }
}
