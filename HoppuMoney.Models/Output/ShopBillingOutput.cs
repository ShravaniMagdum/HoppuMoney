using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;

namespace HoppuMoney.Models.Output
{
    public class ShopBillingOutput
    {
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        
    }
}
