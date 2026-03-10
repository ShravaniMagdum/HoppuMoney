using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class SettingsOutput
    {
        public Guid Id { get; set; }

        public string Module { get; set; }
        public string KeyName { get; set; }
        public string KeyValue { get; set; }
        public string KeyDescription { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
