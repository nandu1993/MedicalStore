using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
//using Standard.Licensing;
//using Standard.Licensing.Validation;

namespace MedicalStore.Helper
{
    public class Common
    {
        SqlDataReader rdr;
        DataTable dtable = new DataTable();
        SqlConnection con;
        SqlCommand cmd = null;
        DataTable dt = new DataTable();
        ConnectionString cs = new ConnectionString();

        public string GetUniqueKey(int maxSize)
        {
        GetUniqueId:
            string unique_Name = string.Empty;
            char[] chars = new char[62];
            chars = "123456789".ToCharArray();
            byte[] data = new byte[1];
            RNGCryptoServiceProvider crypto = new RNGCryptoServiceProvider();
            crypto.GetNonZeroBytes(data);
            data = new byte[maxSize];
            crypto.GetNonZeroBytes(data);
            StringBuilder result = new StringBuilder(maxSize);
            foreach (byte b in data)
            {
                result.Append(chars[b % (chars.Length)]);
            }
            unique_Name = "C-" + result.ToString();

            con = new SqlConnection(cs.DBConn);
            con.Open();
            string ct = "select CustomerId from Customer where CustomerId=@find";

            cmd = new SqlCommand(ct);
            cmd.Connection = con;
            cmd.Parameters.Add(new SqlParameter("@find", System.Data.SqlDbType.NChar, 30, "CustomerId"));
            cmd.Parameters["@find"].Value = unique_Name;
            rdr = cmd.ExecuteReader();

            if (rdr.Read())
            {

                if ((rdr != null))
                {
                    rdr.Close();
                }
                goto GetUniqueId;
            }

            return unique_Name;
        }

        public static string GetColumnName(int index)
        {
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            var value = "";

            if (index >= letters.Length)
                value += letters[index / letters.Length - 1];

            value += letters[index % letters.Length - 1];

            return value;
        }

        public string GetPrinterName()
        {
            string printerName = string.Empty;

            con = new SqlConnection(cs.DBConn);
            con.Open();
            cmd = con.CreateCommand();
            cmd.CommandText = "SELECT RTRIM(PrinterName) from PosPrinterSetting where PrinterType='Invoice Printer' and IsEnabled='Yes'";
            rdr = cmd.ExecuteReader();
            if (rdr.Read())
            {
                printerName = rdr.GetValue(0).ToString();
            }
            if ((rdr != null))
            {
                rdr.Close();
            }
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }

            return printerName;
        }

        public void Backup()
        {
            try
            {
                var dbBackupPath = ConfigurationManager.AppSettings["DBBackUpPath"].ToString();
                var dbBackupPath2 = ConfigurationManager.AppSettings["DBBackUpPath2"].ToString();
                var dbName = "MedicalStore_DB_" + DateTime.Now.ToString("dd-MM-yyyy_HH-mm-ss") + ".BAK";
                var temp_Name = dbBackupPath + dbName;
                var temp_Name2 = dbBackupPath2 + dbName;

                con = new SqlConnection(cs.DBConn);
                con.Open();

                cmd = new SqlCommand();

                //CREATE DIRECTORY IF NOT EXIST
                if (!Directory.Exists(dbBackupPath))
                {
                    Directory.CreateDirectory(dbBackupPath);
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "BACKUP DATABASE MedicalStore TO DISK = '" + temp_Name + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                    //MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "BACKUP DATABASE MedicalStore TO DISK = '" + temp_Name + "'";
                    cmd.Connection = con;
                    cmd.ExecuteNonQuery();
                    //MessageBox.Show(@"database backup successfully to - " + Environment.NewLine + @"" + temp_Name + "", "Backup Database - 21 Table Restaurant", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                string[] files = Directory.GetFiles(dbBackupPath);

                foreach (string file in files)
                {
                    FileInfo fi = new FileInfo(file);
                    if (fi.CreationTime < DateTime.Now.AddDays(-10))
                    {
                        //fi.CopyTo(destFile,true);
                        fi.Delete();
                    }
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

        /// <summary>
        /// validate license
        /// </summary>
        public void ValidateLicense()
        {
            //Global.IslicenseValid = false;
            //if (string.IsNullOrEmpty(Global.LicensePublicKey))
            //{
            //    return;
            //}

            //string fileName = Application.StartupPath + "License.lic";
            //StreamReader reader = new StreamReader(fileName);
            //var license = License.Load(reader);

            //var validationFailures = license.Validate()
            //                    .ExpirationDate()
            //                    .When(lic => lic.Type == LicenseType.Standard)
            //                    .And()
            //                    .Signature(Convert.ToString(Global.LicensePublicKey))
            //                    .AssertValidLicense();
            //if (validationFailures.Any())
            //{
            //    Global.IslicenseValid = false;

            //    foreach (var failure in validationFailures)
            //    {
            //        Console.WriteLine(failure.GetType().Name + ": " + failure.Message + " - " + failure.HowToResolve);

            //        MessageBox.Show(failure.HowToResolve, failure.Message, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    Global.IslicenseValid = true;
            //}
        }

        //internal string GenerateLicense(string clientName, string email, int validityYear)
        //{
        //    string passPhrase = "d7494d060beb41679c9fd557e8ad1d9a0";
        //    //var keyGenerator = Standard.Licensing.Security.Cryptography.KeyGenerator.Create();
        //    //var keyPair = keyGenerator.GenerateKeyPair();
        //    var privateKey = keyPair.ToEncryptedPrivateKeyString(passPhrase);
        //    var publicKey = keyPair.ToPublicKeyString();

        //    var license = Standard.Licensing.License.New()
        //        .WithUniqueIdentifier(Guid.NewGuid())
        //        .As(LicenseType.Standard)
        //        .ExpiresAt(DateTime.Now.AddYears(validityYear))
        //        .WithMaximumUtilization(5)
        //        .WithProductFeatures(new Dictionary<string, string>
        //            {
        //                {"RMS", "yes"},
        //            })
        //        .LicensedTo(clientName, email)
        //        .CreateAndSignWithPrivateKey(privateKey, passPhrase);

        //    File.WriteAllText("License.lic", license.ToString(), Encoding.UTF8);

        //    return publicKey;
        //}
    }
}
