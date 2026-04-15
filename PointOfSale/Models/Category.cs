using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class Category
    {
        public Category()
        {
            Products = new List<Product>();
            SubCategory = new List<SubCategory>();
        }
        public int ID { get; set; }
        [Required]
        [MaxLength(50)]
        public string Name { get; set; }
        public bool Void { get; set; }
        public  virtual List<Product> Products { get; set; }
        public virtual List<SubCategory> SubCategory { get; set; }
    }
}
