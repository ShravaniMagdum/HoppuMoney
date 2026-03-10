using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Output
{
    public class OffersOutput
    {
        public Guid Id { get; set; }
        public string Description { get; set; }

        public bool Status { get; set; }
       

        private string _Image;
        public string Image
        {
            get => string.IsNullOrEmpty(_Image) ? null : _Image;
            set => _Image = value;
        }
        public DateTime CreatedDate { get; set; }
    }
}
