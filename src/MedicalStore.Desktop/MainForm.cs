using System.Data;
using MedicalStore.Core;
using MedicalStore.Data;
namespace MedicalStore.Desktop;
internal sealed class MainForm : Form
{
    private readonly Store store;
    private readonly bool failFast;
    private readonly TabControl tabs=new(){Dock=DockStyle.Fill};
    private readonly List<Action> refresh=[];
    public static DataGridView Grid()=>new(){Dock=DockStyle.Fill,ReadOnly=true,AllowUserToAddRows=false,AllowUserToDeleteRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells,SelectionMode=DataGridViewSelectionMode.FullRowSelect,MultiSelect=false,BackgroundColor=Color.White,RowHeadersVisible=false};
    private static ComboBox Choice(params string[] values)
    {
        var combo=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Width=120};
        combo.Items.AddRange(values);combo.SelectedIndex=0;return combo;
    }
    private void Run(Action action){try{action();}catch(Exception ex){if(failFast)throw;MessageBox.Show(this,ex.Message,"MedicalStore",MessageBoxButtons.OK,MessageBoxIcon.Error);}}
    private static Button Button(string title,Action action){var b=new Button{Text=title,AutoSize=true};b.Click+=(_,_)=>action();return b;}
    private (DataGridView Grid,FlowLayoutPanel Bar) Page(string title)
    {
        var page=new TabPage(title);var grid=Grid();var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=44,Padding=new Padding(4),AutoScroll=true};
        page.Controls.Add(grid);page.Controls.Add(bar);tabs.TabPages.Add(page);
        bar.Controls.Add(Button("Export CSV",()=>Run(()=>ReportView.Export(grid,this))));
        bar.Controls.Add(Button("Print / PDF",()=>Run(()=>ReportView.Print(grid,title,this))));return(grid,bar);
    }
    public MainForm(Store store,bool failFast=false)
    {
        this.store=store;this.failFast=failFast;Text="MedicalStore — .NET 10 | "+store.Options.Provider;Width=1400;Height=900;StartPosition=FormStartPosition.CenterScreen;
        var menu=new FlowLayoutPanel{Dock=DockStyle.Top,Height=48,Padding=new Padding(5)};
        menu.Controls.AddRange([Button("New purchase / opening stock",()=>Run(()=>Invoice(true))),Button("New sale",()=>Run(()=>Invoice(false))),Button("Refresh",()=>Run(RefreshAll)),Button("Backup SQLite",()=>Run(Backup)),Button("Export app data (JSON)",()=>Run(Export)),Button("Storage location",()=>MessageBox.Show(this,store.Options.IsSqlite?store.Options.DatabasePath:"SQL Server (connection configured in appsettings.local.json)"))]);
        Controls.Add(tabs);Controls.Add(menu);
        Products();Suppliers();Racks();Invoices();SalesReport();Alerts();Legacy(); Run(RefreshAll);
    }
    private void RefreshAll(){foreach(var action in refresh)action();}
    private void Invoice(bool purchase){using var dialog=new InvoiceForm(store,purchase);if(dialog.ShowDialog(this)==DialogResult.OK)RefreshAll();}
    private void Products()
    {
        var(g,b)=Page("Inventory");var search=new TextBox{Width=220,PlaceholderText="Search name / generic / batch"};
        var kind=Choice("All","Medicine","Chemical");
        void Load()=>g.DataSource=store.Products().Where(p=>(kind.SelectedIndex==0||p.Kind.ToString()==kind.Text)&&(p.Name+" "+p.GenericName+" "+p.Batch).Contains(search.Text,StringComparison.OrdinalIgnoreCase)).ToList();
        search.TextChanged+=(_,_)=>Run(Load);kind.SelectedIndexChanged+=(_,_)=>Run(Load);b.Controls.AddRange([search,kind]);refresh.Add(Load);
        b.Controls.Add(Button("Add product",()=>Run(()=>EditProduct(null))));b.Controls.Add(Button("Edit selected",()=>Run(()=>{if(g.CurrentRow?.DataBoundItem is Product p)EditProduct(p);})));
        void EditProduct(Product? p)
        {
            using var d=new EditDialog(p==null?"Add product (stock added through purchase)":"Edit product");
            d.Field("Name",p?.Name).Field("Kind",p?.Kind.ToString(),["Medicine","Chemical"]).Field("Generic name",p?.GenericName).Field("Company",p?.Company).Field("Rack",p?.Rack).Field("Unit",p?.Unit??"item").Field("Purchase rate",p?.PurchaseRate??0m).Field("Sale rate",p?.SaleRate??0m).Field("Reorder level",p?.ReorderLevel??0m).Field("Batch",p?.Batch).Field("Expiry yyyy-MM-dd",p?.Expiry?.ToString("yyyy-MM-dd"));
            d.Save(()=>store.SaveProduct(new(p?.Id??0,d.Value("Name"),Enum.Parse<ProductKind>(d.Value("Kind")),d.Value("Generic name"),d.Value("Company"),d.Value("Rack"),d.Value("Unit"),d.Number("Purchase rate"),d.Number("Sale rate"),p?.Stock??0,d.Number("Reorder level"),d.Value("Batch"),d.Date("Expiry yyyy-MM-dd"))));
            if(d.ShowDialog(this)==DialogResult.OK)RefreshAll();
        }
    }
    private void Suppliers()
    {
        var(g,b)=Page("Suppliers");refresh.Add(()=>g.DataSource=store.Suppliers());
        b.Controls.Add(Button("Add supplier",()=>Run(()=>Edit(null))));b.Controls.Add(Button("Edit selected",()=>Run(()=>{if(g.CurrentRow?.DataBoundItem is Supplier s)Edit(s);})));
        void Edit(Supplier? s)
        {
            using var d=new EditDialog("Supplier");d.Field("Name",s?.Name).Field("Company",s?.Company).Field("Email",s?.Email).Field("Phone",s?.Phone).Field("Address",s?.Address);
            d.Save(()=>store.SaveSupplier(new(s?.Id??0,d.Value("Name"),d.Value("Company"),d.Value("Email"),d.Value("Phone"),d.Value("Address"))));if(d.ShowDialog(this)==DialogResult.OK)RefreshAll();
        }
    }
    private void Racks()
    {
        var(g,b)=Page("Racks");refresh.Add(()=>g.DataSource=store.Racks());
        b.Controls.Add(Button("Add rack",()=>Run(()=>Edit(null))));b.Controls.Add(Button("Edit selected",()=>Run(()=>{if(g.CurrentRow?.DataBoundItem is Rack r)Edit(r);})));
        void Edit(Rack? r)
        {
            using var d=new EditDialog("Rack");d.Field("Name",r?.Name).Field("Description",r?.Description);
            d.Save(()=>store.SaveRack(new(r?.Id??0,d.Value("Name"),d.Value("Description"))));if(d.ShowDialog(this)==DialogResult.OK)RefreshAll();
        }
    }
    private void Invoices()
    {
        var(g,b)=Page("Invoices");var search=new TextBox{Width=220,PlaceholderText="Invoice / customer / supplier"};
        var from=new DateTimePicker{Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false,Width=140};
        var to=new DateTimePicker{Format=DateTimePickerFormat.Short,ShowCheckBox=true,Checked=false,Width=140};
        void Load()
        {
            var table=ReportView.DisplayMoney(store.Invoices());
            foreach(var row in table.Rows.Cast<DataRow>().ToArray())
            {
                var date=DateOnly.Parse((string)row["Date"]);
                if(!(row["Number"]+" "+row["Party"]).Contains(search.Text,StringComparison.OrdinalIgnoreCase)||(from.Checked&&date<DateOnly.FromDateTime(from.Value))||(to.Checked&&date>DateOnly.FromDateTime(to.Value)))table.Rows.Remove(row);
            }
            g.DataSource=table;
        }
        search.TextChanged+=(_,_)=>Run(Load);from.ValueChanged+=(_,_)=>Run(Load);to.ValueChanged+=(_,_)=>Run(Load);refresh.Add(Load);
        b.Controls.AddRange([search,new Label{Text="From",AutoSize=true},from,new Label{Text="To",AutoSize=true},to,Button("View / print invoice",()=>Run(()=>{
            if(g.CurrentRow?.DataBoundItem is not DataRowView row)return;
            long id=Convert.ToInt64(row["Id"]);string title=$"{row["Number"]} | {row["Date"]} | {row["Party"]}\nTotal {row["Total"]} | Discount {row["Discount"]} | Tax {row["Tax"]} | Paid {row["Paid"]}\n{row["Remark"]}";
            using var dialog=new Form{Text="Invoice",Width=1100,Height=700,StartPosition=FormStartPosition.CenterParent};var details=Grid();details.DataSource=ReportView.DisplayMoney(store.Lines(id),true);
            var tools=new FlowLayoutPanel{Dock=DockStyle.Top,Height=110};tools.Controls.Add(new Label{Text=title,AutoSize=true,MaximumSize=new Size(700,0)});tools.Controls.Add(Button("Print / PDF",()=>Run(()=>ReportView.Print(details,title,dialog))));tools.Controls.Add(Button("CSV",()=>Run(()=>ReportView.Export(details,dialog))));dialog.Controls.Add(details);dialog.Controls.Add(tools);dialog.ShowDialog(this);
        }))]);
    }
    private void SalesReport()
    {
        var(g,b)=Page("Sales / gross profit");var period=Choice("Day","Month","Year");
        void Load()=>g.DataSource=store.SalesReport(period.Text);period.SelectedIndexChanged+=(_,_)=>Run(Load);b.Controls.Add(period);refresh.Add(Load);
    }
    private void Alerts()
    {
        var(low,_)=Page("Low stock");refresh.Add(()=>low.DataSource=store.LowStock());
        var(exp,b)=Page("Expiry");var until=new DateTimePicker{Format=DateTimePickerFormat.Short,Value=DateTime.Today.AddMonths(3),Width=140};
        void Load()=>exp.DataSource=store.Expiring(DateOnly.FromDateTime(until.Value));until.ValueChanged+=(_,_)=>Run(Load);b.Controls.Add(new Label{Text="Expires on / before",AutoSize=true});b.Controls.Add(until);refresh.Add(Load);
    }
    private void Legacy()
    {
        if(!store.Options.IsSqlite)return;
        var(g,b)=Page("Legacy SQL archive");var names=new ComboBox{Width=300,DropDownStyle=ComboBoxStyle.DropDownList};
        names.SelectedIndexChanged+=(_,_)=>Run(()=>{if(names.SelectedItem is string name)g.DataSource=LegacyImport.ReadArchive(store.Options.DatabasePath,name);});
        b.Controls.Add(names);refresh.Add(()=>{var selected=names.Text;names.DataSource=LegacyImport.ArchiveTables(store.Options.DatabasePath);if(names.Items.Contains(selected))names.SelectedItem=selected;});
    }
    private void Backup()
    {
        using var d=new SaveFileDialog{Filter="SQLite database (*.db)|*.db",FileName=$"medicalstore-backup-{DateTime.Now:yyyyMMdd-HHmmss}.db"};
        if(d.ShowDialog(this)!=DialogResult.OK)return;store.Backup(d.FileName);MessageBox.Show(this,"Backup saved. To restore, close MedicalStore and point SqlitePath at this file.");
    }
    private void Export()
    {
        using var d=new SaveFileDialog{Filter="JSON (*.json)|*.json",FileName=$"medicalstore-export-{DateTime.Now:yyyyMMdd-HHmmss}.json"};
        if(d.ShowDialog(this)==DialogResult.OK){store.Export(d.FileName);MessageBox.Show(this,"JSON snapshot saved. Use SQLite backup for a directly restorable database.");}
    }
}
