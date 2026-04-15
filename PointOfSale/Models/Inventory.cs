using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointOfSale.Models
{
     //foreach (var item in context.GoodReceipts.Include(t => t.Product).Include(t => t.Vendor).Include(t => t.Product.Unit).Where(t => !t.Void && !t.Vendor.IsSeller && DbFunctions.TruncateTime(t.Date) == dtpDate.Value.Date))
     //               {
     //                   grdReceipt.Rows.Add(item.ID, item.Vendor.VendorName, item.Product.ProductName, item.Product.Unit.Name, 
    //item.PurchaseRate, item.Quantity, item.Notes, item.PurchaseRate * item.Quantity);
     //               }
    public class Inventory
    {
        //public int ID { get; set; }
        //public string VendorName { get; set; }
        //public string ProductName { get; set; }
        //public string UnitName { get; set; }
        //public decimal PurchaseRate { get; set; }
        //public decimal Quantity { get; set; }
        //public string Notes { get; set; }
        //public decimal Amount { get { return PurchaseRate * Quantity; } }
        public decimal QuantityInStock { get; set; }
        public int ProductID { get; set; }
    }

   
}
