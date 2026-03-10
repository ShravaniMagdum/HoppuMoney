using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("CustomerTotalPoint")]

    public class CustomerTotalPoint : DateEntity
    {
        public Guid Id { get; set; }    
        public decimal Points { get; set; }
        public Guid UserId { get; set; }
        //public DateTime CreatedDate { get; set; }   
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}
