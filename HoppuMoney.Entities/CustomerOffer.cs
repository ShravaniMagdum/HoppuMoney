using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("CustomerOffer")]
    public class CustomerOffer : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        public Guid OfferId { get; set; }
        public Guid UserId { get; set; }
        public Guid ShopId { get; set; }
        public DateOnly Date { get; set; }
        public bool IsActive { get; set; }
        public Guid SalesmanId { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }

        
        [ForeignKey("OfferId")]
        public virtual Offers Offers { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("SalesmanId")]
        public virtual Salesman Salesman { get; set; }
        public bool IsRedeem { get; set; }

    }
}
