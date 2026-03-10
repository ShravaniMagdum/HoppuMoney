using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("Salesman")]
    public class Salesman : DateEntity
    {

        public Guid Id { get; set; }              
        public Guid ShopId { get; set; }
        public DateTime RegisterDate { get; set; }
        public string ProfilePhoto {  get; set; }
        //public DateTime CreatedDate { get; set; }
        //public DateTime UpdatedDate { get; set; }

        [ForeignKey("ShopId")]
        public virtual ShopDetails ShopDetails { get; set; }
        

    }
}
