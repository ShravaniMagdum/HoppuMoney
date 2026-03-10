using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class LoginOutput
    {
        public string Token { get; set; }
        public string Username { get; set; }

        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }
        public DateTime Expiry { get; set; }
    }
}
