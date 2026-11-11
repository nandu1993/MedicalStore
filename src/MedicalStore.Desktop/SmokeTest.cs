using MedicalStore.Core;
using MedicalStore.Data;
using Microsoft.Data.Sqlite;
namespace MedicalStore.Desktop;
internal static class SmokeTest
{
    public static int Run()
    {
        var directory=Path.Combine(Path.GetTempPath(),"medicalstore-ui-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(directory);
        try
        {
            var store=new Store(new StoreOptions{SqlitePath=Path.Combine(directory,"smoke.db")});store.Initialize();
            store.SaveProduct(new(0,"Smoke product",ProductKind.Medicine,"Generic","Company","A1","tablet",1,2,0,2,"Batch",null));
            var product=store.Products().Single();store.Post(new(true,"Opening stock",DateOnly.FromDateTime(DateTime.Today),0,0,0,"",[new(product.Id,5,1)]));
            using var main=new MainForm(store,failFast:true);
            main.Show();Application.DoEvents();
            var tabs=main.Controls.OfType<TabControl>().Single();
            foreach(TabPage page in tabs.TabPages)
            {
                tabs.SelectedTab=page;Application.DoEvents();
                if(page.Controls.OfType<DataGridView>().Single().DataSource==null && page.Text!="Legacy SQL archive")
                    throw new InvalidOperationException("Grid failed to bind: "+page.Text);
            }
            foreach(bool purchase in new[]{true,false})
            {
                using var invoice=new InvoiceForm(store,purchase);invoice.Show(main);Application.DoEvents();invoice.Close();
            }
            using(var edit=new EditDialog("Smoke edit").Field("Name","Test").Field("Rate",1m))
            {edit.Save(()=>{});edit.Show(main);Application.DoEvents();edit.Close();}
            main.Close();return 0;
        }
        finally{SqliteConnection.ClearAllPools();Directory.Delete(directory,true);}
    }
}
