using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using System.Text;
namespace MedicalStore.Desktop;
internal static class ReportView
{
    public static DataTable DisplayMoney(DataTable source,bool lines=false)
    {
        var table=new DataTable();
        var money=new HashSet<string>{"Discount","Tax","Paid","Total","Rate","Cost","Amount"};
        foreach(DataColumn col in source.Columns)table.Columns.Add(col.ColumnName,typeof(string));
        foreach(DataRow row in source.Rows)
        {
            var result=table.NewRow();
            foreach(DataColumn col in source.Columns)
                result[col.ColumnName]=money.Contains(col.ColumnName)?(Convert.ToInt64(row[col])/100m).ToString("0.00"):lines&&col.ColumnName=="Quantity"?(Convert.ToInt64(row[col])/1000m).ToString("0.###"):Convert.ToString(row[col],CultureInfo.CurrentCulture)??"";
            table.Rows.Add(result);
        }
        return table;
    }
    public static void Export(DataGridView grid,IWin32Window owner)
    {
        using var dialog=new SaveFileDialog{Filter="CSV (*.csv)|*.csv",FileName="report.csv"}; if(dialog.ShowDialog(owner)!=DialogResult.OK)return;
        static string Quote(string text)=>"\""+text.Replace("\"","\"\"")+"\"";
        using var file=new StreamWriter(dialog.FileName,false,new UTF8Encoding(true));
        var columns=grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).OrderBy(c=>c.DisplayIndex).ToArray();
        file.WriteLine(string.Join(",",columns.Select(c=>Quote(c.HeaderText))));
        foreach(DataGridViewRow row in grid.Rows)
            if(!row.IsNewRow)file.WriteLine(string.Join(",",columns.Select(c=>Quote(Convert.ToString(row.Cells[c.Index].Value)??""))));
    }
    public static void Print(DataGridView grid,string title,IWin32Window owner)
    {
        // Print a readable list of all fields, wrapping text and continuing across pages.
        var lines=new List<string>{title,DateTime.Now.ToString("g"),""};
        foreach(DataGridViewRow row in grid.Rows)
        {
            if(row.IsNewRow)continue;
            foreach(DataGridViewColumn column in grid.Columns)
                if(column.Visible)lines.Add(column.HeaderText+": "+Convert.ToString(row.Cells[column.Index].Value));
            lines.Add(new string('-',45));
        }
        using var document=new PrintDocument{DocumentName=title}; int index=0,offset=0;
        document.BeginPrint+=(_,_)=>{index=0;offset=0;};
        document.PrintPage+=(_,e)=>
        {
            using var font=new Font("Segoe UI",10); float y=e.MarginBounds.Top;
            while(index<lines.Count)
            {
                string text=lines[index][offset..];
                var area=new SizeF(e.MarginBounds.Width,font.GetHeight(e.Graphics!)*1.5f);
                e.Graphics!.MeasureString(text.Length==0?" ":text,font,area,new StringFormat(),out int chars,out int linesFilled);
                chars=Math.Min(text.Length,Math.Max(1,chars));
                e.Graphics.DrawString(text[..chars],font,Brushes.Black,new RectangleF(e.MarginBounds.Left,y,area.Width,area.Height));
                y+=area.Height; offset+=chars;
                if(offset>=lines[index].Length){index++;offset=0;}
                if(y+area.Height>e.MarginBounds.Bottom)break;
            }
            e.HasMorePages=index<lines.Count;
        };
        using var preview=new PrintPreviewDialog{Document=document,Width=1000,Height=800}; preview.ShowDialog(owner);
    }
}
