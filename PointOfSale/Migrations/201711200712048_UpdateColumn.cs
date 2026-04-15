namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateColumn : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Categories", "Name", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.Products", "ProductName", c => c.String(maxLength: 100));
            AlterColumn("dbo.Counters", "Name", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.ProductTransactions", "TaxName1", c => c.String(maxLength: 50));
            AlterColumn("dbo.ProductTransactions", "TaxName2", c => c.String(maxLength: 50));
            AlterColumn("dbo.ProductTransactions", "TaxName3", c => c.String(maxLength: 50));
            AlterColumn("dbo.ProductTransactions", "TaxName4", c => c.String(maxLength: 50));
            AlterColumn("dbo.ProductTransactions", "TaxName5", c => c.String(maxLength: 50));
            AlterColumn("dbo.TransactionMasters", "PaymentMode", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.TransactionMasters", "Remarks", c => c.String(maxLength: 100));
            AlterColumn("dbo.Customers", "CustomerName", c => c.String(nullable: false, maxLength: 100));
            AlterColumn("dbo.Customers", "Address", c => c.String(maxLength: 150));
            AlterColumn("dbo.Customers", "Mobile", c => c.String(maxLength: 12));
            AlterColumn("dbo.Customers", "Phone", c => c.String(maxLength: 12));
            AlterColumn("dbo.Units", "Name", c => c.String(nullable: false, maxLength: 20));
            AlterColumn("dbo.SubCategories", "Name", c => c.String(nullable: false, maxLength: 50));
            AlterColumn("dbo.MessageApiCredentials", "UserID", c => c.String(maxLength: 25));
            AlterColumn("dbo.MessageApiCredentials", "Password", c => c.String(maxLength: 20));
            AlterColumn("dbo.MyPictures", "FileName", c => c.String(maxLength: 50));
            AlterColumn("dbo.Settings", "EmailID", c => c.String(maxLength: 25));
            AlterColumn("dbo.Settings", "Password", c => c.String(maxLength: 20));
            AlterColumn("dbo.Settings", "SendEmailTo", c => c.String(maxLength: 25));
            AlterColumn("dbo.TaxSettings", "TaxName", c => c.String(nullable: false, maxLength: 25));
            AlterColumn("dbo.Users", "FullName", c => c.String(maxLength: 50));
            AlterColumn("dbo.Users", "UserName", c => c.String(nullable: false, maxLength: 25));
            AlterColumn("dbo.Users", "Password", c => c.String(nullable: false, maxLength: 20));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Users", "Password", c => c.String());
            AlterColumn("dbo.Users", "UserName", c => c.String());
            AlterColumn("dbo.Users", "FullName", c => c.String());
            AlterColumn("dbo.TaxSettings", "TaxName", c => c.String());
            AlterColumn("dbo.Settings", "SendEmailTo", c => c.String());
            AlterColumn("dbo.Settings", "Password", c => c.String());
            AlterColumn("dbo.Settings", "EmailID", c => c.String());
            AlterColumn("dbo.MyPictures", "FileName", c => c.String());
            AlterColumn("dbo.MessageApiCredentials", "Password", c => c.String());
            AlterColumn("dbo.MessageApiCredentials", "UserID", c => c.String());
            AlterColumn("dbo.SubCategories", "Name", c => c.String());
            AlterColumn("dbo.Units", "Name", c => c.String());
            AlterColumn("dbo.Customers", "Phone", c => c.String());
            AlterColumn("dbo.Customers", "Mobile", c => c.String());
            AlterColumn("dbo.Customers", "Address", c => c.String());
            AlterColumn("dbo.Customers", "CustomerName", c => c.String());
            AlterColumn("dbo.TransactionMasters", "Remarks", c => c.String());
            AlterColumn("dbo.TransactionMasters", "PaymentMode", c => c.String());
            AlterColumn("dbo.ProductTransactions", "TaxName5", c => c.String());
            AlterColumn("dbo.ProductTransactions", "TaxName4", c => c.String());
            AlterColumn("dbo.ProductTransactions", "TaxName3", c => c.String());
            AlterColumn("dbo.ProductTransactions", "TaxName2", c => c.String());
            AlterColumn("dbo.ProductTransactions", "TaxName1", c => c.String());
            AlterColumn("dbo.Counters", "Name", c => c.String());
            AlterColumn("dbo.Products", "ProductName", c => c.String());
            AlterColumn("dbo.Categories", "Name", c => c.String());
        }
    }
}
