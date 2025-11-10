using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace mobile_store.Model
{
    public partial class frmBrandAdd : SampleAdd
    {
        public frmBrandAdd()
        {
            InitializeComponent();
        }

        private void frmBrandAdd_Load(object sender, EventArgs e)
        {
            // load data for edit
            if (editID > 0)
            {
                string qry = "select * from tblBrand where brandID = " + editID + " ";
                DataTable dt = MainClass.GetData(qry);

                foreach (DataRow row in dt.Rows)
                {
                    txtName.Text = row["bName"].ToString();
                   
                }
            }
        }

        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (editID == 0) // save
            {
                qry = "insert into tblBrand values (@name)";
            }
            else // update
            {
                qry = @"update tblBrand SET bName  = @name where brandID = @id ";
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
