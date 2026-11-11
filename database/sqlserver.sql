-- Run in your existing or newly created MedicalStore database. Existing legacy tables are untouched.
IF OBJECT_ID(N'dbo.MS_Product',N'U') IS NULL CREATE TABLE dbo.MS_Product(Id bigint IDENTITY(1,1) PRIMARY KEY, Name nvarchar(200) NOT NULL, Kind int NOT NULL CHECK(Kind IN (0,1)), GenericName nvarchar(200) NOT NULL, Company nvarchar(200) NOT NULL, Rack nvarchar(200) NOT NULL, Unit nvarchar(50) NOT NULL, PurchaseRate bigint NOT NULL CHECK(PurchaseRate>=0), SaleRate bigint NOT NULL CHECK(SaleRate>=0), Stock bigint NOT NULL CHECK(Stock>=0), ReorderLevel bigint NOT NULL CHECK(ReorderLevel>=0), Batch nvarchar(100) NOT NULL, Expiry nvarchar(10) NULL);
GO
IF OBJECT_ID(N'dbo.MS_Supplier',N'U') IS NULL CREATE TABLE dbo.MS_Supplier(Id bigint IDENTITY(1,1) PRIMARY KEY, Name nvarchar(200) NOT NULL, Company nvarchar(200) NOT NULL, Email nvarchar(200) NOT NULL, Phone nvarchar(100) NOT NULL, Address nvarchar(1000) NOT NULL);
GO
IF OBJECT_ID(N'dbo.MS_Rack',N'U') IS NULL CREATE TABLE dbo.MS_Rack(Id bigint IDENTITY(1,1) PRIMARY KEY, Name nvarchar(200) NOT NULL UNIQUE, Description nvarchar(1000) NOT NULL);
GO
IF OBJECT_ID(N'dbo.MS_Invoice',N'U') IS NULL CREATE TABLE dbo.MS_Invoice(Id bigint IDENTITY(1,1) PRIMARY KEY, Number nvarchar(100) NOT NULL UNIQUE, IsPurchase int NOT NULL CHECK(IsPurchase IN (0,1)), Party nvarchar(200) NOT NULL, Date nvarchar(10) NOT NULL, Discount bigint NOT NULL CHECK(Discount>=0), Tax bigint NOT NULL CHECK(Tax>=0), Paid bigint NOT NULL CHECK(Paid>=0), Remark nvarchar(1000) NOT NULL, Total bigint NOT NULL CHECK(Total>=0));
GO
IF OBJECT_ID(N'dbo.MS_Line',N'U') IS NULL CREATE TABLE dbo.MS_Line(Id bigint IDENTITY(1,1) PRIMARY KEY, InvoiceId bigint NOT NULL REFERENCES MS_Invoice(Id), ProductId bigint NOT NULL REFERENCES MS_Product(Id), Name nvarchar(200) NOT NULL, Unit nvarchar(50) NOT NULL, Quantity bigint NOT NULL CHECK(Quantity>0), Rate bigint NOT NULL CHECK(Rate>=0), Cost bigint NOT NULL CHECK(Cost>=0), Amount bigint NOT NULL CHECK(Amount>=0));
GO
CREATE OR ALTER PROCEDURE dbo.MS_Products 
AS
BEGIN
SELECT * FROM dbo.MS_Product ORDER BY Name;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_Suppliers 
AS
BEGIN
SELECT * FROM dbo.MS_Supplier ORDER BY Name;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_Racks 
AS
BEGIN
SELECT * FROM dbo.MS_Rack ORDER BY Name;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_ProductInsert @Name nvarchar(200),@Kind int,@GenericName nvarchar(200),@Company nvarchar(200),@Rack nvarchar(200),@Unit nvarchar(50),@PurchaseRate bigint,@SaleRate bigint,@ReorderLevel bigint,@Batch nvarchar(100),@Expiry nvarchar(10)
AS
BEGIN
INSERT INTO dbo.MS_Product(Name,Kind,GenericName,Company,Rack,Unit,PurchaseRate,SaleRate,Stock,ReorderLevel,Batch,Expiry) VALUES(@Name,@Kind,@GenericName,@Company,@Rack,@Unit,@PurchaseRate,@SaleRate,0,@ReorderLevel,@Batch,@Expiry);
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_ProductUpdate @Id bigint,@Name nvarchar(200),@Kind int,@GenericName nvarchar(200),@Company nvarchar(200),@Rack nvarchar(200),@Unit nvarchar(50),@PurchaseRate bigint,@SaleRate bigint,@ReorderLevel bigint,@Batch nvarchar(100),@Expiry nvarchar(10)
AS
BEGIN
UPDATE dbo.MS_Product SET Name=@Name,Kind=@Kind,GenericName=@GenericName,Company=@Company,Rack=@Rack,Unit=@Unit,PurchaseRate=@PurchaseRate,SaleRate=@SaleRate,ReorderLevel=@ReorderLevel,Batch=@Batch,Expiry=@Expiry WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_SupplierInsert @Name nvarchar(200),@Company nvarchar(200),@Email nvarchar(200),@Phone nvarchar(100),@Address nvarchar(1000)
AS
BEGIN
INSERT INTO dbo.MS_Supplier(Name,Company,Email,Phone,Address) VALUES(@Name,@Company,@Email,@Phone,@Address);
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_SupplierUpdate @Id bigint,@Name nvarchar(200),@Company nvarchar(200),@Email nvarchar(200),@Phone nvarchar(100),@Address nvarchar(1000)
AS
BEGIN
UPDATE dbo.MS_Supplier SET Name=@Name,Company=@Company,Email=@Email,Phone=@Phone,Address=@Address WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_RackInsert @Name nvarchar(200),@Description nvarchar(1000)
AS
BEGIN
INSERT INTO dbo.MS_Rack(Name,Description) VALUES(@Name,@Description);
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_RackUpdate @Id bigint,@Name nvarchar(200),@Description nvarchar(1000)
AS
BEGIN
UPDATE dbo.MS_Rack SET Name=@Name,Description=@Description WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_ProductGet @Id bigint
AS
BEGIN
SELECT * FROM dbo.MS_Product WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_StockPurchase @Id bigint,@Quantity bigint
AS
BEGIN
UPDATE dbo.MS_Product SET Stock=Stock+@Quantity WHERE Id=@Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_StockSale @Id bigint,@Quantity bigint
AS
BEGIN
UPDATE dbo.MS_Product SET Stock=Stock-@Quantity WHERE Id=@Id AND Stock>=@Quantity;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_InvoiceInsert @Number nvarchar(100),@IsPurchase int,@Party nvarchar(200),@Date nvarchar(10),@Discount bigint,@Tax bigint,@Paid bigint,@Remark nvarchar(1000),@Total bigint
AS
BEGIN
INSERT INTO dbo.MS_Invoice(Number,IsPurchase,Party,Date,Discount,Tax,Paid,Remark,Total) VALUES(@Number,@IsPurchase,@Party,@Date,@Discount,@Tax,@Paid,@Remark,@Total);
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_InvoiceId @Number nvarchar(100)
AS
BEGIN
SELECT Id FROM dbo.MS_Invoice WHERE Number=@Number;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_LineInsert @InvoiceId bigint,@ProductId bigint,@Name nvarchar(200),@Unit nvarchar(50),@Quantity bigint,@Rate bigint,@Cost bigint,@Amount bigint
AS
BEGIN
INSERT INTO dbo.MS_Line(InvoiceId,ProductId,Name,Unit,Quantity,Rate,Cost,Amount) VALUES(@InvoiceId,@ProductId,@Name,@Unit,@Quantity,@Rate,@Cost,@Amount);
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_Invoices 
AS
BEGIN
SELECT * FROM dbo.MS_Invoice ORDER BY Id DESC;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_Lines @InvoiceId bigint
AS
BEGIN
SELECT * FROM dbo.MS_Line WHERE InvoiceId=@InvoiceId ORDER BY Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_AllLines 
AS
BEGIN
SELECT * FROM dbo.MS_Line ORDER BY Id;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_LowStock 
AS
BEGIN
SELECT * FROM dbo.MS_Product WHERE Stock<=ReorderLevel ORDER BY Name;
END;
GO
CREATE OR ALTER PROCEDURE dbo.MS_Expiry @Until nvarchar(10)
AS
BEGIN
SELECT * FROM dbo.MS_Product WHERE Expiry IS NOT NULL AND Expiry<=@Until AND Stock>0 ORDER BY Expiry;
END;
GO
