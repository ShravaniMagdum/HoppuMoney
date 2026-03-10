using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;

namespace HoppuMoney.Models.Input
{
    public class ShopAccountInput
    {
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }

        public decimal TotalBalance { get; set; }
    }
}
