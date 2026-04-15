using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PointOfSale.Models
{
    public class SmartCardTransaction
    {
        public int ID { get; set; }
        public DateTime Datetime { get; set; }
        public int CardNumber { get; set; }
        public decimal Amount { get; set; }

        [MaxLength(50)]
        public string Remark { get; set; }

        //public int? CustomerID { get; set; }
        //[ForeignKey("CustomerID")]
        //public virtual Customer Customer { get; set; }

        public Customer Customer { get; set; }
        public int CustomerID { get; set; }

        public bool Void { get; set; }
        public bool IsCredit { get; set; }
    }
}
