namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class productTableordervalue : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "OrderValue", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products", "OrderValue");
        }
    }
}
