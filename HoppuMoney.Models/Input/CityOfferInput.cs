using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CityOfferInput
    {
        public Guid Id { get; set; }

        public Guid CityId { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        public decimal Amount { get; set; }

        public bool IsActive { get; set; }
    }
}
