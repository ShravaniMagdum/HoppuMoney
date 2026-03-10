using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
  public class SummaryInput
    {
        public Guid Id { get; set; }

       
        public int RegisterCustomer { get; set; }
        public decimal PointsOwnCustomer { get; set; }
        public int OtherCustomer { get; set; }
        public decimal PointsOtherCustomer { get; set; }
        public int TotalCount { get; set; }
        public decimal TotalPoints { get; set; }
    }
}
