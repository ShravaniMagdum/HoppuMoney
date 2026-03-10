using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("ShopBilling")]
    public class ShopBilling : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
        
        public Guid ShopId { get; set; }
        public Guid UserId { get; set; }
        public decimal Amount { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }
        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
