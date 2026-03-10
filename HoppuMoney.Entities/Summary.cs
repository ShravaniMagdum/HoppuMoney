using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Summary")]
   public  class Summary : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
        public int RegisterCustomer { get; set; }
        public decimal PointsOwnCustomer { get; set; }
        public int OtherCustomer { get; set; }
        public decimal PointsOtherCustomer { get; set; }
         public int TotalCount { get; set; }
        public decimal TotalPoints { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

    }
}
