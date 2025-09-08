using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace MedicalStore.Report_Form
{
    public partial class SupplierReports : MetroFramework.Forms.MetroForm
    {
        ReportDocument cp = new ReportDocument();
        public SupplierReports(MedicalStore.AdminForm p)
        {
            InitializeComponent();
            this.MdiParent = p;
        }

        private void SupplierReports_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection
                {
                    ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MedicalStore;Integrated Security=True"
                };
                SqlDataAdapter ad = new SqlDataAdapter("GetSupplier", con);
                ad.SelectCommand.CommandType = CommandType.StoredProcedure;
                DataSet ds = new DataSet();
                ad.Fill(ds, "Supplier_Master");
                con.Close();


                //cp.Load(@"E:\Medical Store\MedicalStore\MedicalStore\MedicalStore\Reports\CrystalSupplierReport.rpt");
                DirectoryInfo di = new DirectoryInfo("../../");
                string reportPath = di.FullName + @"Reports\CrystalSupplierReport.rpt";
                cp.Load(reportPath);
                cp.SetDataSource(ds);
                crystalReportViewer1.ReportSource = cp;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
