using System;

namespace HoppuMoney.Models.Output
{
    public class CustomerMedicineBulkOutput
    {
       public int TotalAdded { get; set; }
        public List<Guid> MedicineIds { get; set; } = new();
    }
}
