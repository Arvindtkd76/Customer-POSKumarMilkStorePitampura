namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class tokenNumber : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.ProductTransactions", "TokenNumber", c => c.Int(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.ProductTransactions", "TokenNumber");
        }
    }
}
