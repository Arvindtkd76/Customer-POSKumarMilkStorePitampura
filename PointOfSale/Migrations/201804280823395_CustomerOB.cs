namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class CustomerOB : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "OB", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Customers", "CB", c => c.Decimal(nullable: false, precision: 18, scale: 2));
            AddColumn("dbo.Customers", "CustomerType", c => c.Byte(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Customers", "CustomerType");
            DropColumn("dbo.Customers", "CB");
            DropColumn("dbo.Customers", "OB");
        }
    }
}
