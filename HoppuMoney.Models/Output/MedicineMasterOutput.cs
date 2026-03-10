using System;
using System.ComponentModel.DataAnnotations;

namespace HoppuMoney.Models.Output
{
    public class MedicineMasterOutput
    {
        public Guid Id { get; set; }

        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Type { get; set; }

        [StringLength(50)]
        public string Strength { get; set; }

        public bool IsActive { get; set; }
    }
}
