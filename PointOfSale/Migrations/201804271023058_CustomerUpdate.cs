namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CustomerUpdate : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "Image", c => c.Binary());
            AddColumn("dbo.Customers", "Notes", c => c.String(maxLength: 250));
            DropColumn("dbo.Customers", "Phone");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Customers", "Phone", c => c.String(maxLength: 12));
            DropColumn("dbo.Customers", "Notes");
            DropColumn("dbo.Customers", "Image");
        }
    }
}
