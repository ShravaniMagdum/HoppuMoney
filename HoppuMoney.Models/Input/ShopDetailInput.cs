using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class ShopDetailInput
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateOnly OpeningDate { get; set; }
        public Guid CategoryId { get; set; }

        public IFormFile? Avatar { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Location { get; set; }
    }
}
