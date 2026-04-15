using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public  class SellerProduct
    {
        public int ID { get; set; }
        public int SellerID { get; set; }
        [ForeignKey("SellerID")]
        public virtual Vendor Vendor { get; set; }

        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public virtual Product Product { get; set; }
    }
}
