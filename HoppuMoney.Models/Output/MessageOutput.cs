using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class MessageOutput
    {
        public Guid Id { get; set; }

        public string Birthday { get; set; }
        public string Anniversary { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
