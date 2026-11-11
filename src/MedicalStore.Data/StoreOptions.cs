using System.Text.Json;
namespace MedicalStore.Data;
public sealed record StoreOptions
{
    public string Provider { get; init; } = "Sqlite";
    public string SqlitePath { get; init; } = "%LOCALAPPDATA%/MedicalStore/medicalstore.db";
    public string SqlServerConnectionString { get; init; } = "";
    public bool IsSqlite => Provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase);
    public string DatabasePath => Path.GetFullPath(Environment.ExpandEnvironmentVariables(SqlitePath));
    public static StoreOptions Load(string directory)
    {
        var local = Path.Combine(directory, "appsettings.local.json");
        var path = File.Exists(local) ? local : Path.Combine(directory, "appsettings.json");
        var result = JsonSerializer.Deserialize<StoreOptions>(File.ReadAllText(path)) ?? throw new InvalidOperationException("Invalid settings.");
        if (!result.IsSqlite && !result.Provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Provider must be Sqlite or SqlServer.");
        if (!result.IsSqlite && string.IsNullOrWhiteSpace(result.SqlServerConnectionString)) throw new InvalidOperationException("SQL Server connection string is required.");
        return result;
    }
}
