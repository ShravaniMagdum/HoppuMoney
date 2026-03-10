using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Models.Input
{
    public class SearchOfferListInput
    {
        public Guid Id { get; set; }

        public int ReceiverCount { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}
