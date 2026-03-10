using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class LoginInput
    {
        [Required]
        public string Username { get; set; }

        [Phone]
        //public required string MobileNo { get; set; }
        public string Password { get; set; }
    }
}
