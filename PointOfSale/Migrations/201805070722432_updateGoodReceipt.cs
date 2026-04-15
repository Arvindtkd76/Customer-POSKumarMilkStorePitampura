namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateGoodReceipt : DbMigration
    {
        public override void Up()
        {
            CreateIndex("dbo.GoodReceipts", "ProductID");
            CreateIndex("dbo.GoodReceipts", "VendorID");
            AddForeignKey("dbo.GoodReceipts", "ProductID", "dbo.Products", "ID", cascadeDelete: true);
            AddForeignKey("dbo.GoodReceipts", "VendorID", "dbo.Vendors", "ID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.GoodReceipts", "VendorID", "dbo.Vendors");
            DropForeignKey("dbo.GoodReceipts", "ProductID", "dbo.Products");
            DropIndex("dbo.GoodReceipts", new[] { "VendorID" });
            DropIndex("dbo.GoodReceipts", new[] { "ProductID" });
        }
    }
}
