using MedicalStore.Core;
using MedicalStore.Data;
using Microsoft.Data.Sqlite;
using Xunit;
namespace MedicalStore.Tests;
public sealed class StoreTests : IDisposable
{
    private readonly string directory=Path.Combine(Path.GetTempPath(),"medicalstore-tests-"+Guid.NewGuid().ToString("N"));
    private readonly Store store;
    public StoreTests(){Directory.CreateDirectory(directory);store=new(new StoreOptions{SqlitePath=Path.Combine(directory,"store.db")});store.Initialize();}
    public void Dispose(){SqliteConnection.ClearAllPools();Directory.Delete(directory,true);}
    private Product Product(string name="O'Brien",DateOnly? expiry=null)
    {
        store.SaveProduct(new(0,name,ProductKind.Medicine,"Generic","Company","A1","item",3.50m,5m,0,2,"B1",expiry));return store.Products().Last(p=>p.Name==name);
    }
    private InvoiceResult Post(Product p,bool purchase,decimal quantity,decimal rate=5m,decimal discount=0,decimal tax=0,decimal paid=0)
        =>store.Post(new(purchase,"D'Souza",DateOnly.FromDateTime(DateTime.Today),discount,tax,paid,"remark",[new(p.Id,quantity,rate)]));
    [Fact] public void PurchaseAndSalePersistWithExactMoney()
    {
        var p=Product();Post(p,true,10.5m,3.50m);var sale=Post(p,false,2.125m,5m,1m,.25m,10m);
        Assert.Equal(9.88m,sale.Total);Assert.Equal(8.375m,store.Products().Single().Stock);
        var reopened=new Store(store.Options);reopened.Initialize();Assert.Equal(2,reopened.Invoices().Rows.Count);
        Assert.Equal("D'Souza",reopened.Invoices().Rows[1]["Party"]);Assert.Equal(2125L,reopened.Lines(sale.Id).Rows[0]["Quantity"]);
    }
    [Fact] public void FailedSecondLineRollsBackStockAndInvoice()
    {
        var p=Product();Post(p,true,5);
        Assert.Throws<InvalidOperationException>(()=>store.Post(new(false,"Customer",DateOnly.FromDateTime(DateTime.Today),0,0,0,"",[new(p.Id,2,5),new(p.Id,4,5)])));
        Assert.Equal(5,store.Products().Single().Stock);Assert.Single(store.Invoices().Rows.Cast<System.Data.DataRow>());
    }
    [Fact] public void InvalidDiscountRollsBackStock()
    {
        var p=Product();Post(p,true,5);Assert.Throws<ArgumentException>(()=>Post(p,false,1,5,10));Assert.Equal(5,store.Products().Single().Stock);
    }
    [Fact] public void ExpiredProductsCannotBeSold()
    {
        var p=Product(expiry:DateOnly.FromDateTime(DateTime.Today.AddDays(-1)));Post(p,true,3);
        Assert.Throws<InvalidOperationException>(()=>Post(p,false,1));Assert.Equal(3,store.Products().Single().Stock);
    }
    [Fact] public void SqlInjectionTextIsStoredAsData()
    {
        var name="A'); DROP TABLE MS_Product;--";var p=Product(name);Post(p,true,2);Assert.Equal(name,store.Products().Single().Name);
        store.SaveSupplier(new(0,"Supplier O'Brien","C","e","p","a"));Assert.Single(store.Suppliers());
    }
    [Theory] [InlineData(-1)] [InlineData(0)] [InlineData(.0001)]
    public void InvalidQuantityCannotChangeStock(decimal quantity)
    {var p=Product();Assert.Throws<ArgumentException>(()=>Post(p,true,quantity));Assert.Equal(0,store.Products().Single().Stock);Assert.Empty(store.Invoices().Rows.Cast<System.Data.DataRow>());}
    [Fact] public void EditingProductPreservesStock()
    {var p=Product();Post(p,true,4);store.SaveProduct(p with{Name="Edited",Stock=999,SaleRate=7});Assert.Equal(4,store.Products().Single().Stock);Assert.Equal("Edited",store.Products().Single().Name);}
    [Fact] public void StockedProductUnitCannotChange()
    {var p=Product();Post(p,true,2);Assert.Throws<ArgumentException>(()=>store.SaveProduct(p with{Unit="box"}));Assert.Equal("item",store.Products().Single().Unit);}
    [Fact] public void BackupIsRestorableAndCannotOverwriteLiveDatabase()
    {
        var p=Product();Post(p,true,9);var path=Path.Combine(directory,"backup.db");store.Backup(path);
        var restored=new Store(new StoreOptions{SqlitePath=path});Assert.Equal(9,restored.Products().Single().Stock);Assert.Equal(1,restored.Invoices().Rows.Count);
        Assert.Throws<ArgumentException>(()=>store.Backup(store.Options.DatabasePath));Assert.Throws<IOException>(()=>store.Backup(path));
    }
    [Fact] public void ExportContainsLineAndInvoiceAndDoesNotOverwrite()
    {
        var p=Product();Post(p,true,1);var path=Path.Combine(directory,"export.json");store.Export(path);
        using var json=System.Text.Json.JsonDocument.Parse(File.ReadAllText(path));Assert.Equal(1,json.RootElement.GetProperty("AllLines").GetArrayLength());Assert.Equal(1,json.RootElement.GetProperty("Invoices").GetArrayLength());
        Assert.Throws<IOException>(()=>store.Export(path));
    }
    [Fact] public void AlertsAndMasterEditsWork()
    {
        var p=Product(expiry:DateOnly.FromDateTime(DateTime.Today.AddDays(10)));Assert.Single(store.LowStock());Post(p,true,3);Assert.Empty(store.LowStock());Assert.Single(store.Expiring(DateOnly.FromDateTime(DateTime.Today.AddDays(30))));
        store.SaveRack(new(0,"A1","Top"));var r=store.Racks().Single();store.SaveRack(r with{Description="Bottom"});Assert.Equal("Bottom",store.Racks().Single().Description);
        store.SaveSupplier(new(0,"S","C","E","P","A"));var s=store.Suppliers().Single();store.SaveSupplier(s with{Phone="123"});Assert.Equal("123",store.Suppliers().Single().Phone);
    }
    [Fact] public async Task ConcurrentSalesCannotOversell()
    {
        var p=Product();Post(p,true,1);
        async Task<bool> Sell()=>await Task.Run(()=>{try{Post(p,false,1);return true;}catch(InvalidOperationException){return false;}});
        var results=await Task.WhenAll(Sell(),Sell());Assert.Single(results,x=>x);Assert.Equal(0,store.Products().Single().Stock);Assert.Equal(2,store.Invoices().Rows.Count);
    }
    [Fact] public void SalesReportExcludesPurchasesAndTaxAndUsesCostSnapshot()
    {
        var p=Product();Post(p,true,10,3.5m);Post(p,false,2,5,1,.25m,10);
        store.SaveProduct(p with{PurchaseRate=99});var report=Assert.Single(store.SalesReport("Month"));
        Assert.Equal(9,report.SalesBeforeTax);Assert.Equal(.25m,report.Tax);Assert.Equal(7,report.Cost);Assert.Equal(2,report.GrossProfit);Assert.Equal(10,report.Paid);
    }
    [Fact] public void LegacyArchiveRejectsUnknownNames()
    {
        Assert.Empty(LegacyImport.ArchiveTables(store.Options.DatabasePath));Assert.Throws<ArgumentException>(()=>LegacyImport.ReadArchive(store.Options.DatabasePath,"MS_Product; DROP TABLE MS_Product"));
        Assert.Throws<IOException>(()=>LegacyImport.Import("",store.Options.DatabasePath));
    }
}
