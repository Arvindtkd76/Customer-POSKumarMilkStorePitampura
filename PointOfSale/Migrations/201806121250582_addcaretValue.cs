namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addcaretValue : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "CaretValue", c => c.Int(nullable: false));
            AlterColumn("dbo.GoodReceipts", "Quantity", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.GoodReceipts", "Quantity", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            DropColumn("dbo.Products", "CaretValue");
        }
    }
}
