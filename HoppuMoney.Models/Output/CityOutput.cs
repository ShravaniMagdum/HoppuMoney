using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class CityOutput
    {
        public Guid Id { get; set; }
        public Guid TalukaId { get; set; }

        [StringLength(100)]
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
