using System.Data;
using System.Data.Common;
using System.Globalization;
using System.Text.Json;
using MedicalStore.Core;
using Microsoft.Data.Sqlite;
using Microsoft.Data.SqlClient;

namespace MedicalStore.Data;

public sealed class Store(StoreOptions options)
{
    public StoreOptions Options => options;
    private DbConnection Open()
    {
        DbConnection connection = options.IsSqlite
            ? new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = options.DatabasePath, ForeignKeys = true, DefaultTimeout = 30 }.ToString())
            : new SqlConnection(options.SqlServerConnectionString);
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }
    public void Initialize()
    {
        if (options.IsSqlite) Directory.CreateDirectory(Path.GetDirectoryName(options.DatabasePath)!);
        using var connection = Open();
        using var command = connection.CreateCommand();
        if (options.IsSqlite) { command.CommandText = Queries.Schema; command.ExecuteNonQuery(); }
        else
        {
            command.CommandText = "SELECT OBJECT_ID(N'dbo.MS_Product',N'U')";
            if (command.ExecuteScalar() is DBNull) throw new InvalidOperationException("Run database/sqlserver.sql in SSMS before selecting SqlServer.");
        }
    }
    private DbCommand Command(DbConnection connection, string operation, DbTransaction? transaction = null, params (string, object?)[] parameters)
    {
        if (!Queries.Sql.ContainsKey(operation)) throw new ArgumentException("Unknown database operation.");
        var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = options.IsSqlite ? Queries.Sql[operation] : "dbo.MS_" + operation;
        command.CommandType = options.IsSqlite ? CommandType.Text : CommandType.StoredProcedure;
        foreach (var (name, value) in parameters)
        {
            var parameter = command.CreateParameter(); parameter.ParameterName = "@" + name; parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
        return command;
    }
    private DataTable Read(DbConnection connection, string operation, DbTransaction? transaction = null, params (string, object?)[] parameters)
    {
        using var command = Command(connection, operation, transaction, parameters);
        using var reader = command.ExecuteReader(); var table = new DataTable(); table.Load(reader); return table;
    }
    private int Execute(DbConnection connection, string operation, DbTransaction? transaction = null, params (string, object?)[] parameters)
    { using var command = Command(connection, operation, transaction, parameters); return command.ExecuteNonQuery(); }
    private static long Int(DataRow r, string name) => Convert.ToInt64(r[name], CultureInfo.InvariantCulture);
    private static string Text(DataRow r, string name) => Convert.ToString(r[name], CultureInfo.InvariantCulture) ?? "";
    private static Product MapProduct(DataRow r) => new(Int(r,"Id"), Text(r,"Name"), (ProductKind)Int(r,"Kind"), Text(r,"GenericName"), Text(r,"Company"), Text(r,"Rack"), Text(r,"Unit"), Money.FromMinor(Int(r,"PurchaseRate")), Money.FromMinor(Int(r,"SaleRate")), Int(r,"Stock")/1000m, Int(r,"ReorderLevel")/1000m, Text(r,"Batch"), r["Expiry"] is DBNull ? null : DateOnly.ParseExact(Text(r,"Expiry"), "yyyy-MM-dd", CultureInfo.InvariantCulture));
    public List<Product> Products() { using var c = Open(); return Read(c,"Products").Rows.Cast<DataRow>().Select(MapProduct).ToList(); }
    public List<Supplier> Suppliers()
    {
        using var c = Open(); return Read(c,"Suppliers").Rows.Cast<DataRow>().Select(r => new Supplier(Int(r,"Id"),Text(r,"Name"),Text(r,"Company"),Text(r,"Email"),Text(r,"Phone"),Text(r,"Address"))).ToList();
    }
    public List<Rack> Racks()
    {
        using var c = Open(); return Read(c,"Racks").Rows.Cast<DataRow>().Select(r => new Rack(Int(r,"Id"),Text(r,"Name"),Text(r,"Description"))).ToList();
    }
    private static void Required(string name, string value, int max)
    { if (string.IsNullOrWhiteSpace(value) || value.Length > max) throw new ArgumentException($"{name} is required (maximum {max} characters)."); }
    public void SaveProduct(Product p)
    {
        Required("Name",p.Name,200); Required("Unit",p.Unit,50);
        if (!Enum.IsDefined(p.Kind) || p.PurchaseRate < 0 || p.SaleRate < 0) throw new ArgumentException("Invalid product type or rate.");
        using var c = Open();
        using var tx = options.IsSqlite ? ((SqliteConnection)c).BeginTransaction(deferred:false) : c.BeginTransaction(IsolationLevel.Serializable);
        if(p.Id != 0)
        {
            var existing = Read(c,"ProductGet",tx,("Id",p.Id));
            if(existing.Rows.Count != 1) throw new InvalidOperationException("Product no longer exists.");
            var previous = MapProduct(existing.Rows[0]);
            if(previous.Stock != 0 && (previous.Unit != p.Unit || previous.Kind != p.Kind)) throw new ArgumentException("Unit and product kind cannot change while stock exists. Create a separate product for a different unit.");
        }
        var values = new List<(string,object?)> { ("Name",p.Name.Trim()),("Kind",(int)p.Kind),("GenericName",p.GenericName),("Company",p.Company),("Rack",p.Rack),("Unit",p.Unit),("PurchaseRate",Money.ToMinor(p.PurchaseRate)),("SaleRate",Money.ToMinor(p.SaleRate)),("ReorderLevel",Money.ToUnits(p.ReorderLevel)),("Batch",p.Batch),("Expiry",p.Expiry?.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)) };
        if(p.Id != 0) values.Add(("Id",p.Id));
        if (Execute(c,p.Id==0?"ProductInsert":"ProductUpdate",tx,values.ToArray()) != 1) throw new InvalidOperationException("Product no longer exists.");
        tx.Commit();
    }
    public void SaveSupplier(Supplier s)
    {
        Required("Name",s.Name,200); using var c = Open();
        var values = new List<(string,object?)> { ("Name",s.Name.Trim()),("Company",s.Company),("Email",s.Email),("Phone",s.Phone),("Address",s.Address) };
        if(s.Id!=0) values.Add(("Id",s.Id));
        if(Execute(c,s.Id==0?"SupplierInsert":"SupplierUpdate",null,values.ToArray())!=1) throw new InvalidOperationException("Supplier no longer exists.");
    }
    public void SaveRack(Rack r)
    {
        Required("Name",r.Name,200); using var c = Open();
        var values = new List<(string,object?)> { ("Name",r.Name.Trim()),("Description",r.Description) }; if(r.Id!=0) values.Add(("Id",r.Id));
        if(Execute(c,r.Id==0?"RackInsert":"RackUpdate",null,values.ToArray())!=1) throw new InvalidOperationException("Rack no longer exists.");
    }
    public InvoiceResult Post(InvoiceRequest request)
    {
        Required("Party",request.Party,200);
        if(request.Lines.Count==0 || request.Lines.Count>1000) throw new ArgumentException("Add between 1 and 1000 invoice lines.");
        if(request.Discount<0 || request.Tax<0 || request.Paid<0) throw new ArgumentException("Discount, tax and payment cannot be negative.");
        using var c = Open();
        // SQLite BEGIN IMMEDIATE serializes writers; SQL Server serializable guards stock reads and writes.
        using var tx = options.IsSqlite ? ((SqliteConnection)c).BeginTransaction(deferred:false) : c.BeginTransaction(IsolationLevel.Serializable);
        var lines = new List<(Product Product,long Quantity,long Rate,long Amount)>(); long subtotal=0;
        foreach(var line in request.Lines)
        {
            var quantity=Money.ToUnits(line.Quantity);
            if(quantity<=0 || line.Rate<0) throw new ArgumentException("Quantity must be positive and rate nonnegative.");
            var table=Read(c,"ProductGet",tx,("Id",line.ProductId));
            if(table.Rows.Count!=1) throw new ArgumentException("Product no longer exists.");
            var p=MapProduct(table.Rows[0]);
            if(!request.IsPurchase && p.Expiry is not null && p.Expiry < request.Date) throw new InvalidOperationException($"{p.Name} has expired.");
            if(Execute(c,request.IsPurchase?"StockPurchase":"StockSale",tx,("Id",p.Id),("Quantity",quantity))!=1) throw new InvalidOperationException($"Insufficient stock: {p.Name}.");
            var rate=Money.ToMinor(line.Rate); var amount=checked((long)decimal.Round(quantity* (decimal)rate/1000m,0,MidpointRounding.AwayFromZero));
            subtotal=checked(subtotal+amount); lines.Add((p,quantity,rate,amount));
        }
        var discount=Money.ToMinor(request.Discount); var tax=Money.ToMinor(request.Tax); var paid=Money.ToMinor(request.Paid);
        if(discount>subtotal) throw new ArgumentException("Discount cannot exceed subtotal.");
        var total=checked(subtotal-discount+tax);
        var number=(request.IsPurchase?"P-":"S-")+Guid.NewGuid().ToString("N");
        Execute(c,"InvoiceInsert",tx,("Number",number),("IsPurchase",request.IsPurchase?1:0),("Party",request.Party),("Date",request.Date.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture)),("Discount",discount),("Tax",tax),("Paid",paid),("Remark",request.Remark),("Total",total));
        using var idCommand=Command(c,"InvoiceId",tx,("Number",number)); var id=Convert.ToInt64(idCommand.ExecuteScalar());
        foreach(var line in lines) Execute(c,"LineInsert",tx,("InvoiceId",id),("ProductId",line.Product.Id),("Name",line.Product.Name),("Unit",line.Product.Unit),("Quantity",line.Quantity),("Rate",line.Rate),("Cost",Money.ToMinor(line.Product.PurchaseRate)),("Amount",line.Amount));
        tx.Commit(); return new(id,number,Money.FromMinor(total));
    }
    public DataTable Invoices() { using var c=Open(); return Read(c,"Invoices"); }
    public DataTable Lines(long id) { using var c=Open(); return Read(c,"Lines",null,("InvoiceId",id)); }
    public List<Product> LowStock() { using var c=Open(); return Read(c,"LowStock").Rows.Cast<DataRow>().Select(MapProduct).ToList(); }
    public List<Product> Expiring(DateOnly until) { using var c=Open(); return Read(c,"Expiry",null,("Until",until.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture))).Rows.Cast<DataRow>().Select(MapProduct).ToList(); }
    public List<SalesSummary> SalesReport(string period)
    {
        if(period is not ("Day" or "Month" or "Year")) throw new ArgumentException("Period must be Day, Month or Year.");
        using var c=Open(); using var tx=c.BeginTransaction(IsolationLevel.Serializable);
        var invoices=Read(c,"Invoices",tx); var lines=Read(c,"AllLines",tx); tx.Commit();
        var costByInvoice=lines.Rows.Cast<DataRow>().GroupBy(r=>Int(r,"InvoiceId")).ToDictionary(g=>g.Key,g=>g.Sum(r=>checked((long)decimal.Round(Int(r,"Quantity")*(decimal)Int(r,"Cost")/1000m,0,MidpointRounding.AwayFromZero))));
        int length=period=="Year"?4:period=="Month"?7:10;
        return invoices.Rows.Cast<DataRow>().Where(r=>Int(r,"IsPurchase")==0).GroupBy(r=>Text(r,"Date")[..length]).OrderByDescending(g=>g.Key).Select(g=>
        {
            long revenue=g.Sum(r=>Int(r,"Total")-Int(r,"Tax"));long tax=g.Sum(r=>Int(r,"Tax"));long cost=g.Sum(r=>costByInvoice.GetValueOrDefault(Int(r,"Id")));long paid=g.Sum(r=>Int(r,"Paid"));
            return new SalesSummary(g.Key,g.Count(),Money.FromMinor(revenue),Money.FromMinor(tax),Money.FromMinor(cost),Money.FromMinor(revenue-cost),Money.FromMinor(paid));
        }).ToList();
    }
    public void Backup(string destination)
    {
        if(!options.IsSqlite) throw new InvalidOperationException("Use SSMS database backup for SQL Server; portable JSON export is also available.");
        if(Path.GetFullPath(destination)==options.DatabasePath) throw new ArgumentException("Choose a different backup path.");
        if(File.Exists(destination)) throw new IOException("Choose a new backup filename.");
        using var source=(SqliteConnection)Open();
        using var target=new SqliteConnection(new SqliteConnectionStringBuilder { DataSource=destination }.ToString()); target.Open(); source.BackupDatabase(target);
    }
    public void Export(string destination)
    {
        using var c=Open(); using var tx=c.BeginTransaction(IsolationLevel.Serializable);
        var snapshot=new Dictionary<string,object> { ["FormatVersion"]=1, ["ExportedUtc"]=DateTimeOffset.UtcNow };
        foreach(var operation in new[]{"Products","Suppliers","Racks","Invoices","AllLines"})
            snapshot[operation]=Read(c,operation,tx).Rows.Cast<DataRow>().Select(r=>r.Table.Columns.Cast<DataColumn>().ToDictionary(col=>col.ColumnName,col=>r[col] is DBNull?null:r[col])).ToList();
        tx.Commit();
        using var file=new FileStream(destination,FileMode.CreateNew); JsonSerializer.Serialize(file,snapshot,new JsonSerializerOptions{WriteIndented=true});
    }
}
