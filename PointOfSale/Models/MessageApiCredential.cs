using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public  class MessageApiCredential
    {
        public int ID { get; set; }
        [MaxLength(25)]
        public string UserID { get; set; }
        [MaxLength(20)]
        public string Password { get; set; }
        public byte UserType { get; set; }
    }
}
