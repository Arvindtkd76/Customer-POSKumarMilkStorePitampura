namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddCustomerIDToSmartCardTransaction : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.SmartCardTransactions", "Customer_ID", "dbo.Customers");
            DropIndex("dbo.SmartCardTransactions", new[] { "Customer_ID" });
            RenameColumn(table: "dbo.SmartCardTransactions", name: "Customer_ID", newName: "CustomerID");
            AlterColumn("dbo.SmartCardTransactions", "CustomerID", c => c.Int(nullable: false));
            CreateIndex("dbo.SmartCardTransactions", "CustomerID");
            AddForeignKey("dbo.SmartCardTransactions", "CustomerID", "dbo.Customers", "ID", cascadeDelete: true);
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SmartCardTransactions", "CustomerID", "dbo.Customers");
            DropIndex("dbo.SmartCardTransactions", new[] { "CustomerID" });
            AlterColumn("dbo.SmartCardTransactions", "CustomerID", c => c.Int());
            RenameColumn(table: "dbo.SmartCardTransactions", name: "CustomerID", newName: "Customer_ID");
            CreateIndex("dbo.SmartCardTransactions", "Customer_ID");
            AddForeignKey("dbo.SmartCardTransactions", "Customer_ID", "dbo.Customers", "ID");
        }
    }
}
