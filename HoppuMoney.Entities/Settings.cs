using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Settings")]
    public class Settings : DateEntity
    {
        [Key]
        public Guid Id { get; set; }
    
        public string Module {  get; set; }
        public string KeyName { get; set; }
        public string KeyValue { get; set; }
        public string KeyDescription { get; set; }
        public bool IsActive { get; set; }

        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }
    }
}
