using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace MedicalStore.CReport_Form
{
    public partial class CProductProfitReports : MetroFramework.Forms.MetroForm
    {
        ReportDocument rd = new ReportDocument();
        SqlConnection con = new SqlConnection
        {
            ConnectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=MedicalStore;Integrated Security=True"
        };
        public CProductProfitReports(MedicalStore.AdminForm pa)
        {
            InitializeComponent();
            this.MdiParent = pa;
        }

        private void CProductProfitReports_Load(object sender, EventArgs e)
        {
            //rd.Load(@"E:\Medical Store\MedicalStore\MedicalStore\MedicalStore\CReports\CrystalReportCProfit.rpt");
            DirectoryInfo di = new DirectoryInfo("../../");
            string reportPath = di.FullName + @"CReports\CrystalReportCProfit.rpt";
            rd.Load(reportPath);
            //con.Open();
            SqlDataAdapter ad = new SqlDataAdapter("select * from Csellinfo", con);
            DataSet dt = new DataSet();
            ad.Fill(dt, "Csellinfo");
            rd.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rd;
            crystalReportViewer1.Refresh();
            con.Close();
        }
    }
}
