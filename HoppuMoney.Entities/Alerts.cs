using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Alerts")]
    public class Alerts : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(20)]
        public string Type { get; set; }

        [MaxLength(200)]
        public DateTime Date { get; set; }

        [StringLength(500)]
        public string SendTo { get; set; }

        [MaxLength(200)]
        public string Config { get; set; }

        [MaxLength(200)]
        public string Subject { get; set; }


        public bool IsRead { get; set; }

        public bool IsSent { get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }
    }
}
