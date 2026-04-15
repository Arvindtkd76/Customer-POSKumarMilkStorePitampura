namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class newSendMailInfo : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Settings", "LastSentInvoiceNumber", c => c.Int(nullable: false));
            AddColumn("dbo.Settings", "LastSentInvoiceDateTime", c => c.DateTime(nullable: false));
            DropColumn("dbo.TransactionMasters", "LastSentInvoiceNumber");
            DropColumn("dbo.TransactionMasters", "LastSendInvoiceDateTime");
        }
        
        public override void Down()
        {
            AddColumn("dbo.TransactionMasters", "LastSendInvoiceDateTime", c => c.DateTime(nullable: false));
            AddColumn("dbo.TransactionMasters", "LastSentInvoiceNumber", c => c.Int(nullable: false));
            DropColumn("dbo.Settings", "LastSentInvoiceDateTime");
            DropColumn("dbo.Settings", "LastSentInvoiceNumber");
        }
    }
}
