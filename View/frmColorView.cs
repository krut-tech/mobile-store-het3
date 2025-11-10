using mobile_store.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mobile_store.View
{
    public partial class frmColorView : SampleView
    {
        public frmColorView()
        {
            InitializeComponent();
        }

        private void frmColorView_Load(object sender, EventArgs e)
        {
            LoadData();
            // hide the id column
            dataGridView1.Columns[1].Visible = false;
        }
        private void LoadData()
        {
            string qry = @"select 0 'sr', colorID , cName 'Brand Name' from tblColor where cName like 
                           '%" + txtSearch.Text + "%' ";
            MainClass.LoadData(qry, dataGridView1);

        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmColorAdd());
            LoadData();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);
            MainClass.BlurBackground(new frmColorAdd() { editID = id });
            LoadData();
        }
    }
}
