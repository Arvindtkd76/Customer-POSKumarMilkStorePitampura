namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class sellerproductTable2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SellerProducts", "ProductID", c => c.Int(nullable: false));
            CreateIndex("dbo.SellerProducts", "ProductID");
            AddForeignKey("dbo.SellerProducts", "ProductID", "dbo.Products", "ID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SellerProducts", "ProductID", "dbo.Products");
            DropIndex("dbo.SellerProducts", new[] { "ProductID" });
            DropColumn("dbo.SellerProducts", "ProductID");
        }
    }
}
