namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateColumnChanges : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.TaxSettings", "TaxName", c => c.String(maxLength: 25));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.TaxSettings", "TaxName", c => c.String(nullable: false, maxLength: 25));
        }

    }
}
