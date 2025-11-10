using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using System.Collections;
using mobile_store.Model;



namespace mobile_store
{
    class MainClass
    {
        // Connection String
        // Data Source=LAPTOP-QBUK3ICL\SQLEXPRESS;Integrated Security=True;Command Timeout=30
        public static string con_String = "Data Source=LAPTOP-QBUK3ICL\\SQLEXPRESS;Initial Catalog=DBMobile;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\"; ";
        public static Microsoft.Data.SqlClient.SqlConnection con = new Microsoft.Data.SqlClient.SqlConnection(con_String);

        // user validations

        public static bool IsValidUser(string user, string pass)
        {
            bool isValid = false;

            string qry = @"SELECT * from tbluser where uUsername = '" + user + "' and uPass = '" + pass + "'  ";

            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                isValid = true;
            }

            return isValid;


        }
        // for insert update delete

        public static int SQl(string qry, Hashtable ht)
        {
            int res = 0;

            try
            {
                SqlCommand cmd = new SqlCommand(qry, con);
                cmd.CommandType = CommandType.Text;
                foreach (DictionaryEntry de in ht)
                {
                    cmd.Parameters.AddWithValue(de.Key.ToString(), de.Value);
                }
                if (con.State == ConnectionState.Closed) { con.Open(); }
                res = cmd.ExecuteNonQuery();
                if (con.State == ConnectionState.Open) { con.Close(); }
            }
            catch (Exception ex)
            {
                if (con.State == ConnectionState.Open) { con.Close(); }
                MessageBox.Show(ex.Message);
            }
            return res;
        }

        // get the datatable for edit 

        public static DataTable GetData(string qry)
        {
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }

        // load data into datagridview
            
            

        public static void LoadData(string qry, DataGridView gv)
        {
            //Serial no in gried view

            gv.DataSource = GetData(qry);

            int count = 0;
            foreach (DataGridViewRow row in gv.Rows)
            {
                count++;
                row.Cells[0].Value = count;
            }

            /* gv.CellFormatting += new DataGridViewCellFormattingEventHandler(gv_CellFormatting);

             try
             {
                 SqlCommand cmd = new SqlCommand(qry, con);
                 cmd.CommandType = CommandType.Text;
                 SqlDataAdapter da = new SqlDataAdapter(cmd);
                 DataTable dt = new DataTable();
                 da.Fill(dt);

                 gv.DataSource = dt;
             }
             catch (Exception ex)
             {
                 MessageBox.Show(ex.ToString());
                 con.Close();
             }*/
        }
        private static void gv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView gv = (DataGridView)sender;
            int count = 0;

            foreach (DataGridViewRow row in gv.Rows)
            {
                count++;
                row.Cells[0].Value = count;
            }
        }


        //clear controls on form

        public static void ClearControls(Form f)
        {
            foreach (Control c in f.Controls)
            {
                Type type = c.GetType();

                if (type == typeof(TextBox))
                {
                    TextBox t = (TextBox)c;
                    c.Text = "";
                }
                else if (type == typeof(ComboBox))
                {
                    ComboBox cb = (ComboBox)c;
                    cb.SelectedIndex = 0;
                    cb.SelectedIndex = -1;
                }

                else if (type == typeof(CheckBox))
                {
                    ((CheckBox)c).Checked = false;
                }

                //you can add other controls like this 

            }
        }

        // blur background

        public static void BlurBackground(Form Model)
        {
            Form Background = new Form();
            using (Model)
            {
                Background.StartPosition = FormStartPosition.Manual;
                Background.FormBorderStyle = FormBorderStyle.None;
                Background.Opacity = 0.5d;
                Background.BackColor = Color.Black;
                Background.Size = frmMain.Instance.Size;
                Background.Location = frmMain.Instance.Location;
                Background.ShowInTaskbar = false;
                Background.Show();
                Model.Owner = Background;
                Model.ShowDialog(Background);
                Background.Dispose();

            }
        }

        // combo box fill 

        public static void CBFill(string qry, ComboBox cb)
        {
            SqlCommand cmd = new SqlCommand(qry, con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cb.DisplayMember = "Name";   // Now works ✅
            cb.ValueMember = "Id";
            cb.DataSource = dt;
            cb.SelectedIndex = -1;


        }

        


        internal static void ClearAll(frmBrandAdd frmBrandAdd)
        {
            // throw new NotImplementedException();
            ClearControls(frmBrandAdd);
        }

        internal static void ClearAll(frmProductAdd frmProductAdd)
        {
            ClearControls(frmProductAdd);
        }

        

        internal static void ClearAll(fmUserAdd fmUserAdd)
        {
           ClearControls(fmUserAdd);
        }

        internal static void ClearAll(frmColorAdd frmColorAdd)
        {
            ClearControls(frmColorAdd);
        }
    }
}



