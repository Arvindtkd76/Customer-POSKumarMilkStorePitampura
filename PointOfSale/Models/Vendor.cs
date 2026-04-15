using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class Vendor
    {
        public int ID { get; set; }

        [MaxLength(100)]
        public string VendorName { get; set; }
        [MaxLength(150)]
        public string Address { get; set; }
        [MaxLength(12)]
        public string VendorMobile { get; set; }

        public byte[] Image { get; set; }

        [MaxLength(250)]
        public string Notes { get; set; }
        public bool Void { get; set; }

        [MaxLength(15)]
        public string GSTNumber { get; set; }

        [MaxLength(25)]
        public string DealingPerson { get; set; }

        [MaxLength(12)]
        public string DealingPersonMobile { get; set; }

        public DateTime? DateTime { get; set; }

        public bool IsSeller { get; set; }
    }
}
