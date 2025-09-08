using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace MedicalStore.Helper
{
    public class StoredProcedure
    {
        public static DataSet Call1(string StoredProcedureName, List<StoredProcedureParameter> Parameters)
        {
            SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["MedicalStore_Connection"].ConnectionString);
            SqlCommand cmd = new SqlCommand(StoredProcedureName, con);
            cmd.CommandType = CommandType.StoredProcedure;
            for (var i = 0; i < Parameters.Count; i++)
            {
                cmd.Parameters.AddWithValue(Parameters[i].Key, Parameters[i].Value);
            }
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            da.Fill(ds);
            return ds;
        }

        public static DataSet Call(string StoredProcedureName, List<StoredProcedureParameter> Parameters)
        {
            SqlConnection sqlCon = null;
            string con = ConfigurationManager.ConnectionStrings["MedicalStore_Connection"].ConnectionString;
            using (sqlCon = new SqlConnection(con))
            {
                sqlCon.Open();
                SqlCommand cmd = new SqlCommand(StoredProcedureName, sqlCon);
                cmd.CommandType = CommandType.StoredProcedure;
                for (var i = 0; i < Parameters.Count; i++)
                {
                    cmd.Parameters.AddWithValue(Parameters[i].Key, Parameters[i].Value);
                }
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (sqlCon.State == ConnectionState.Open)
                {
                    cmd.Dispose();
                    sqlCon.Close();
                    sqlCon.Dispose();
                }
                return ds;
            }
        }

        public static DataSet Call2(string query)
        {
            try
            {
                var DBPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\")) + "Access_DB\\MedicalStore.mdb";
                var oledbProvider = ConfigurationManager.AppSettings["Ms_Access_Provider"].ToString();

                OleDbConnection con = new OleDbConnection(oledbProvider + "Data Source=" + DBPath);
                using (OleDbConnection cn = DbUtility.eConnection(DBPath))
                {
                    //oleDbCon.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = cn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = query;

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (cn.State == ConnectionState.Open)
                    {
                        cmd.Dispose();
                        cn.Close();
                        cn.Dispose();
                    }
                    return ds;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static DataSet CallExecuteNonQuery(string query)
        {
            try
            {
                var DBPath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\")) + "Access_DB\\MedicalStore.mdb";
                var oledbProvider = ConfigurationManager.AppSettings["Ms_Access_Provider"].ToString();

                OleDbConnection con = new OleDbConnection(oledbProvider + "Data Source=" + DBPath);
                using (OleDbConnection cn = DbUtility.eConnection(DBPath))
                {
                    //oleDbCon.Open();
                    OleDbCommand cmd = new OleDbCommand();
                    cmd.Connection = cn;
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = query;

                    OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    if (cn.State == ConnectionState.Open)
                    {
                        cmd.Dispose();
                        cn.Close();
                        cn.Dispose();
                    }
                    return ds;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static bool HasRow(DataSet ds)
        {
            if (ds != null)
            {
                if (ds.Tables.Count > 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

    public class StoredProcedureParameter
    {
        public string Key { get; set; }
        public object Value { get; set; }
        public bool IsRequired { get; set; }
    }

    public static class DbUtility
    {
        public static OleDbConnection eConnection(string srcString)
        {
            OleDbConnection connection;
            var oledbProvider = ConfigurationManager.AppSettings["Ms_Access_Provider"].ToString();
            string conString = oledbProvider+"Data Source=" + srcString + ";";
            connection = new OleDbConnection(conString);
            connection.Open();
            return connection;
        } 
    }
}
