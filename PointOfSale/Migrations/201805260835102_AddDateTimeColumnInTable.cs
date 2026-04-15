namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddDateTimeColumnInTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "DateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.ProductTransactions", "DateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.Customers", "DateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.GoodReceipts", "DateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.Vendors", "DateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.Users", "DateTime", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Users", "DateTime");
            DropColumn("dbo.Vendors", "DateTime");
            DropColumn("dbo.GoodReceipts", "DateTime");
            DropColumn("dbo.Customers", "DateTime");
            DropColumn("dbo.ProductTransactions", "DateTime");
            DropColumn("dbo.Products", "DateTime");
        }
    }
}
