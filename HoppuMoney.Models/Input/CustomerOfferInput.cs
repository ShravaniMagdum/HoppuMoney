using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CustomerOfferInput
    {
        public Guid Id { get; set; }

      public Guid OfferId { get; set; }
        public Guid UserId { get; set; }
        public Guid ShopId { get; set; }
        public DateOnly Date { get; set; }
        public bool IsActive { get; set; }
        public Guid SalesmanId { get; set; }
        public bool IsRedeem { get; set; } 
        //public DateTime CreatedDate { get; set; }
    }
}

