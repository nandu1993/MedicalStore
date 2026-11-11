namespace MedicalStore.Data;
internal static class Queries
{
    public const string Schema = """
CREATE TABLE IF NOT EXISTS MS_Product(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name nvarchar(200) NOT NULL, Kind int NOT NULL CHECK(Kind IN (0,1)), GenericName nvarchar(200) NOT NULL, Company nvarchar(200) NOT NULL, Rack nvarchar(200) NOT NULL, Unit nvarchar(50) NOT NULL, PurchaseRate bigint NOT NULL CHECK(PurchaseRate>=0), SaleRate bigint NOT NULL CHECK(SaleRate>=0), Stock bigint NOT NULL CHECK(Stock>=0), ReorderLevel bigint NOT NULL CHECK(ReorderLevel>=0), Batch nvarchar(100) NOT NULL, Expiry nvarchar(10) NULL);
CREATE TABLE IF NOT EXISTS MS_Supplier(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name nvarchar(200) NOT NULL, Company nvarchar(200) NOT NULL, Email nvarchar(200) NOT NULL, Phone nvarchar(100) NOT NULL, Address nvarchar(1000) NOT NULL);
CREATE TABLE IF NOT EXISTS MS_Rack(Id INTEGER PRIMARY KEY AUTOINCREMENT, Name nvarchar(200) NOT NULL UNIQUE, Description nvarchar(1000) NOT NULL);
CREATE TABLE IF NOT EXISTS MS_Invoice(Id INTEGER PRIMARY KEY AUTOINCREMENT, Number nvarchar(100) NOT NULL UNIQUE, IsPurchase int NOT NULL CHECK(IsPurchase IN (0,1)), Party nvarchar(200) NOT NULL, Date nvarchar(10) NOT NULL, Discount bigint NOT NULL CHECK(Discount>=0), Tax bigint NOT NULL CHECK(Tax>=0), Paid bigint NOT NULL CHECK(Paid>=0), Remark nvarchar(1000) NOT NULL, Total bigint NOT NULL CHECK(Total>=0));
CREATE TABLE IF NOT EXISTS MS_Line(Id INTEGER PRIMARY KEY AUTOINCREMENT, InvoiceId bigint NOT NULL REFERENCES MS_Invoice(Id), ProductId bigint NOT NULL REFERENCES MS_Product(Id), Name nvarchar(200) NOT NULL, Unit nvarchar(50) NOT NULL, Quantity bigint NOT NULL CHECK(Quantity>0), Rate bigint NOT NULL CHECK(Rate>=0), Cost bigint NOT NULL CHECK(Cost>=0), Amount bigint NOT NULL CHECK(Amount>=0));
""";
    public static readonly IReadOnlyDictionary<string,string> Sql = new Dictionary<string,string>
    {
        ["Products"] = "SELECT * FROM MS_Product ORDER BY Name",
        ["Suppliers"] = "SELECT * FROM MS_Supplier ORDER BY Name",
        ["Racks"] = "SELECT * FROM MS_Rack ORDER BY Name",
        ["ProductInsert"] = "INSERT INTO MS_Product(Name,Kind,GenericName,Company,Rack,Unit,PurchaseRate,SaleRate,Stock,ReorderLevel,Batch,Expiry) VALUES(@Name,@Kind,@GenericName,@Company,@Rack,@Unit,@PurchaseRate,@SaleRate,0,@ReorderLevel,@Batch,@Expiry)",
        ["ProductUpdate"] = "UPDATE MS_Product SET Name=@Name,Kind=@Kind,GenericName=@GenericName,Company=@Company,Rack=@Rack,Unit=@Unit,PurchaseRate=@PurchaseRate,SaleRate=@SaleRate,ReorderLevel=@ReorderLevel,Batch=@Batch,Expiry=@Expiry WHERE Id=@Id",
        ["SupplierInsert"] = "INSERT INTO MS_Supplier(Name,Company,Email,Phone,Address) VALUES(@Name,@Company,@Email,@Phone,@Address)",
        ["SupplierUpdate"] = "UPDATE MS_Supplier SET Name=@Name,Company=@Company,Email=@Email,Phone=@Phone,Address=@Address WHERE Id=@Id",
        ["RackInsert"] = "INSERT INTO MS_Rack(Name,Description) VALUES(@Name,@Description)",
        ["RackUpdate"] = "UPDATE MS_Rack SET Name=@Name,Description=@Description WHERE Id=@Id",
        ["ProductGet"] = "SELECT * FROM MS_Product WHERE Id=@Id",
        ["StockPurchase"] = "UPDATE MS_Product SET Stock=Stock+@Quantity WHERE Id=@Id",
        ["StockSale"] = "UPDATE MS_Product SET Stock=Stock-@Quantity WHERE Id=@Id AND Stock>=@Quantity",
        ["InvoiceInsert"] = "INSERT INTO MS_Invoice(Number,IsPurchase,Party,Date,Discount,Tax,Paid,Remark,Total) VALUES(@Number,@IsPurchase,@Party,@Date,@Discount,@Tax,@Paid,@Remark,@Total)",
        ["InvoiceId"] = "SELECT Id FROM MS_Invoice WHERE Number=@Number",
        ["LineInsert"] = "INSERT INTO MS_Line(InvoiceId,ProductId,Name,Unit,Quantity,Rate,Cost,Amount) VALUES(@InvoiceId,@ProductId,@Name,@Unit,@Quantity,@Rate,@Cost,@Amount)",
        ["Invoices"] = "SELECT * FROM MS_Invoice ORDER BY Id DESC",
        ["Lines"] = "SELECT * FROM MS_Line WHERE InvoiceId=@InvoiceId ORDER BY Id",
        ["AllLines"] = "SELECT * FROM MS_Line ORDER BY Id",
        ["LowStock"] = "SELECT * FROM MS_Product WHERE Stock<=ReorderLevel ORDER BY Name",
        ["Expiry"] = "SELECT * FROM MS_Product WHERE Expiry IS NOT NULL AND Expiry<=@Until AND Stock>0 ORDER BY Expiry",
    };
}
