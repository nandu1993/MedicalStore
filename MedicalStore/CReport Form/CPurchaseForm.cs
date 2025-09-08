using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace MedicalStore.CReport_Form
{
    public partial class CPurchaseForm : MetroFramework.Forms.MetroForm
    {
        ReportDocument cp = new ReportDocument();
        public CPurchaseForm(MedicalStore.AdminForm ca)
        {
            InitializeComponent();
            this.MdiParent = ca;
        }

        private void CPurchaseForm_Load(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection
                {
                    ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MedicalStore;Integrated Security=True"
                };
                con.Open();
                SqlDataAdapter ad = new SqlDataAdapter("Select * From CPurchase", con);
                DataSet ds = new DataSet();
                ad.Fill(ds, "CPurchase");
                con.Close();

                //cp.Load(@"E:\Medical Store\MedicalStore\MedicalStore\MedicalStore\CReports\PurchaseReport.rpt");
                DirectoryInfo di = new DirectoryInfo("../../");
                string reportPath = di.FullName + @"CReports\PurchaseReport.rpt";
                cp.Load(reportPath);
                cp.SetDataSource(ds);
                crystalReportViewer1.ReportSource = cp;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.Message);
            }
        }
    }
}
