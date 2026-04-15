using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace PointOfSale.Models
{
    public class Brand
    {
        public int ID { get; set; }
        [Required]
        [MaxLength(100)]
        public string CompanyName { get; set; }
        [Required]
        [MaxLength(100)]
        public string CompanyAddress { get; set; }
        [MaxLength(20)]
        public string GSTNO { get; set; }


    }
}
