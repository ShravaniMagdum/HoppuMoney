using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class SalesmanInput
    {
        public Guid Id { get; set; }
        public Guid ShopId { get; set; }
        public DateTime RegisterDate { get; set; }
        public IFormFile? ProfilePhoto { get; set; }
    }
}
