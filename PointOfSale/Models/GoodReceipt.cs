using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PointOfSale.Models
{
    public class GoodReceipt
    {
        public GoodReceipt()
        {
            //Product = new Product();
            //Vendor = new Vendor();
            
        }
        public int ID { get; set; }

        public DateTime Date { get; set; }

        public decimal PurchaseRate { get; set; }

        public int Quantity { get; set; }

       //[MaxLength(25)]
        public string Notes { get; set; }

        public  Product Product { get; set; }

        public int ProductID { get; set; }


       

        public  Vendor Vendor { get; set; }

        public int VendorID { get; set; }

        public bool  Void { get; set; }

        

        [NotMapped]
        public int SN { get; set; }

    }
}
