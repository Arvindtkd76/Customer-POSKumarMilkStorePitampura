namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveRequiredFieldOnNameInVendor : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Vendors", "VendorName", c => c.String(maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Vendors", "VendorName", c => c.String(nullable: false, maxLength: 100));
        }
    }
}
