using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("CustomerBilling")]
    public class CustomerBilling : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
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

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }



        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopMaster { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SalesmanId")]
        public virtual Salesman Salesman { get; set; }

    }
}
