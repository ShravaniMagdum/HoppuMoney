using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{

    [Table("User")]
    public class User : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }

        [StringLength(50)]
        public string Username { get; set; }

        [StringLength(50)]
        //[Unicode(false)]
        public string Password { get; set; }

        public Guid CityId { get; set; }
        public string Address { get; set; }
        public bool IsActive { get; set; }

        public Guid RoleId { get; set; }
        public bool Verified { get; set; }
        public bool IsDelete { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDate { get; set; }  // Nullable
        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }


        [ForeignKey("RoleId")]
        public virtual Role Role { get; set; }
        [ForeignKey("CityId")]
        public virtual City City { get; set; }

    }
}
