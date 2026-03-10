using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class ShopBillingInput
    {
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
    }
}
