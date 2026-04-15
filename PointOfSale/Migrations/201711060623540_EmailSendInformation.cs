namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class EmailSendInformation : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TransactionMasters", "LastSentInvoiceNumber", c => c.Int(nullable: false));
            AddColumn("dbo.TransactionMasters", "LastSendInvoiceDateTime", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.TransactionMasters", "LastSendInvoiceDateTime");
            DropColumn("dbo.TransactionMasters", "LastSentInvoiceNumber");
        }
    }
}
