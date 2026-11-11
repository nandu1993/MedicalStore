using MedicalStore.Data;
namespace MedicalStore.Desktop;
internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        try
        {
            if(args.Contains("--smoke-test"))return SmokeTest.Run();
            var store=new Store(StoreOptions.Load(AppContext.BaseDirectory)); store.Initialize();
            Application.Run(new MainForm(store)); return 0;
        }
        catch(Exception ex) { if(args.Contains("--smoke-test")){Console.Error.WriteLine(ex);return 1;} MessageBox.Show(ex.Message,"MedicalStore could not start",MessageBoxButtons.OK,MessageBoxIcon.Error); return 1; }
    }
}
