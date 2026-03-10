using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class CityOfferOutput
    {
        public Guid Id { get; set; }

        public Guid CityId { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        public decimal Amount { get; set; }

        public bool IsActive { get; set; }
    }
}
