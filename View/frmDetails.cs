using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheArtOfDevHtmlRenderer.Adapters.Entities;
using System.IO;

namespace mobile_store.View
{
    public partial class frmDetails : Sample
    {
        public frmDetails()
        {
            InitializeComponent();
        }

        public int id = 0;
        private void frmDetails_Load(object sender, EventArgs e)
        {
            if (id > 0)
            {
                string qry = @"select * FROM tblProduct p
                        INNER JOIN tblColor c ON c.ColorID = p.ColorID
                        INNER JOIN tblBrand b ON b.brandID = p.brandID
                        where proID = " + id;

                DataTable dt = MainClass.GetData(qry);

                foreach (DataRow row in dt.Rows)
                {
                    txtName.Text = row["pName"].ToString() + " " + row["storage"].ToString() ;

                    txtram.Text = row["ram"].ToString();
                    txtfcam.Text = row["fCamra"].ToString();
                    txtcam.Text = row["fCamra"].ToString();
                    txtbcam.Text = row["bCamra"].ToString();
                    txtYear.Text = row["modelyear"].ToString();
                    txtbaterry.Text = row["battery"].ToString();
                    txtPrice.Text = row["pPrice"].ToString();
                    txtScreen.Text = row["screenSize"].ToString();
                    txtsim.Text = row["pSim"].ToString();


                    txtRate.Value = Convert.ToInt32(row["pRating"].ToString());

                    byte[] img = (byte[])(row["pImage"]);
                    txtPic.Image = Image.FromStream(new MemoryStream(img));
                }
            }
        }
    }
}
