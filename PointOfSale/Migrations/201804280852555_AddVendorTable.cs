namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVendorTable : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Vendors",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        VendorName = c.String(nullable: false, maxLength: 100),
                        Address = c.String(maxLength: 150),
                        VendorMobile = c.String(maxLength: 12),
                        Image = c.Binary(),
                        Notes = c.String(maxLength: 250),
                        Void = c.Boolean(nullable: false),
                        GSTNumber = c.String(maxLength: 15),
                        DealingPerson = c.String(maxLength: 25),
                        DealingPersonMobile = c.String(maxLength: 12),
                    })
                .PrimaryKey(t => t.ID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Vendors");
        }
    }
}
