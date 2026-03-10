using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("OpeningBalance")]
    public class OpeningBalance : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }

        [StringLength(50)]
        public string PointsType { get; set; }

        public DateOnly FromDate { get; set; }

        public decimal Points { get; set; }

        public decimal ActualAmount { get; set; }

        public string CreatedBy { get; set; }

        public bool IsActive { get; set; }

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }

    }
}
