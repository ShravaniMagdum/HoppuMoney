using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class MessageInput
    {
        public Guid? Id { get; set; }

        [StringLength(100)]
        public string Birthday { get; set; }
        [StringLength(100)]
        public string Anniversary { get; set; }
    }
}
