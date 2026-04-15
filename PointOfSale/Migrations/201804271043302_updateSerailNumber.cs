namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateSerailNumber : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Customers", "SmartCardSerialNumber", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Customers", "SmartCardSerialNumber");
        }
    }
}
