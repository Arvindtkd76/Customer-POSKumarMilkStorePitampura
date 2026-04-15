using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public  class User
    {
        public int UserID { get; set; }
        [MaxLength(50)]
        public string FullName { get; set; }
        [Required]
        [MaxLength(25)]
        public string UserName { get; set; }
        [Required]
        [MaxLength(20)]
        public string  Password { get; set; }
        public bool Void { get; set; }

        public DateTime DateTime { get; set; }
    }
}
