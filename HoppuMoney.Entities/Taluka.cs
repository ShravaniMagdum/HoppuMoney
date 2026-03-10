using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Taluka")]
    public class Taluka : DateEntity
    {
        [Key]

        public Guid Id { get; set; }

        [StringLength(100)]
        public Guid DistrictId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("DistrictId")]
        public virtual District District { get; set; }


    }
}
