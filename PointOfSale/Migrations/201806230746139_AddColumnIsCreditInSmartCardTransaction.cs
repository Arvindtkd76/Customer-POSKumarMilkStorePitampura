namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddColumnIsCreditInSmartCardTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SmartCardTransactions", "IsCredit", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.SmartCardTransactions", "IsCredit");
        }
    }
}
