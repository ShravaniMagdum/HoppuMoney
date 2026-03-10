using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("PointHistory")]
    public class PointHistory : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
        public decimal Point { get; set; }
        public decimal Rupees { get; set; }
        public Guid ShopId { get; set; }
        public DateOnly Date { get; set; }
        public Guid SalesmanId { get; set; }
       //public DateTime CreatedDate { get; set; }
       // public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }
        [ForeignKey("SalesmanId")]
        public virtual Salesman Salesman { get; set; }
    }
}
