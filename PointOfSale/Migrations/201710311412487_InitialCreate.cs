namespace PointOfSale.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        ProductName = c.String(),
                        Image = c.Binary(),
                        SaleRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsFastMovingItem = c.Boolean(nullable: false),
                        Void = c.Boolean(nullable: false),
                        TaxID = c.String(maxLength: 10),
                        CounterId = c.Int(nullable: false),
                        UnitId = c.Int(nullable: false),
                        CategoryId = c.Int(nullable: false),
                        SubCategoryId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .ForeignKey("dbo.Counters", t => t.CounterId, cascadeDelete: true)
                .ForeignKey("dbo.Units", t => t.UnitId, cascadeDelete: true)
                .Index(t => t.CounterId)
                .Index(t => t.UnitId)
                .Index(t => t.CategoryId);
            
            CreateTable(
                "dbo.Counters",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.ProductTransactions",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TaxValue1 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxName1 = c.String(),
                        TaxAppliedOn1 = c.Int(nullable: false),
                        TaxValue2 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxName2 = c.String(),
                        TaxAppliedOn2 = c.Int(nullable: false),
                        TaxValue3 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxName3 = c.String(),
                        TaxAppliedOn3 = c.Int(nullable: false),
                        TaxValue4 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxName4 = c.String(),
                        TaxAppliedOn4 = c.Int(nullable: false),
                        TaxValue5 = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxName5 = c.String(),
                        TaxAppliedOn5 = c.Int(nullable: false),
                        SaleRate = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Void = c.Boolean(nullable: false),
                        Quantity = c.Int(nullable: false),
                        TransactionMasterId = c.Int(nullable: false),
                        CounterName = c.String(maxLength: 50),
                        FinalTax = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ProductID = c.Int(nullable: false),
                        Customer_ID = c.Int(),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Products", t => t.ProductID, cascadeDelete: true)
                .ForeignKey("dbo.Customers", t => t.Customer_ID)
                .ForeignKey("dbo.TransactionMasters", t => t.TransactionMasterId, cascadeDelete: true)
                .Index(t => t.TransactionMasterId)
                .Index(t => t.ProductID)
                .Index(t => t.Customer_ID);
            
            CreateTable(
                "dbo.TransactionMasters",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        DiscounFixedtAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountPercentageAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountType = c.Byte(nullable: false),
                        DeliveryCharge = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentMode = c.String(),
                        Remarks = c.String(),
                        Void = c.Boolean(nullable: false),
                        CreatedOn = c.DateTime(nullable: false),
                        CreatedBy = c.Int(nullable: false),
                        ModifiedOn = c.DateTime(),
                        ModifiedBy = c.Int(nullable: false),
                        CustomerID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Customers", t => t.CustomerID, cascadeDelete: true)
                .Index(t => t.CustomerID);
            
            CreateTable(
                "dbo.Customers",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        CustomerName = c.String(),
                        Address = c.String(),
                        Mobile = c.String(),
                        Phone = c.String(),
                        CreditLimit = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Units",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.SubCategories",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        Void = c.Boolean(nullable: false),
                        CategoryId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ID)
                .ForeignKey("dbo.Categories", t => t.CategoryId, cascadeDelete: true)
                .Index(t => t.CategoryId);
            
            CreateTable(
                "dbo.MessageApiCredentials",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        UserID = c.String(),
                        Password = c.String(),
                        UserType = c.Byte(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.MyPictures",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        FileName = c.String(),
                        Data = c.Binary(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Settings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        NoOfCopiesForInvoice = c.Byte(nullable: false),
                        NoOfCopiesForKOT = c.Byte(nullable: false),
                        PrintKOTorInvoice = c.Byte(nullable: false),
                        EmailID = c.String(),
                        Password = c.String(),
                        SendEmailTo = c.String(),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.TaxSettings",
                c => new
                    {
                        ID = c.Int(nullable: false, identity: true),
                        TaxName = c.String(),
                        TaxValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsTaxApplied = c.Boolean(nullable: false),
                        TaxAppliedOn = c.Byte(nullable: false),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.ID);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        UserID = c.Int(nullable: false, identity: true),
                        FullName = c.String(),
                        UserName = c.String(),
                        Password = c.String(),
                        Void = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.UserID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.SubCategories", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.Products", "UnitId", "dbo.Units");
            DropForeignKey("dbo.ProductTransactions", "TransactionMasterId", "dbo.TransactionMasters");
            DropForeignKey("dbo.TransactionMasters", "CustomerID", "dbo.Customers");
            DropForeignKey("dbo.ProductTransactions", "Customer_ID", "dbo.Customers");
            DropForeignKey("dbo.ProductTransactions", "ProductID", "dbo.Products");
            DropForeignKey("dbo.Products", "CounterId", "dbo.Counters");
            DropForeignKey("dbo.Products", "CategoryId", "dbo.Categories");
            DropIndex("dbo.SubCategories", new[] { "CategoryId" });
            DropIndex("dbo.TransactionMasters", new[] { "CustomerID" });
            DropIndex("dbo.ProductTransactions", new[] { "Customer_ID" });
            DropIndex("dbo.ProductTransactions", new[] { "ProductID" });
            DropIndex("dbo.ProductTransactions", new[] { "TransactionMasterId" });
            DropIndex("dbo.Products", new[] { "CategoryId" });
            DropIndex("dbo.Products", new[] { "UnitId" });
            DropIndex("dbo.Products", new[] { "CounterId" });
            DropTable("dbo.Users");
            DropTable("dbo.TaxSettings");
            DropTable("dbo.Settings");
            DropTable("dbo.MyPictures");
            DropTable("dbo.MessageApiCredentials");
            DropTable("dbo.SubCategories");
            DropTable("dbo.Units");
            DropTable("dbo.Customers");
            DropTable("dbo.TransactionMasters");
            DropTable("dbo.ProductTransactions");
            DropTable("dbo.Counters");
            DropTable("dbo.Products");
            DropTable("dbo.Categories");
        }
    }
}
