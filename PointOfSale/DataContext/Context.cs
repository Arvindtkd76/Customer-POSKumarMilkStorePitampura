using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PointOfSale.Models;

namespace PointOfSale.DataContext
{
    public class Context :DbContext
    {
        public Context():base("name=POSConnection")
        {

        }

        //protected override void OnModelCreating(DbModelBuilder modelBuilder)
        //{
        //    Database.SetInitializer<Context>(new DropCreateDatabaseIfModelChanges<Context>());
        //    base.OnModelCreating(modelBuilder);
        //}
        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories{ get; set; }
        public DbSet<Customer>  Customers { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<MyPicture> MyPictures { get; set; }
        public DbSet<TaxSetting> TaxSettings { get; set; }
        public DbSet<ProductTransaction> ProductTransactions { get; set; }
        public DbSet<Counter> Counters { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<Setting> Settings { get; set; }
        public DbSet<TransactionMaster> TransactionMasters { get; set; }
        public DbSet<MessageApiCredential> MessageApiCredentails { get; set; }
        public DbSet<SubCategory> SubCategories { get; set; }
        public DbSet<Vendor> Vendors { get; set; }
        public DbSet<GoodReceipt> GoodReceipts { get; set; }
        public DbSet<SmartCardTransaction> SmartCardTransactions  { get; set; }
        public DbSet<SellerProduct> SellerProducts { get; set; }

        public DbSet<Brand> Brands { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
