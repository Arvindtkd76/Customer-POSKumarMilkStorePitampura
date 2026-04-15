using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class TaxSetting
    {
        public int ID { get; set; }
        [MaxLength(25)]
        public string TaxName { get; set; }
        public decimal TaxValue { get; set; }
        public bool IsTaxApplied { get; set; }
        public byte TaxAppliedOn { get; set; }
        public bool Void { get; set; }
    }
}
