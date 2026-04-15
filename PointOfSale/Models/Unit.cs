using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class Unit
    {
        public Unit()
        {
            Products = new List<Product>();
        }
        public int ID { get; set; }
        [Required]
        [MaxLength(20)]
        public string Name { get; set; }
        public bool Void { get; set; }

        //public decimal UnitValue { get; set; }

        public virtual List<Product> Products { get; set; }
    }
}
