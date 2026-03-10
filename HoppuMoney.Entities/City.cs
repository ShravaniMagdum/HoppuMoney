using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("City")]
    public class City : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid TalukaId { get; set; }

        [StringLength(100)]
        public string Name { get; set; }
        public bool IsActive { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("TalukaId")]
        public virtual Taluka Taluka { get; set; }
    }
}
