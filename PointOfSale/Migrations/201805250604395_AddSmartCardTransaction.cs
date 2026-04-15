namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddSmartCardTransaction : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.SmartCardTransactions",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Datetime = c.DateTime(nullable: false),
                        CardNumber = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Remark = c.String(nullable: false, maxLength: 50),
                        Customer_ID = c.Int(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Customers", t => t.Customer_ID)
                .Index(t => t.Customer_ID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SmartCardTransactions", "Customer_ID", "dbo.Customers");
            DropIndex("dbo.SmartCardTransactions", new[] { "Customer_ID" });
            DropTable("dbo.SmartCardTransactions");
        }
    }
}
