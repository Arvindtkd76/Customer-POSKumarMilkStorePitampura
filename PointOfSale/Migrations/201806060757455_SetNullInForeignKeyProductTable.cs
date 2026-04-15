namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class SetNullInForeignKeyProductTable : DbMigration
    {
        public override void Up()
        {
            DropForeignKey("dbo.Products", "CounterId", "dbo.Counters");
            DropForeignKey("dbo.Products", "UnitId", "dbo.Units");
            DropIndex("dbo.Products", new[] { "CounterId" });
            DropIndex("dbo.Products", new[] { "UnitId" });
            AlterColumn("dbo.Products", "CounterId", c => c.Int());
            AlterColumn("dbo.Products", "UnitId", c => c.Int());
            CreateIndex("dbo.Products", "CounterId");
            CreateIndex("dbo.Products", "UnitId");
            AddForeignKey("dbo.Products", "CounterId", "dbo.Counters", "ID");
            AddForeignKey("dbo.Products", "UnitId", "dbo.Units", "ID");
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Products", "UnitId", "dbo.Units");
            DropForeignKey("dbo.Products", "CounterId", "dbo.Counters");
            DropIndex("dbo.Products", new[] { "UnitId" });
            DropIndex("dbo.Products", new[] { "CounterId" });
            AlterColumn("dbo.Products", "UnitId", c => c.Int(nullable: false));
            AlterColumn("dbo.Products", "CounterId", c => c.Int(nullable: false));
            CreateIndex("dbo.Products", "UnitId");
            CreateIndex("dbo.Products", "CounterId");
            AddForeignKey("dbo.Products", "UnitId", "dbo.Units", "ID", cascadeDelete: true);
            AddForeignKey("dbo.Products", "CounterId", "dbo.Counters", "ID", cascadeDelete: true);
        }
    }
}
