using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class OTPVerifyInput
    {
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
    }
}
