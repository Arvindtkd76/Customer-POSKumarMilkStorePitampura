using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PointOfSale.Models
{
    public class ProductTransaction
    {

        public int ID { get; set; }

        public decimal TaxValue1 { get; set; }
        [MaxLength(50)]
        public string TaxName1 { get; set; }
        public int TaxAppliedOn1 { get; set; }

        public decimal TaxValue2 { get; set; }
        [MaxLength(50)]
        public string TaxName2 { get; set; }
        public int TaxAppliedOn2 { get; set; }

        public decimal TaxValue3 { get; set; }
        [MaxLength(50)]
        public string TaxName3 { get; set; }
        public int TaxAppliedOn3 { get; set; }

        public decimal TaxValue4 { get; set; }
        [MaxLength(50)]
        public string TaxName4 { get; set; }
        public int TaxAppliedOn4 { get; set; }

        public decimal TaxValue5{ get; set; }
        [MaxLength(50)]
        public string TaxName5 { get; set; }
        public int TaxAppliedOn5 { get; set; }

        public decimal SaleRate { get; set; }
        public bool Void { get; set; }
        public decimal Quantity { get; set; }

        [ForeignKey("TransactionMaster")]
        public int TransactionMasterId { get; set; }
        public virtual TransactionMaster TransactionMaster { get; set; }

        [MaxLength(50)]
        public string CounterName { get; set; }

        public decimal Total
        {
            get
            {
                return Math.Round(SaleRate + FinalTax,2);
            }
        }

        public decimal TaxTotal
        {
            get
            {
                return FinalTax * Quantity;
            }
        }

        [NotMapped]
        public string ProductName{  get;set; }

        [NotMapped]
        public string UnitName { get; set; }

       

        public decimal AmountWithTax 
        {
            get
            {
               return  Math.Round( Quantity*Total,2) ;
            }
        }
        public decimal AmountWithoutTax
        {
            get
            {
                return Quantity * SaleRate;
            }
        }
        public decimal FinalTax { get; set; }

        [NotMapped]
        public int SL { get; set; }

        [ForeignKey("Product")]
        public int ProductID { get; set; }
        public virtual Product Product { get; set; }

        public DateTime DateTime { get; set; }
    }
}
