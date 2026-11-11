using System.Data;
using System.Text.RegularExpressions;
using MedicalStore.Core;
using MedicalStore.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using Xunit;
namespace MedicalStore.Tests;
public sealed class SqlServerFactAttribute : FactAttribute
{
    public SqlServerFactAttribute(){if(string.IsNullOrEmpty(Environment.GetEnvironmentVariable("MEDICALSTORE_TEST_SQL")))Skip="Set MEDICALSTORE_TEST_SQL to an isolated SQL Server test instance (requires CREATE DATABASE).";}
}
public sealed class SqlServerTests
{
    [SqlServerFact]
    public void StoredProceduresAndLegacyImportWorkAgainstRealSqlServer()
    {
        string database="MedicalStoreTest_"+Guid.NewGuid().ToString("N");
        var builder=new SqlConnectionStringBuilder(Environment.GetEnvironmentVariable("MEDICALSTORE_TEST_SQL")){InitialCatalog="master"};
        using var admin=new SqlConnection(builder.ToString());admin.Open();
        using(var create=admin.CreateCommand()){create.CommandText=$"CREATE DATABASE [{database}]";create.ExecuteNonQuery();}
        var directory=Path.Combine(Path.GetTempPath(),database);Directory.CreateDirectory(directory);
        try
        {
            builder.InitialCatalog=database;
            using(var c=new SqlConnection(builder.ToString()))
            {
                c.Open();
                foreach(string batch in Regex.Split(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"sqlserver.sql")),@"^GO\s*$",RegexOptions.Multiline|RegexOptions.IgnoreCase))
                {if(string.IsNullOrWhiteSpace(batch))continue;using var cmd=c.CreateCommand();cmd.CommandText=batch;cmd.ExecuteNonQuery();}
            }
            var store=new Store(new StoreOptions{Provider="SqlServer",SqlServerConnectionString=builder.ToString()});store.Initialize();
            store.SaveProduct(new(0,"O'Brien",ProductKind.Chemical,"G","C","A","g",1.50m,2.25m,0,2,"B",null));var p=store.Products().Single();
            store.SaveProduct(p with{Name="Chemical"});store.SaveSupplier(new(0,"S","C","E","P","A"));var supplier=store.Suppliers().Single();store.SaveSupplier(supplier with{Phone="123"});
            store.SaveRack(new(0,"A","Top"));var rack=store.Racks().Single();store.SaveRack(rack with{Description="Bottom"});
            var today=DateOnly.FromDateTime(DateTime.Today);
            store.Post(new(true,"Supplier",today,0,0,0,"",[new(p.Id,10,1.50m)]));
            var sale=store.Post(new(false,"Customer",today,1,.25m,10,"",[new(p.Id,2.5m,2.25m)]));
            Assert.Equal(4.88m,sale.Total);Assert.Equal(7.5m,store.Products().Single().Stock);Assert.Equal(1,store.Lines(sale.Id).Rows.Count);Assert.Equal(2,store.Invoices().Rows.Count);
            Assert.Throws<InvalidOperationException>(()=>store.Post(new(false,"Customer",today,0,0,0,"",[new(p.Id,1,2),new(p.Id,99,2)])));
            Assert.Equal(7.5m,store.Products().Single().Stock);Assert.Empty(store.LowStock());Assert.Empty(store.Expiring(today));
            store.Export(Path.Combine(directory,"export.json"));
            using(var c=new SqlConnection(builder.ToString()))
            {
                c.Open();using var cmd=c.CreateCommand();cmd.CommandText="""
                CREATE TABLE dbo.Product_Master(ProductID int, ProductName nvarchar(200), GenericName nvarchar(200), CompanyName nvarchar(200), RackNo nvarchar(20), PackName nvarchar(20), PurchageRate decimal(18,2), SaleRate decimal(18,2), Quantity int, ExpiredDate nvarchar(20));
                INSERT dbo.Product_Master VALUES(1,N'Legacy O''Brien',N'Generic',N'Company',N'A1',N'pack',3.50,5.00,20,N'2030-12-31');
                CREATE TABLE dbo.HistoricSale(Id int, Amount decimal(28,8), Image varbinary(max), Remark nvarchar(max));
                INSERT dbo.HistoricSale VALUES(1,1234567890123.12345678,0x010203,N'Original sale');
                """;cmd.ExecuteNonQuery();
            }
            var destination=Path.Combine(directory,"import.db");var messages=LegacyImport.Import(builder.ToString(),destination);
            Assert.Contains(messages,m=>m.Contains("ZERO opening stock"));
            var imported=new Store(new StoreOptions{SqlitePath=destination});Assert.Equal("Legacy O'Brien",imported.Products().Single().Name);Assert.Equal(0,imported.Products().Single().Stock);Assert.Empty(imported.Invoices().Rows.Cast<DataRow>());
            var archive=LegacyImport.ReadArchive(destination,"Legacy_HistoricSale");Assert.Equal("1234567890123.12345678",archive.Rows[0]["Amount"]);Assert.Equal(new byte[]{1,2,3},(byte[])archive.Rows[0]["Image"]);
            using(var c=new SqlConnection(builder.ToString())){c.Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT Quantity FROM dbo.Product_Master";Assert.Equal(20,cmd.ExecuteScalar());}
        }
        finally
        {
            SqlConnection.ClearAllPools();SqliteConnection.ClearAllPools();
            using var drop=admin.CreateCommand();drop.CommandText=$"ALTER DATABASE [{database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [{database}]";drop.ExecuteNonQuery();Directory.Delete(directory,true);
        }
    }
}
