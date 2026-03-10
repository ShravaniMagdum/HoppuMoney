using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Message")]
    public class Message : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Birthday { get; set; }

        [StringLength(100)]
        public string Anniversary { get; set; }

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }
    }
}
