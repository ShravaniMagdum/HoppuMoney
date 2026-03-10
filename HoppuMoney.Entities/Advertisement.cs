using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{

    [Table("Advertisement")]
    public class Advertisement : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(250)]
        public string Title { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        [MaxLength(200)]
        public string ImagePath { get; set; }

        public Guid ShopId { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public int Rank { get; set; }

        //public int CreatedBy { get; set; }

        public bool IsActive { get; set; }

        public bool IsApprove { get; set; }

        public bool IsExpired { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }

    }
}
