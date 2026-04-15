using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Models
{
    public class PaymentCollection
    {
        public string PaymentMode { get; set; }
        public decimal Amount { get; set; }
    }

    public class DetailSummary
    {
        public string CounterName { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal Amount { get; set; }
        public decimal PercentageAmount { get; set; }

    }
   
}
