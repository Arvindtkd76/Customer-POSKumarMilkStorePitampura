using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace PointOfSale.Models
{
   public class Product
   {
       public Product()
       {
           ProductTransactions = new List<ProductTransaction>();
       }
        public int ID { get; set; }
        [MaxLength(100)]
        public string ProductName { get; set; }
        public byte[]  Image { get; set; }
        
        public decimal SaleRate { get; set; }
        public decimal PurchaseRate { get; set; }
        public bool   IsFastMovingItem { get; set; }
       
        public bool Void { get; set; }

       [MaxLength(10)]
       public string TaxID { get; set; }

       public virtual List<ProductTransaction> ProductTransactions { get; set; }

       public int? CounterId { get; set; }
       [ForeignKey("CounterId")]
       public virtual Counter Counter { get; set; }

       public int? UnitId { get; set; }
       [ForeignKey("UnitId")]
       public virtual Unit Unit { get; set; }

       public int? CategoryId { get; set; }
       [ForeignKey("CategoryId")]
       public virtual Category  Category { get; set; }

       public int SubCategoryId { get; set; }

       public DateTime?  DateTime { get; set; }

       public int CaretValue { get; set; }

       public string Colour{ get; set; }
       public int OrderValue { get; set; }
      
      //  public int TaxID { get; set; }
       // [ForeignKey("TaxID")]
      //  public virtual TaxSetting TaxSetting { get; set; }
    }
}
