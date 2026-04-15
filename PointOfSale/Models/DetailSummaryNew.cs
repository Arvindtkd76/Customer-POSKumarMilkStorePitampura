using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Models
{
    public class DetailSummaryNew
    {
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string AmountType { get; set; }
        public int SL { get; set; }

    }
}
