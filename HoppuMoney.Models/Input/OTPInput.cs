using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class OTPInput
    {
        public Guid Id { get; set; }
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
        public string OTPType { get; set; }
        public bool IsRead { get; set; }
    }
}



