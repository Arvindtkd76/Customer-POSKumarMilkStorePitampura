namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class nullableDateTimeInProductVendor : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Products", "DateTime", c => c.DateTime());
            AlterColumn("dbo.Vendors", "DateTime", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Vendors", "DateTime", c => c.DateTime(nullable: false));
            AlterColumn("dbo.Products", "DateTime", c => c.DateTime(nullable: false));
        }
    }
}
