namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddColumnnISSEllerInVendor : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Vendors", "IsSeller", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Vendors", "IsSeller");
        }
    }
}
