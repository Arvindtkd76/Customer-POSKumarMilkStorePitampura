namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tokenNumberTransactionMaster : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.TransactionMasters", "TokenNumber", c => c.Int(nullable: false));
            DropColumn("dbo.ProductTransactions", "TokenNumber");
        }
        
        public override void Down()
        {
            AddColumn("dbo.ProductTransactions", "TokenNumber", c => c.Int(nullable: false));
            DropColumn("dbo.TransactionMasters", "TokenNumber");
        }
    }
}
