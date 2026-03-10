using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class AlertOutput
    {
        public Guid Id { get; set; }

        public string Type { get; set; }


        public DateTime Date { get; set; }


        public string SendTo { get; set; }


        public string Config { get; set; }


        public string Subject { get; set; }


        public bool IsRead { get; set; }

        public bool IsSent { get; set; }
    }
}
