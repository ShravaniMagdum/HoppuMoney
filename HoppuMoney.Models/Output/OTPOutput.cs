using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class OTPOutput
    {
        public Guid Id { get; set; }
        public string MobileNumber { get; set; }
        public string Otp { get; set; }
        public string OTPType { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
