using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoppuMoney.Infrastructure.Configuration
{
    public class HoppuMoneyDbConfiguration
    {
        public string ConnetionString { get; set; } = default!;
        public void Validaate()
        {
            if (string.IsNullOrEmpty(ConnetionString))
                throw new ArgumentNullException(nameof(ConnetionString));
        }
    }
}
