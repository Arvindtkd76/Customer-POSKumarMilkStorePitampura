using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class Setting
    {
        public int ID { get; set; }
        public byte NoOfCopiesForInvoice { get; set; }
        public byte NoOfCopiesForKOT { get; set; }
        public byte PrintKOTorInvoice { get; set; }
        [MaxLength(25)]
        public string EmailID { get; set; }
        [MaxLength(20)]
        public string Password { get; set; }
        [MaxLength(25)]
        public string SendEmailTo { get; set; }
        public int LastSentInvoiceNumber { get; set; }
        public DateTime LastSentInvoiceDateTime { get; set; }

    }
}
