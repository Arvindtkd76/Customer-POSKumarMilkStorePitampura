namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DropUnitValueColumnInUnit : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.Units", "UnitValue");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Units", "UnitValue", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
    }
}
