using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("CustomerDetails")]
    public class CustomerDetails : DateEntity
    {
         [Key]
         public Guid Id { get; set; }
         public Guid UserId { get; set; }
         public DateOnly DateOfBirth { get; set; }
         public DateOnly Anniversary { get; set; }
         public string BloodGroup { get; set; }
         public int FamilyMembers {  get; set; }
         public DateTime RegisterDate { get; set; }
         public string ProfilePath { get; set; }
         public Guid ReferredBy { get; set; }
         public Guid? RegisterBy { get; set; }
         //public DateTime CreatedDate { get; set; }
         //public DateTime UpdatedDate { get; set; }


        [ForeignKey("UserId")]
        public virtual User User { get; set; }

        [ForeignKey("ReferredBy")]
        public virtual User UserReferredBy { get; set; }

        [ForeignKey("RegisterBy")]
        public virtual User? UserRegisterBy { get; set; }

        //[ForeignKey("RoleId")]
        //public virtual Role Role { get; set; }


    }
}
