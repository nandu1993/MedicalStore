using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace MedicalStore.Report_Form
{
    public partial class PDailyBar : MetroFramework.Forms.MetroForm
    {
        ReportDocument rd = new ReportDocument();
        SqlConnection con = new SqlConnection
        {
            ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MedicalStore;Integrated Security=True"
        };
        public PDailyBar(MedicalStore.AdminForm pa)
        {
            InitializeComponent();
            this.MdiParent = pa;
        }

        private void PWeeklyBar_Load(object sender, EventArgs e)
        {
            //rd.Load(@"E:\Medical Store\MedicalStore\MedicalStore\MedicalStore\Reports\CrystalReportDailyC.rpt");
            DirectoryInfo di = new DirectoryInfo("../../");
            string reportPath = di.FullName + @"Reports\CrystalReportDailyC.rpt";
            rd.Load(reportPath);
            try
            {
                con.Open();
                SqlDataAdapter ad = new SqlDataAdapter("select * from SaleInfor",con);
                DataSet ds = new DataSet();
                ad.Fill(ds);
                rd.SetDataSource(ds);
                crystalReportViewer1.ReportSource = rd;
                crystalReportViewer1.Refresh();
                con.Close();
            }
            catch (Exception ex)
            {

            }
        }
    }
}
