using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("SearchOfferList")]
    public class SearchOfferList : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

       public int ReceiverCount { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }
    }
}
