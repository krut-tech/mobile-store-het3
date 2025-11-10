using Guna.UI2.WinForms;
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic;
using mobile_store.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using TheArtOfDevHtmlRenderer.Adapters.Entities;


namespace mobile_store.View
{
    public partial class frmPOS : Sample
    {
        private object nam;

        public frmPOS()
        {
            InitializeComponent();


        }

        // string builder to join query text if brand or ram values are checked

        StringBuilder sb = new StringBuilder("");

        private void frmPOS_Load(object sender, EventArgs e)
        {
            loadBrand();

            string qry = @"Select max (pPrice) 'Max' from tblproduct ";
            DataTable dt = MainClass.GetData(qry);
            lblMax.Text = Convert.ToDouble(dt.Rows[0][0].ToString()).ToString("N0");

            TrackBar1.Maximum = Convert.ToInt32(dt.Rows[0][0].ToString()) / 2;
            TrackBar2.Maximum = Convert.ToInt32(dt.Rows[0][0].ToString());
            TrackBar2.Minimum = Convert.ToInt32(dt.Rows[0][0].ToString()) / 2;


            TrackBar2.Value = Convert.ToInt32(dt.Rows[0][0].ToString());

            loadProduct();

        }

        private void loadBrand()
        {
            string qry = @"select * from tblBrand";
            DataTable dt = MainClass.GetData(qry);

            foreach (DataRow row in dt.Rows)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = new Guna.UI2.WinForms.Guna2CheckBox();
                ck.AutoSize = true;
                ck.Text = row["bName"].ToString();
                BrandPanel.Controls.Add(ck);

                ck.CheckedChanged += new EventHandler(guna2CheckBox1_CheckedChanged);

            }

        }

        private void BrandPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TrackBar1_Scroll(object sender, ScrollEventArgs e)
        {
            lblMin.Text = Convert.ToDouble(TrackBar1.Value).ToString("N0");
            loadProduct();
        }

        private void TrackBar2_Scroll(object sender, ScrollEventArgs e)
        {
            lblMax.Text = Convert.ToDouble(TrackBar2.Value).ToString("N0");
            loadProduct();


        }

        private void loadProduct()
        {
            flowLayoutPanel1.Controls.Clear();

            sb.Clear();

            sb.Append(@"select * from tblProduct   p
                            INNER JOIN tblColor c ON c.ColorID = p.ColorID
                            INNER JOIN tblBrand b ON b.brandID = p.brandID 
                            where pName like '%" + txtSearch.Text + "%' and pPrice" +
                            " between " + Convert.ToDouble(lblMin.Text) + " and " + Convert.ToDouble(lblMax.Text) + " ");

            if (qry1 != "")
            {
                sb.Append(" and ram IN (" + qry1 + ") ");
            }
            if (qry2 != "")
            {
                sb.Append(" and b.bName IN (" + qry2 + ") ");
            }

            string qry = sb.ToString();

            DataTable dt = MainClass.GetData(qry);



            foreach (DataRow row in dt.Rows)
            {

                byte[] img = (byte[])(row["pImage"]);

                AddItems(row["proID"].ToString(), row["pName"].ToString() + "" + row["ram"].ToString() + "" + row["storage"].ToString(),
                    row["pRating"].ToString(),
                  Image.FromStream(new MemoryStream(img)), row["pPrice"].ToString(), row["pCost"].ToString());


            }


        }

