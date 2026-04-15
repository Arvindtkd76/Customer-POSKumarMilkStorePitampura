using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale
{
    public class PrintData
    {
        public DateTime Date { get; set; }
        public decimal PurchaseRate { get; set; }
        public decimal Amount { get; set; }
        public int Quantity { get; set; }
        public string Notes { get; set; }
        public string ProductName { get; set; }
        public string VendorName { get; set; }
        public int VendorID { get; set; }
    }
}
