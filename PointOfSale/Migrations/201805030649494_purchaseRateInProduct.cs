namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class purchaseRateInProduct : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "PurchaseRate", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products", "PurchaseRate");
        }
    }
}
