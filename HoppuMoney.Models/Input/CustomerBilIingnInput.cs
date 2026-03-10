using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CustomerBillingInput
    {
        public Guid Id { get; set; }

        
        public string BillNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public Guid ShopId { get; set; }
        public Guid UserId { get; set; }
        public decimal PointDef { get; set; }
        public decimal PointGain { get; set; }
        public decimal PointLoose { get; set; }
        public decimal PointsToAdmin { get; set; }
        public string Comments { get; set; }
        public decimal ReceivedCash { get; set; }
        public string CurrentPointingSystem { get; set; }
        public decimal PointBalance { get; set; }
        public Guid SalesmanId { get; set; }
    }
}
