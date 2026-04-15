using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class Customer
    {
        public Customer()
        {
            ProductTransactions = new List<ProductTransaction>();
            SmartCardTransactions = new List<SmartCardTransaction>();
        }
        public int ID { get; set; }
        [Required]
        [MaxLength(100)]
        public string CustomerName { get; set; }
        [MaxLength(150)]
        public string Address { get; set; }
        [MaxLength(12)]
        public string Mobile { get; set; }
        
        public decimal CreditLimit { get; set; }
        public byte[] Image { get; set; }

        [MaxLength(250)]
        public string Notes { get; set; }
        public bool Void { get; set; }
        [MaxLength(12)]
        public string SmartCardSerialNumber { get; set; }

        public decimal OB { get; set; }
        public decimal CB { get; set; }

        public CustomerType CustomerType { get; set; }

        public DateTime  DateTime { get; set; }

        public virtual List<ProductTransaction> ProductTransactions { get; set; }
        public virtual List<SmartCardTransaction> SmartCardTransactions { get; set; }
    }

    public enum CustomerType :byte
    {
        Regular,
        Retailer
    }
}
