using System;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;
using MedicalStore.Helper;
using Microsoft.VisualBasic;

namespace MedicalStore
{
    public partial class frmPrinterSetting
    {
        SqlCommand cmd;
        SqlConnection con;
        DataTable dtable;
        SqlDataAdapter adp;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        SqlDataReader rdr;
        public frmPrinterSetting()
        {
            InitializeComponent();
            _btnDelete.Name = "btnDelete";
            _btnUpdate.Name = "btnUpdate";
            _btnSave.Name = "btnSave";
            _btnNew.Name = "btnNew";
            _dgw.Name = "dgw";
        }

        private string st2;

        public void Reset()
        {
            cmbPrinterType.SelectedIndex = -1;
            cmbPrinter.Text = "";
            chkIsEnabled.Checked = true;
            btnSave.Enabled = true;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            cmbPrinterType.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (Strings.Len(Strings.Trim(cmbPrinterType.Text)) == 0)
            {
                MessageBox.Show("Please select printer type", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPrinterType.Focus();
                return;
            }

            if (Strings.Len(Strings.Trim(cmbPrinter.Text)) == 0)
            {
                MessageBox.Show("Please select printer", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPrinter.Focus();
                return;
            }

            if (chkIsEnabled.Checked == true)
            {
                st2 = "Yes";
            }
            else
            {
                st2 = "No";
            }

            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string ct = "select PrinterType from PosPrinterSetting where PrinterType='" + cmbPrinterType.Text + "'";
                cmd = new SqlCommand(ct);
                cmd.Connection = con;
                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    MessageBox.Show("Record already exists", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    if ((rdr != null))
                    {
                        rdr.Close();
                    }
                    return;
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertUpdatePrinterSetting";
                cmd.Parameters.Add("@printerId", SqlDbType.Int).Value = 0;
                cmd.Parameters.Add("@printerType", SqlDbType.NVarChar).Value = cmbPrinterType.Text;
                cmd.Parameters.Add("@printerName", SqlDbType.NVarChar).Value = cmbPrinter.Text;
                cmd.Parameters.Add("@isEnabled", SqlDbType.VarChar).Value = st2;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Successfully saved", "POS Printer Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
                Getdata();
                Reset();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void Getdata()
        {
            try
            {
                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand("SELECT PrinterId,RTRIM(PrinterType), RTRIM(PrinterName),RTRIM(IsEnabled) from PosPrinterSetting order by PrinterName", con);
                rdr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                dgw.Rows.Clear();
                while (rdr.Read() == true)
                {
                    dgw.Rows.Add(rdr[0], rdr[1], rdr[2], rdr[3]);
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateInstalledPrintersCombo()
        {
            try
            {
                // Add list of installed printers found to the combo box.
                // The pkInstalledPrinters string will be used to provide the display string.
                int i;
                string pkInstalledPrinters;
                cmbPrinter.Items.Clear();
                var loopTo = PrinterSettings.InstalledPrinters.Count - 1;
                for (i = 0; i <= loopTo; i++)
                {
                    pkInstalledPrinters = PrinterSettings.InstalledPrinters[i];
                    cmbPrinter.Items.Add(pkInstalledPrinters);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPrinterSetting_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectNextControl(ActiveControl, true, true, true, false); // for Select Next Control
            }
        }

        private void frmSMSSetting_Load(object sender, EventArgs e)
        {
            Getdata();
            PopulateInstalledPrintersCombo();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Do you really want to delete this record?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    DeleteRecord();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteRecord()
        {
            try
            {
                int RowsAffected = 0;
                con = new SqlConnection(cs.DBConn);
                con.Open();
                string cq = "delete from PosPrinterSetting where PrinterId=" + txtID.Text + "";
                cmd = new SqlCommand(cq);
                cmd.Connection = con;
                RowsAffected = cmd.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    MessageBox.Show("Successfully deleted", "Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                    Getdata();
                }
                else
                {
                    MessageBox.Show("No Record found", "Sorry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Reset();
                }
                
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgw_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                if (dgw.Rows.Count > 0)
                {
                    var dr = dgw.SelectedRows[0];
                    txtID.Text = dr.Cells[0].Value.ToString();
                    cmbPrinterType.Text = dr.Cells[1].Value.ToString();
                    cmbPrinter.Text = dr.Cells[2].Value.ToString();
                    if (dr.Cells[3].Value.ToString() == "Yes")
                    {
                        chkIsEnabled.Checked = true;
                    }
                    else
                    {
                        chkIsEnabled.Checked = false;
                    }

                    btnUpdate.Enabled = true;
                    btnDelete.Enabled = true;
                    btnSave.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgw_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            string strRowNumber = (e.RowIndex + 1).ToString();
            var size = e.Graphics.MeasureString(strRowNumber, Font);
            if (dgw.RowHeadersWidth < Convert.ToInt32(size.Width + 20f))
            {
                dgw.RowHeadersWidth = Convert.ToInt32(size.Width + 20f);
            }

            var b = SystemBrushes.ControlText;
            e.Graphics.DrawString(strRowNumber, Font, b, e.RowBounds.Location.X + 15, e.RowBounds.Location.Y + (e.RowBounds.Height - size.Height) / 2f);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (Strings.Len(Strings.Trim(cmbPrinterType.Text)) == 0)
            {
                MessageBox.Show("Please select printer type", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPrinterType.Focus();
                return;
            }

            if (Strings.Len(Strings.Trim(cmbPrinter.Text)) == 0)
            {
                MessageBox.Show("Please select printer", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPrinter.Focus();
                return;
            }

            try
            {
                if (chkIsEnabled.Checked == true)
                {
                    st2 = "Yes";
                }
                else
                {
                    st2 = "No";
                }

                con = new SqlConnection(cs.DBConn);
                con.Open();
                cmd = new SqlCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "InsertUpdatePrinterSetting";
                cmd.Parameters.Add("@printerId", SqlDbType.Int).Value = txtID.Text;
                cmd.Parameters.Add("@printerType", SqlDbType.NVarChar).Value = cmbPrinterType.Text;
                cmd.Parameters.Add("@printerName", SqlDbType.NVarChar).Value = cmbPrinter.Text;
                cmd.Parameters.Add("@isEnabled", SqlDbType.VarChar).Value = st2;
                cmd.Connection = con;
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Successfully updated", "POS Printer Setting", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnUpdate.Enabled = false;
                Getdata();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}