using MedicalStore.Helper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace MedicalStore
{
    public partial class Login : MetroFramework.Forms.MetroForm
    {
        public static string passtext;
        DataTable dtable;
        DataSet ds;
        ConnectionString cs = new ConnectionString();
        List<StoredProcedureParameter> _SPParameter = new List<StoredProcedureParameter>();

        public Login()
        {
            InitializeComponent();
            int_data();
            Txtuser.Text = "admin@gmail.com";
            Txtpassword.Text = "2523";
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void Txtuser_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
                Txtpassword.Focus();
        }

        private void Txtpassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
                Btnlogin.Focus();
        }

        //old working code

        //private void Btnlogin_Click(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        OleDbConnection con;
        //        OleDbCommand cmd;
        //        OleDbDataReader dr;

        //        var DBPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\")) + "Access_DB\\MedicalStore.mdb";
        //        var oledbProvider = ConfigurationManager.AppSettings["Ms_Access_Provider"].ToString();
        //        con = new OleDbConnection(oledbProvider + "Data Source=" + DBPath);

        //        cmd = new OleDbCommand();
        //        con.Open();
        //        cmd.Connection = con;
        //        cmd.CommandText = "SELECT * FROM dbo_register_user where email_id='" + Convert.ToString(Txtuser.Text) + "' AND password='" + Convert.ToString(Txtpassword.Text) + "'";
        //        dr = cmd.ExecuteReader();
        //        if (dr.Read())
        //        {
        //            MessageBox.Show("You have successfully Log In.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            this.Hide();
        //            AdminForm af = new AdminForm();
        //            passtext = Txtuser.Text;
        //            save_data();
        //            af.Show();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Username or password is incorrect");
        //            errorProvider1.SetError(Txtpassword, "Password Incorrect!");
        //        }

        //        con.Close();

        //        //using sql
        //        _SPParameter = new List<StoredProcedureParameter>();
        //        _SPParameter.Add(new StoredProcedureParameter { Key = "email", Value = Convert.ToString(Txtuser.Text) });
        //        _SPParameter.Add(new StoredProcedureParameter { Key = "password", Value = Convert.ToString(Txtpassword.Text) });
        //        ds = new DataSet();
        //        ds = StoredProcedure.Call("GetLoginDetails", _SPParameter);
        //        dtable = ds.Tables[0];

        //        if (dtable.Rows.Count == 1)
        //        {
        //            MessageBox.Show("You have successfully Log In.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //            this.Hide();
        //            AdminForm af = new AdminForm();
        //            passtext = Txtuser.Text;
        //            save_data();
        //            af.Show();
        //        }
        //        else
        //        {
        //            errorProvider1.SetError(Txtpassword, "Password Incorrect!");
        //        }
        //    }
        //    catch (Exception ex)
        //    {

        //    }
        //}

        private void Btnlogin_Click(object sender, EventArgs e)
        {

            try
            {
                Txtuser.Text = "admin@gmail.com";
                Txtpassword.Text = "2523";
                _SPParameter = new List<StoredProcedureParameter>();
                _SPParameter.Add(new StoredProcedureParameter { Key = "email", Value = Convert.ToString(Txtuser.Text) });
                _SPParameter.Add(new StoredProcedureParameter { Key = "password", Value = Convert.ToString(Txtpassword.Text) });
                ds = new DataSet();
                ds = StoredProcedure.Call("GetLoginDetails", _SPParameter);
                dtable = ds.Tables[0];

                if (dtable.Rows.Count == 1)
                {
                    //TODO temp comment
                    //MessageBox.Show("You have successfully Log In.", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Hide();
                    AdminForm af = new AdminForm();
                    passtext = Txtuser.Text;
                    save_data();
                    af.Show();

                }
                else
                {
                    errorProvider1.SetError(Txtpassword, "Password Incorrect!");
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void Btncancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void int_data()
        {
            if (Properties.Settings.Default.UserName != string.Empty)
            {
                if (Properties.Settings.Default.Rename == "yes")
                {
                    Txtuser.Text = Properties.Settings.Default.UserName;
                    Txtpassword.Text = Properties.Settings.Default.Password;
                    Txtcheck.Checked = true;
                }
                else
                {
                    Txtuser.Text = Properties.Settings.Default.UserName;
                }
            }
        }
        private void save_data()
        {
            if (Txtcheck.Checked)
            {
                Properties.Settings.Default.UserName = Txtuser.Text;
                Properties.Settings.Default.Password = Txtpassword.Text;
                Properties.Settings.Default.Rename = "yes";
                Properties.Settings.Default.Save();
            }
            else
            {
                Properties.Settings.Default.UserName = Txtuser.Text;
                Properties.Settings.Default.Password = "";
                Properties.Settings.Default.Rename = "no";
                Properties.Settings.Default.Save();
            }
        }
    }
}
