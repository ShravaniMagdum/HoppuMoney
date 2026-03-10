using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class ShopDetailOutput
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateOnly OpeningDate { get; set; }
        public Guid CategoryId { get; set; }

        private string _Avatar;
        public string Avatar
        {
            get => string.IsNullOrEmpty(_Avatar) ? null : _Avatar;
            set => _Avatar = value;
        }
        public DateTime CreatedDate { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public string Location { get; set; }
    }
}
