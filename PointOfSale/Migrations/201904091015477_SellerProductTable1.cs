namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SellerProductTable1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SellerProducts",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        SellerID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Vendors", t => t.SellerID, cascadeDelete: true)
                .Index(t => t.SellerID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SellerProducts", "SellerID", "dbo.Vendors");
            DropIndex("dbo.SellerProducts", new[] { "SellerID" });
            DropTable("dbo.SellerProducts");
        }
    }
}
