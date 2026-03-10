using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Offers")]
    public class Offers : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Description { get; set; }
      
        public bool Status { get; set; }

        [StringLength(1000)]
        public string Image { get; set; }

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }
    }
}
