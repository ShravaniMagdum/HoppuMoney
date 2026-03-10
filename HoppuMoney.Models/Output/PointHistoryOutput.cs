using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class PointHistoryOutput
    {
        public Guid Id { get; set; }
        public decimal Point { get; set; }
        public decimal Rupees { get; set; }
        public Guid ShopId { get; set; }
        public DateOnly Date { get; set; }
        public Guid SalesmanId { get; set; }
    }
}
