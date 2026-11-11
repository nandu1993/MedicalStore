using System.Text.Json;
using MedicalStore.Data;
if(args.Length!=2)
{
    Console.Error.WriteLine("Usage: MedicalStore.Migrate <settings.json> <new-destination.db>\nSettings must contain SqlServerConnectionString. The source is read-only; close the old app during import.");return 2;
}
try
{
    var options=JsonSerializer.Deserialize<StoreOptions>(File.ReadAllText(args[0]))??throw new ArgumentException("Invalid settings JSON.");
    if(string.IsNullOrWhiteSpace(options.SqlServerConnectionString))throw new ArgumentException("SqlServerConnectionString is required.");
    foreach(var message in LegacyImport.Import(options.SqlServerConnectionString,args[1]))Console.WriteLine(message);
    return 0;
}
catch(Exception ex){Console.Error.WriteLine("Import failed: "+ex.Message);return 1;}
