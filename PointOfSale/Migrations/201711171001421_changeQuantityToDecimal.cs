namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class changeQuantityToDecimal : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.ProductTransactions", "Quantity", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.ProductTransactions", "Quantity", c => c.Int(nullable: false));
        }
    }
}
