using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Report
{
    public class CounterWise
    {
        public string Name { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
    }

    public class UserWise
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentModeWise
    {
        public string Name { get; set; }
        public decimal Amount { get; set; }
    }
}
