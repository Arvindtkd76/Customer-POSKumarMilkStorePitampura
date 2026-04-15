namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class unknown : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.SmartCardTransactions", "Remark", c => c.String(maxLength: 50));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.SmartCardTransactions", "Remark", c => c.String(nullable: false, maxLength: 50));
        }
    }
}
