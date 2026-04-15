namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class GoodReceiptModification : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.GoodReceipts", "ProductID", c => c.Int(nullable: false));
            AddColumn("dbo.GoodReceipts", "VendorID", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.GoodReceipts", "VendorID");
            DropColumn("dbo.GoodReceipts", "ProductID");
        }
    }
}
