using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Entities
{
    [Table("OTP")]
    public class OTP : DateEntity
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string MobileNumber { get; set; }

        [Required]
        [StringLength(10)]
        public string Otp { get; set; }

        [StringLength(10)]
        public string OTPType { get; set; }

        public bool IsRead { get; set; }
        [Column(TypeName = "datetime")]
        public DateTime? UpdatedDate { get; set; }  // Nullable

        //public DateTime CreatedDate { get; set; }

        //public DateTime UpdatedDate { get; set; }
    }
}
