using System.ComponentModel;
using MedicalStore.Core;
using MedicalStore.Data;
namespace MedicalStore.Desktop;
internal sealed class InvoiceForm : Form
{
    private sealed record CartItem(long ProductId,string Name,string Unit,decimal Quantity,decimal Rate,decimal Amount);
    public InvoiceForm(Store store,bool purchase)
    {
        Text=purchase?"New purchase / opening stock":"New sale"; Width=1100; Height=720; StartPosition=FormStartPosition.CenterParent;
        var products=store.Products(); var cart=new BindingList<CartItem>();
        var root=new TableLayoutPanel{Dock=DockStyle.Fill,RowCount=4,ColumnCount=1,Padding=new Padding(12)};
        root.RowStyles.Add(new(SizeType.Absolute,80));root.RowStyles.Add(new(SizeType.Absolute,70));root.RowStyles.Add(new(SizeType.Percent,100));root.RowStyles.Add(new(SizeType.Absolute,100)); Controls.Add(root);
        var header=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true};
        var party=new ComboBox{Width=240,DropDownStyle=ComboBoxStyle.DropDown}; if(purchase)party.Items.AddRange(store.Suppliers().Select(s=>s.Name).Cast<object>().ToArray());
        var date=new DateTimePicker{Format=DateTimePickerFormat.Short,Width=140}; var remark=new TextBox{Width=250,MaxLength=1000};
        header.Controls.AddRange([new Label{Text=purchase?"Supplier":"Customer / phone",AutoSize=true},party,new Label{Text="Date",AutoSize=true},date,new Label{Text="Remark",AutoSize=true},remark]); root.Controls.Add(header);
        var entry=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true};
        var product=new ComboBox{Width=360,DropDownStyle=ComboBoxStyle.DropDownList,DataSource=products,DisplayMember="Name"};
        var quantity=new NumericUpDown{DecimalPlaces=3,Minimum=.001m,Maximum=1_000_000,Value=1,Width=110};
        var rate=new NumericUpDown{DecimalPlaces=2,Maximum=1_000_000_000,Width=120};
        void SelectRate(){if(product.SelectedItem is Product p)rate.Value=purchase?p.PurchaseRate:p.SaleRate;}
        product.SelectedIndexChanged+=(_,_)=>SelectRate(); SelectRate();
        var add=new Button{Text="Add line",AutoSize=true}; add.Click+=(_,_)=>{
            if(product.SelectedItem is not Product p)return;
            cart.Add(new(p.Id,p.Name,p.Unit,quantity.Value,rate.Value,Money.FromMinor(Money.ToMinor(quantity.Value*rate.Value))));
        };
        entry.Controls.AddRange([product,new Label{Text="Quantity",AutoSize=true},quantity,new Label{Text="Rate",AutoSize=true},rate,add]);root.Controls.Add(entry);
        var grid=MainForm.Grid();grid.DataSource=cart;grid.DataBindingComplete+=(_,_)=>{if(grid.Columns["ProductId"] is {} column)column.Visible=false;};root.Controls.Add(grid);
        var footer=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoScroll=true};
        NumericUpDown Amount()=>new(){DecimalPlaces=2,Maximum=1_000_000_000,Width=100};
        var discount=Amount();var tax=Amount();var paid=Amount();var total=new Label{AutoSize=true,Padding=new Padding(8)};
        void Totals()=>total.Text=$"Total: {cart.Sum(l=>l.Amount)-discount.Value+tax.Value:0.00}";
        cart.ListChanged+=(_,_)=>Totals();discount.ValueChanged+=(_,_)=>Totals();tax.ValueChanged+=(_,_)=>Totals();Totals();
        var remove=new Button{Text="Remove selected",AutoSize=true};remove.Click+=(_,_)=>{if(grid.CurrentRow?.DataBoundItem is CartItem item)cart.Remove(item);};
        var save=new Button{Text="Save invoice",AutoSize=true};save.Click+=(_,_)=>{
            try{
                save.Enabled=false;
                var result=store.Post(new(purchase,party.Text.Trim(),DateOnly.FromDateTime(date.Value),discount.Value,tax.Value,paid.Value,remark.Text,cart.Select(l=>new InvoiceLine(l.ProductId,l.Quantity,l.Rate)).ToList()));
                MessageBox.Show(this,$"Saved {result.Number}\nTotal: {result.Total:0.00}","Invoice saved");DialogResult=DialogResult.OK;Close();
            }catch(Exception ex){MessageBox.Show(this,ex.Message,"Cannot save",MessageBoxButtons.OK,MessageBoxIcon.Error);save.Enabled=true;}
        };
        footer.Controls.AddRange([remove,new Label{Text="Discount",AutoSize=true},discount,new Label{Text="Tax amount",AutoSize=true},tax,new Label{Text="Paid",AutoSize=true},paid,total,save]);root.Controls.Add(footer);
    }
}
