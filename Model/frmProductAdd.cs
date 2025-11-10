using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace mobile_store.Model
{
    public partial class frmProductAdd : SampleAdd
    {
        public frmProductAdd()
        {
            InitializeComponent();
        }

       private void frmProductAdd_Load(object sender, EventArgs e)
{
    string qry1 = "select brandID 'id' , bName 'name' from tblBrand ";
    MainClass.CBFill(qry1, cbBrand);

    string qry2 = "select colorID 'id' , cName 'name' from tblColor ";
    MainClass.CBFill(qry2, cbColor);

    // load data for edit
    if (editID > 0)
    {
        string qry = @"select * FROM tblProduct p
                        INNER JOIN tblColor c ON c.ColorID = p.ColorID
                        INNER JOIN tblBrand b ON b.brandID = p.brandID
                        where proID = " + editID;

        DataTable dt = MainClass.GetData(qry);

        foreach (DataRow row in dt.Rows)
        {       
            txtName.Text = row["pName"].ToString();
            cbBrand.SelectedValue = row["brandID"].ToString();
            cbColor.SelectedValue = row["ColorID"].ToString();
            cbSystem.Text = row["pSystem"].ToString();
            txtRam.Text = row["ram"].ToString();
            txtStorage.Text = row["storage"].ToString();
            txtfcam.Text = row["fCamra"].ToString();
            txtbcam.Text = row["bCamra"].ToString();
            txtyear.Text = row["modelyear"].ToString();
            txtbettry.Text = row["battery"].ToString();
            txtcost.Text = row["pCost"].ToString();
            txtprice.Text = row["pPrice"].ToString();
            txtscreen.Text = row["screenSize"].ToString();
            cbsim.Text = row["pSim"].ToString();

            
            txtrating.Value = Convert.ToInt32(row["pRating"].ToString());

            byte[] img = (byte[])(row["pImage"]);
            txtPic.Image = Image.FromStream(new MemoryStream(img));
        }
    }
}
        
        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (editID == 0) // save
            {
                qry = @"insert into tblProduct values (@name,@brand,@color,@system,@ram,@storage,
                      @fcam,@bcam,@year,@battery,@cost,@sale,@screen,@sim,@rate,@pic)";
            }
            else // update
            {
                qry = @"UPDATE tblProduct SET 
                                pName = @name,
                                brandID = @brand,
                                ColorID = @color,
                                pSystem = @system,
                                ram = @ram,
                                storage = @storage,
                                fCamra = @fcam,
                                bCamra = @bcam,
                                modelyear = @year,
                                battery = @battery,
                                pCost = @cost,
                                pPrice = @sale,
                                screenSize = @screen,
                                pSim = @sim,
                                pRating = @rate,
                                pImage = @pic
                                WHERE proID = @id";
            }


            Image temp = new Bitmap(txtPic.Image);
            MemoryStream ms = new MemoryStream();
            temp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            Byte[] BtyArray = ms.ToArray();

            Hashtable ht = new Hashtable();
            ht.Add("@id", editID);
            ht.Add("@name", txtName.Text);
            ht.Add("@brand", Convert.ToInt32(cbBrand.SelectedValue));
            ht.Add("@color", Convert.ToInt32(cbColor.SelectedValue));
            ht.Add("@system", cbSystem.Text);
            ht.Add("@ram", txtRam.Text);
            ht.Add("@storage", txtStorage.Text);
            ht.Add("@fcam", txtfcam.Text);
            ht.Add("@bcam", txtbcam.Text);
            ht.Add("@year", txtyear.Text);
            ht.Add("@battery", txtbettry.Text);
            ht.Add("@cost", Convert.ToDouble(txtcost.Text));
            ht.Add("@sale", Convert.ToDouble(txtprice.Text));
            ht.Add("@screen", txtscreen.Text);
            ht.Add("@sim", cbsim.Text);
            ht.Add("@rate", Convert.ToInt32(txtrating.Value));
            ht.Add("@pic", BtyArray);



            if (MainClass.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Data Saved Successfully");
                MainClass.ClearAll(this);
                editID = 0;
                txtPic.Image = Properties.Resources.mobilePic1;
                txtrating.Value = 0;

            }
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string filPath = ofd.FileName;
                txtPic.Image = new Bitmap(filPath);
            }
        }
    }
}
