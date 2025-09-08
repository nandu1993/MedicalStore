using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace MedicalStore.Report_Form
{
    public partial class SalesReport : MetroFramework.Forms.MetroForm
    {
        ReportDocument rs = new ReportDocument();
        public SalesReport(string invoice)
        {
            InitializeComponent();
            Txtinvoice.Text = invoice;
        }

        private void SalesReport_Load(object sender, EventArgs e)
        {
            try
            {
                //rs.Load(@"E:\Medical Store\MedicalStore\MedicalStore\MedicalStore\Reports\CrystalSales.rpt");
                DirectoryInfo di = new DirectoryInfo("../../");
                string reportPath = di.FullName + @"Reports\CrystalSales.rpt";
                rs.Load(reportPath);
                SqlConnection con = new SqlConnection
                {
                    ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MedicalStore;Integrated Security=True"
                };
                con.Open();
                SqlDataAdapter ad = new SqlDataAdapter("select * from Saleinfor where InvoiceNo='"+ Txtinvoice.Text+"'",con);
                //ad.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataSet dt = new DataSet();
                ad.Fill(dt, "Saleinfor");
                rs.SetDataSource(dt);
                crystalReportViewer1.ReportSource = rs;
                crystalReportViewer1.Refresh();
                con.Close();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
            
        }
    }
}
