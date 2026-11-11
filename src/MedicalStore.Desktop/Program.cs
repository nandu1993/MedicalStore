using MedicalStore.Data;
namespace MedicalStore.Desktop;
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            var store=new Store(StoreOptions.Load(AppContext.BaseDirectory)); store.Initialize();
            Application.Run(new MainForm(store));
        }
        catch(Exception ex) { MessageBox.Show(ex.Message,"MedicalStore could not start",MessageBoxButtons.OK,MessageBoxIcon.Error); }
    }
}
