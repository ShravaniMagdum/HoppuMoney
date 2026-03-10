using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class SalesmanOutput
    {
        public Guid Id { get; set; }
        public Guid ShopId { get; set; }
        public DateTime RegisterDate { get; set; }
        private string _profilePhoto;
        public string ProfilePhoto
        {
            get => string.IsNullOrEmpty(_profilePhoto) ? null : _profilePhoto;

            set => _profilePhoto = value;
        }
    }
}
