using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("RefferalBonus")]
    public class RefferalBonus : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
        public Guid CityId {  get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal Amount { get; set; }
        public bool IsActive { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("CityId")]
        public virtual City City { get; set; }
    }
}