        private void AddItems(string id, string name, string rate, Image pimg, string price, string cost)
        {

            var w = new ucProduct()
            {
                PName = name,
                pRating = Convert.ToSingle(rate),
                pImage = pimg,
                pPrice = price,
                PCost = cost,
                id = Convert.ToInt32(id)

            };

            flowLayoutPanel1.Controls.Add(w);
            w.onSe1ect += (ss, ee) =>
            {
                var wdg = (ucProduct)ss;

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (Convert.ToInt32(row.Cells["dgvProID"].Value) == wdg.id)
                    {
                        row.Cells["dgvQty"].Value = int.Parse(row.Cells["dgvQty"].Value.ToString()) + 1;
                        row.Cells["dgvAmount"].Value = (int.Parse(row.Cells["dgvAmount"].Value.ToString())) *
                                        int.Parse(row.Cells["dgvPrice"].Value.ToString());
                        row.Cells["dgvCost"].Value = (int.Parse(row.Cells["dgvAmount"].Value.ToString())) *
                                       double.Parse(wdg.PCost);

                        GetTotal();
                        return;

                    }
                }

                //not match the add new row 
                dataGridView1.Rows.Add(new object[] { 0, 0, wdg.id, wdg.PName, 1, wdg.pPrice, wdg.pPrice, wdg.PCost });
                GetTotal();
                // Guna2DataGridView1.rows.ADD(new object[] { 0, 0, wdg.id, wdg.Name, 1, wdg.pPrice, wdg.pPrice, wdg.PCost });

            };

        }


        private void GetTotal()
        {
            double tot = 0;
            txtTotal.Text = "00";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                tot += double.Parse(row.Cells["dgvAmount"].Value.ToString());
            }

            txtTotal.Text = tot.ToString("N0");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            int count = 0;

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                count++;
                row.Cells[0].Value = count;
            }
        }

        private void txtRec_TextChanged(object sender, EventArgs e)
        {
            double amt = 0;
            double rec = 0;
            double.TryParse(txtTotal.Text, out amt);
            //double.TryParse(txtRec.Text, out amt);
            double.TryParse(txtRec.Text, out rec);

            double change = rec - amt;
            txtChange.Text = Math.Abs(change).ToString("N0");


        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            txtTotal.Text = "00";
            txtChange.Text = "00";
            txtRec.Text = "00";
            txtCustomer.Text = "";

            foreach (Control cc in BrandPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)cc;
                ck.Checked = false;
            }

            foreach (Control cc in RamPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)cc;
                ck.Checked = false;
            }

            TrackBar1.Value = 0;
            TrackBar2.Value = TrackBar2.Maximum;
            lblMin.Text = "0";
            lblMax.Text = TrackBar2.Maximum.ToString();

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            foreach (var item in flowLayoutPanel1.Controls)
            {
                var pro = (ucProduct)item;
                pro.Visible = pro.PName.ToLower().Contains(txtSearch.Text.Trim().ToLower());
            }
        }

        string qry1 = "";
        string qry2 = "";


        private void guna2CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            qry1 = "";
            foreach (Control c in RamPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)c;
                if (ck.Checked)
                {
                    if (qry1 == "")
                    {
                        qry1 = "'" + ck.Text + "'";
                    }
                    else
                    {
                        qry1 += ",'" + ck.Text + "'";
                    }
                }

            }

            // for brand qry 

            qry2 = "";
            foreach (Control c in BrandPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)c;
                if (ck.Checked)
                {
                    if (qry2 == "")
                    {
                        qry2 = "'" + ck.Text + "'";
                    }
                    else
                    {
                        qry2 += ",'" + ck.Text + "'";
                    }
                }

            }

            loadProduct();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string qryMian = "";  // maintable
            string qryDetail = ""; // detail table
            int r;


            qryMian = @"insert into tblMain Values (@tdate,  @Customer,@total,@rec,@change);
                      SELECT SCOPE_IDENTITY()" ;


            SqlCommand cmd1 = new SqlCommand(qryMian, MainClass.con);
            cmd1.Parameters.AddWithValue("tdate",DateTime.Now.Date);
            cmd1.Parameters.AddWithValue("@customer",txtCustomer.Text);
            cmd1.Parameters.AddWithValue("@total",Convert.ToDouble(txtTotal.Text));
            cmd1.Parameters.AddWithValue("@rec", Convert.ToDouble(txtRec.Text));
            cmd1.Parameters.AddWithValue("@change", Convert.ToDouble(txtChange.Text));
            MainClass.con.Open();
            r = Convert.ToInt32(cmd1.ExecuteScalar());

            if(r > 0)
            {
                qryDetail = @"insert into tbldetail values (@mainID,@proID,@qry,@price,@cost,@amount)";

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    SqlCommand cmd2 = new SqlCommand(qryDetail, MainClass.con);
                    cmd2.Parameters.AddWithValue("@mainID", r);
                    cmd2.Parameters.AddWithValue("@proID", Convert.ToInt32(row.Cells["dgvProID"].Value));
                    cmd2.Parameters.AddWithValue("@qry", Convert.ToInt32(row.Cells["dgvQty"].Value));
                    cmd2.Parameters.AddWithValue("@price", Convert.ToDouble(row.Cells["dgvPrice"].Value));
                    cmd2.Parameters.AddWithValue("@cost", Convert.ToDouble(row.Cells["dgvCost"].Value));
                    cmd2.Parameters.AddWithValue("@amount", Convert.ToDouble(row.Cells["dgvAmount"].Value));

                    cmd2.ExecuteNonQuery();

                }
            }

            MainClass.con.Close();

            dataGridView1.Rows.Clear();
            txtTotal.Text = "00";
            txtChange.Text = "00";
            txtRec.Text = "00";
            txtCustomer.Text = "";

            foreach (Control cc in BrandPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)cc;
                ck.Checked = false;
            }

            foreach (Control cc in RamPanel.Controls)
            {
                Guna.UI2.WinForms.Guna2CheckBox ck = (Guna.UI2.WinForms.Guna2CheckBox)cc;
                ck.Checked = false;
            }

            TrackBar1.Value = 0;
            TrackBar2.Value = TrackBar2.Maximum;
            lblMin.Text = "0";
            lblMax.Text = TrackBar2.Maximum.ToString();


            MessageBox.Show("saved sucessfully");

        }
    }
}
