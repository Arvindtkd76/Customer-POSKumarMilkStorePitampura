namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class dropDateTimeColumnInGoodReceipt : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.GoodReceipts", "DateTime");
        }
        
        public override void Down()
        {
            AddColumn("dbo.GoodReceipts", "DateTime", c => c.DateTime(nullable: false));
        }
    }
}
