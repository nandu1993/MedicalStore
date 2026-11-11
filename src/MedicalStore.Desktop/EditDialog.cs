using System.Globalization;
namespace MedicalStore.Desktop;
internal sealed class EditDialog : Form
{
    private readonly Dictionary<string,Control> fields=[];
    private readonly TableLayoutPanel layout=new(){Dock=DockStyle.Fill,ColumnCount=2,AutoScroll=true,Padding=new Padding(16)};
    public EditDialog(string title)
    {
        Text=title; Width=560; Height=700; StartPosition=FormStartPosition.CenterParent; MinimizeBox=false; MaximizeBox=false;
        layout.ColumnStyles.Add(new(SizeType.Percent,35)); layout.ColumnStyles.Add(new(SizeType.Percent,65)); Controls.Add(layout);
    }
    public EditDialog Field(string name,object? value=null,string[]? choices=null)
    {
        Control control;
        if(choices!=null)
        {
            var combo=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList}; combo.Items.AddRange(choices); combo.SelectedItem=value?.ToString()??choices[0]; control=combo;
        }
        else if(value is decimal number)
            control=new NumericUpDown{DecimalPlaces=3,Maximum=1_000_000_000,Minimum=0,Value=number,ThousandsSeparator=true};
        else control=new TextBox{Text=Convert.ToString(value,CultureInfo.CurrentCulture)??"",MaxLength=name is "Address" or "Description"?1000:200};
        control.Dock=DockStyle.Top; fields[name]=control;
        int row=layout.RowCount++; layout.RowStyles.Add(new(SizeType.Absolute,40));
        layout.Controls.Add(new Label{Text=name,AutoSize=true,Padding=new Padding(0,5,0,0)},0,row); layout.Controls.Add(control,1,row); return this;
    }
    public string Value(string name)=>fields[name].Text.Trim();
    public decimal Number(string name)=>((NumericUpDown)fields[name]).Value;
    public DateOnly? Date(string name)
    {
        var text=Value(name); if(text.Length==0)return null;
        if(DateOnly.TryParseExact(text,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var date))return date;
        throw new ArgumentException("Expiry must be yyyy-MM-dd, or blank.");
    }
    public void Save(Action action)
    {
        var button=new Button{Text="Save",AutoSize=true,Dock=DockStyle.Top};
        button.Click+=(_,_)=>{try{action();DialogResult=DialogResult.OK;Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Cannot save",MessageBoxButtons.OK,MessageBoxIcon.Error);}};
        int row=layout.RowCount++; layout.RowStyles.Add(new(SizeType.Absolute,44)); layout.Controls.Add(button,1,row); AcceptButton=button;
    }
}
