using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("ShopAccount")]
    public class ShopAccount : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }
        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }

        public decimal TotalBalance { get; set; }

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }
    }
}
