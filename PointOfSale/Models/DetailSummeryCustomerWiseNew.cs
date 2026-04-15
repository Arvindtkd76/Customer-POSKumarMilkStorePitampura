using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Models
{
    public class DetailSummaryCustomerWiseNew
    {
        public DateTime date { get; set; }
        public string Remark  { get; set; }
        public decimal Amount { get; set; }
        public string TransType { get; set; }
        public int SL { get; set; }

    }
}
