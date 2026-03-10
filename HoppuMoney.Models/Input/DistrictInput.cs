using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HoppuMoney.Entities;

namespace HoppuMoney.Models.Input
{
    public class DistrictInput
    {
        public Guid Id { get; set; }
        public Guid StateId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }

    }
}
