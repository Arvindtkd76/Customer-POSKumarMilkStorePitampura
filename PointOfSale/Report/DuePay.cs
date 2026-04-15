using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Report
{


    public class DuePay
    {
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public string Address { get; set; }
        public int SL { get; set; }
    }
}
