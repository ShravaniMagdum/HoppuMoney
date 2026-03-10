using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class ShopPointingOutput
    {
        public Guid Id { get; set; }
        public string Category { get; set; }
        public decimal Points { get; set; }
        public decimal PointsToAdmin { get; set; }
        public decimal Rupees { get; set; }

        public Guid ShopId { get; set; }
        public decimal PerPaise { get; set; }
        public bool Status { get; set; }
    }
}
