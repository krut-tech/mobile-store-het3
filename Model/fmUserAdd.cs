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
    public partial class fmUserAdd : SampleAdd
    {
        public fmUserAdd()
        {
            InitializeComponent();
        }

        private void fmUserAdd_Load(object sender, EventArgs e)
        {
            // load data for edit
            if (editID >0)
            {
                string qry = "select * from tblUser where userID = "+editID+" ";
               DataTable dt = MainClass.GetData(qry);

                foreach(DataRow row in dt.Rows)
                {
                    txtName.Text = row["uName"].ToString();
                    txtUser.Text = row["uUsername"].ToString();
                    txtPass.Text = row["uPass"].ToString();
                    txtPhone.Text = row["uPhone"].ToString();
                    txtEmail.Text = row["uEmail"].ToString();

                }
            }
        }

        public override void btnSave_Click(object sender, EventArgs e)
        {
            string qry = "";
            if (editID == 0) // save
            {
                qry = "insert into tblUser values (@name,@username,@pass,@phone,@email)";
            }
            else // update
            {
                qry = @"update tblUser set uName=@name,uUsername=@username,uPass=@pass,uPhone=@phone,uEmail=@email where userID = @id ";
            }

            Hashtable ht = new Hashtable();
            ht.Add("@id", editID);
            ht.Add ("@name", txtName.Text);
            ht.Add ("@username", txtUser.Text);
            ht.Add ("@pass", txtPass.Text);
            ht.Add ("@phone", txtPhone.Text);
            ht.Add ("@email", txtEmail.Text);
          
            
            if (MainClass.SQl(qry, ht) > 0)
            {
                MessageBox.Show("Data Saved Successfully");
                MainClass.ClearAll(this);
                editID = 0;
            }
        } 

    }
}
