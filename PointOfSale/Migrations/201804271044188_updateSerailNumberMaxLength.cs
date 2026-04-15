namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class updateSerailNumberMaxLength : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Customers", "SmartCardSerialNumber", c => c.String(maxLength: 12));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Customers", "SmartCardSerialNumber", c => c.String());
        }
    }
}
