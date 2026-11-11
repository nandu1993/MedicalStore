using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;
using MedicalStore.Core;
namespace MedicalStore.Data;

public static class LegacyImport
{
    private static string Quote(string name)=>"\""+name.Replace("\"","\"\"")+"\"";
    public static List<string> ArchiveTables(string path)
    {
        using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly}.ToString());c.Open();
        using var cmd=c.CreateCommand();cmd.CommandText="SELECT name FROM sqlite_master WHERE type='table' AND name LIKE 'Legacy_%' ORDER BY name";
        using var reader=cmd.ExecuteReader();var result=new List<string>();while(reader.Read())result.Add(reader.GetString(0));return result;
    }
    public static DataTable ReadArchive(string path,string table)
    {
        if(!ArchiveTables(path).Contains(table,StringComparer.Ordinal))throw new ArgumentException("Unknown legacy archive table.");
        using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly}.ToString());c.Open();
        using var cmd=c.CreateCommand();cmd.CommandText="SELECT * FROM "+Quote(table);using var reader=cmd.ExecuteReader();var result=new DataTable();result.Load(reader);return result;
    }
    public static IReadOnlyList<string> Import(string sqlServerConnectionString,string destination)
    {
        destination=Path.GetFullPath(destination);
        if(File.Exists(destination))throw new IOException("Import requires a new destination database. Existing data will not be overwritten.");
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        string temporary=destination+".import-"+Guid.NewGuid().ToString("N");
        var messages=new List<string>();
        try
        {
            var store=new Store(new StoreOptions{SqlitePath=temporary});store.Initialize();
            using(var source=new SqlConnection(sqlServerConnectionString))
            using(var target=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=temporary}.ToString()))
            {
                source.Open();target.Open();
                using var sourceTx=source.BeginTransaction(IsolationLevel.Serializable);
                using var targetTx=target.BeginTransaction();
                var names=new List<string>();using(var list=source.CreateCommand())
                {
                    list.Transaction=sourceTx;list.CommandText="SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA='dbo' AND TABLE_TYPE='BASE TABLE' AND TABLE_NAME NOT LIKE 'MS[_]%' ORDER BY TABLE_NAME";
                    using var reader=list.ExecuteReader();while(reader.Read())names.Add(reader.GetString(0));
                }
                foreach(var name in names)
                {
                    using var read=source.CreateCommand();read.Transaction=sourceTx;read.CommandText="SELECT * FROM dbo.["+name.Replace("]","]]")+"]";read.CommandTimeout=120;
                    using var reader=read.ExecuteReader();
                    var columns=Enumerable.Range(0,reader.FieldCount).Select(reader.GetName).ToArray();
                    using var create=target.CreateCommand();create.Transaction=targetTx;
                    // No SQLite affinity: preserve each value's native type rather than coercing string identifiers or decimal text.
                    create.CommandText="CREATE TABLE "+Quote("Legacy_"+name)+"("+string.Join(",",columns.Select(Quote))+")";create.ExecuteNonQuery();
                    using var insert=target.CreateCommand();insert.Transaction=targetTx;insert.CommandText="INSERT INTO "+Quote("Legacy_"+name)+" VALUES("+string.Join(",",columns.Select((_,i)=>"@p"+i))+")";
                    for(int i=0;i<columns.Length;i++)insert.Parameters.Add(new SqliteParameter("@p"+i,DBNull.Value));
                    int count=0;while(reader.Read())
                    {
                        for(int i=0;i<columns.Length;i++)
                        {
                            object value=reader.GetValue(i);
                            insert.Parameters[i].Value=value switch { decimal d=>d.ToString(CultureInfo.InvariantCulture),DateTime d=>d.ToString("O",CultureInfo.InvariantCulture),DateTimeOffset d=>d.ToString("O",CultureInfo.InvariantCulture),Guid g=>g.ToString(),_=>value };
                        }
                        insert.ExecuteNonQuery();count++;
                    }
                    messages.Add($"Archived {name}: {count} rows");
                }
                targetTx.Commit();sourceTx.Commit();
            }
            // Map masters only. Historic pack/loose-unit stock is kept verbatim in the archive for explicit reconciliation.
            foreach(var table in ArchiveTables(temporary))
            {
                var data=ReadArchive(temporary,table);
                string Value(DataRow row,params string[] names)
                {foreach(var n in names)if(data.Columns.Contains(n))return Convert.ToString(row[n],CultureInfo.InvariantCulture)??"";return "";}
                decimal Number(DataRow row,params string[] names)
                {var v=Value(row,names);if(v.Length==0)return 0;if(decimal.TryParse(v,NumberStyles.Number,CultureInfo.InvariantCulture,out var number)&&number>=0)return number;throw new InvalidDataException($"Invalid numeric value in {table}: {string.Join('/',names)}. Source is unchanged.");}
                foreach(DataRow row in data.Rows)
                {
                    if(table.Equals("Legacy_Product_Master",StringComparison.OrdinalIgnoreCase)||table.Equals("Legacy_CProductMaster",StringComparison.OrdinalIgnoreCase))
                    {
                        bool chemical=table.Equals("Legacy_CProductMaster",StringComparison.OrdinalIgnoreCase);
                        var dateText=Value(row,"ExpiredDate");DateOnly? expiry=null;
                        if(dateText.Length>0)
                        {
                            if(DateTime.TryParse(dateText,CultureInfo.InvariantCulture,DateTimeStyles.None,out var date))expiry=DateOnly.FromDateTime(date);
                            else throw new InvalidDataException("Unrecognized legacy expiry date. Correct the source value or import archive only.");
                        }
                        var unit=Value(row,"PackName","TUnitName");if(unit.Length==0)unit="pack";
                        store.SaveProduct(new(0,Value(row,"ProductName","ProName"),chemical?ProductKind.Chemical:ProductKind.Medicine,Value(row,"GenericName"),Value(row,"CompanyName","ComName"),Value(row,"RackNo","Rack"),unit,Number(row,"PurchageRate","Purchase"),Number(row,"SaleRate","SRate"),0,Number(row,"ReorderPoint","OrderPoint"),Value(row,"Batch"),expiry));
                    }
                    else if(table.Equals("Legacy_Supplier_Master",StringComparison.OrdinalIgnoreCase)||table.Equals("Legacy_CSupplier_Master",StringComparison.OrdinalIgnoreCase))
                        store.SaveSupplier(new(0,Value(row,"Supplier_Name","sname"),Value(row,"Supplier_Company","scompany"),Value(row,"Supplier_Email","semail"),Value(row,"Supplier_Mobile","smobile"),Value(row,"Supplier_Address","saddress")));
                    else if(table.Equals("Legacy_Rack",StringComparison.OrdinalIgnoreCase))store.SaveRack(new(0,Value(row,"RackName"),Value(row,"Description","RackInfo")));
                }
            }
            SqliteConnection.ClearAllPools();File.Move(temporary,destination);
            messages.Add("Masters imported with ZERO opening stock. Verify pack/loose units and rates against Legacy SQL archive, then post an opening-stock purchase. Historic invoices remain available in Legacy SQL archive; they are not reposted.");
            return messages;
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            foreach(var suffix in new[]{"","-wal","-shm"})if(File.Exists(temporary+suffix))File.Delete(temporary+suffix);
        }
    }
}
