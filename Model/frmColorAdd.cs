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

namespace mobile_store.Model
{
    public partial class frmColorAdd : SampleAdd
    {
        public frmColorAdd()
        {
            InitializeComponent();
        }

        private void frmColorAdd_Load(object sender, EventArgs e)
        {
            // load data for edit
            if (editID > 0)
            {
                string qry = "select * from tblColor where colorID = " + editID + " ";
                DataTable dt = MainClass.GetData(qry);

                foreach (DataRow row in dt.Rows)
                {
                    txtName.Text = row["cName"].ToString();

                }
            }
        }
        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (editID == 0) // save
            {
                qry = "insert into tblColor values (@name)";
            }
            else // update
            {
                qry = @" UPDATE tblColor set cName = @name WHERE colorID = @id";

            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", editID);
            ht.Add("@name", txtName.Text);


            if (MainClass.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Data Saved Successfully");
                MainClass.ClearAll(this);
                editID = 0;
            }
        }
    }
}
