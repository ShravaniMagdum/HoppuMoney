using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("District")]

    public class District : DateEntity
    {
        public Guid Id { get; set; }
        public Guid StateId { get; set; }   
        public string Name { get; set; }
        public bool IsActive { get; set; }
        
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("StateId")]
        public virtual State State {  get; set; }
    }
}
