using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("ShopPointing")]
   public class ShopPointing : DateEntity
    {
        [Key]
            public Guid Id { get; set; }
            public string Category { get; set; }
            public decimal Points { get; set; }
            public decimal PointsToAdmin { get; set; }
            public decimal Rupees { get; set; }

            public Guid ShopId {  get; set; }
            public decimal PerPaise { get; set; }
            public bool Status { get; set; }
            //public DateTime CreatedDate { get; set; }
            //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }
        
    }
}
