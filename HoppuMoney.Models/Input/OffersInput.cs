using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class OffersInput
    {
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Description { get; set; }

        public bool Status { get; set; }

     
        public IFormFile? Image { get; set; }
    }
}
