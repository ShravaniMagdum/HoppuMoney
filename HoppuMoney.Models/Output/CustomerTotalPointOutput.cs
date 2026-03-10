using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class CustomerTotalPointOutput
    {
        public Guid Id { get; set; }
        public decimal Points { get; set; }
        public Guid UserId { get; set; }
    }
}
