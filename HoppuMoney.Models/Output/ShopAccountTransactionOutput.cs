using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;

namespace HoppuMoney.Models.Output
{
    public class ShopAccountTransactionOutput
    {
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }
        
        public string SettlementType { get; set; }

        public decimal Amount { get; set; }

        public string TransactionType { get; set; }

        [StringLength(300)]
        public string RefNo { get; set; }

        [StringLength(300)]
        public string Remark { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }
    }
}
