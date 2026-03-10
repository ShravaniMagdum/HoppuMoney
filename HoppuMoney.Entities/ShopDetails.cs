using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("ShopDetails")]
    public class ShopDetails : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateOnly OpeningDate { get; set; }
        public Guid CategoryId { get; set; }

        [MaxLength(100)]
        public string Avatar { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }

        [MaxLength(100)]
        public string Location { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category  { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }

    }
}
