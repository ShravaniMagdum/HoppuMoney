using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Input
{
    public class CustomerMedicineBulkInput
    {
        public Guid UserId { get; set; }
        public List<CustomerMedicineInput> Medicines { get; set; } = new();
      

    }
}
