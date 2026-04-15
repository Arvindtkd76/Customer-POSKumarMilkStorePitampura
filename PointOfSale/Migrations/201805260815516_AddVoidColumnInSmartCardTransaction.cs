namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddVoidColumnInSmartCardTransaction : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.SmartCardTransactions", "Void", c => c.Boolean(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.SmartCardTransactions", "Void");
        }
    }
}
