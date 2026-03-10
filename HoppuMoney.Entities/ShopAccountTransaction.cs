using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("ShopAccountTransaction")]
    public class ShopAccountTransaction : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }
        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }

        [Required]
        [StringLength(50)]
        public string SettlementType { get; set; }

        public decimal Amount { get; set; }

        [Required]
        [StringLength(50)]
        public string TransactionType { get; set; }

        [StringLength(300)]
        public string RefNo { get; set; }

        [StringLength(300)]
        public string Remark { get; set; }

        public DateOnly FromDate { get; set; }

        public DateOnly ToDate { get; set; }

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }

    }
}
