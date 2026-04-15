using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace PointOfSale.Models
{
    public class TransactionMaster
    {
        public TransactionMaster()
        {
            ProductTransactions = new List<ProductTransaction>();
        }
        public int ID { get; set; }
        public decimal DiscounFixedtAmount { get; set; }
        public decimal  DiscountPercentageAmount { get; set; }
        public byte DiscountType { get; set; }
        public decimal DeliveryCharge { get; set; }
        
        [Required]
        [MaxLength(20)]
        public string   PaymentMode { get; set; }
        [MaxLength(100)]
        public string Remarks { get; set; }
        public bool Void { get; set; }
        public DateTime CreatedOn { get; set; }
        public int CreatedBy { get; set; }
        public int TokenNumber { get; set; }

        public DateTime? ModifiedOn { get; set; }
        public int ModifiedBy { get; set; }
        [ForeignKey("Customer")]
        public int CustomerID { get; set; }
        public virtual Customer Customer { get; set; }

        public List<ProductTransaction> ProductTransactions { get; set; }

      

    }
}
