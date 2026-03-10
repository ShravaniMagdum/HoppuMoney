using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class OpeningBalanceOutput
    {
        public Guid Id { get; set; }

        public Guid ShopId { get; set; }

        [StringLength(50)]
        public string PointsType { get; set; }

        public DateOnly FromDate { get; set; }

        public decimal Points { get; set; }

        public decimal ActualAmount { get; set; }

        public string CreatedBy { get; set; }

        public bool IsActive { get; set; }
    }
}
