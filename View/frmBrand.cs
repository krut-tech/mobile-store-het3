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
    public partial class frmBrand : SampleView
    {
        public frmBrand()
        {
            InitializeComponent();
        }

        private void frmBrand_Load(object sender, EventArgs e)
        {
            LoadData();
            // hide the id column
            dataGridView1.Columns[1].Visible = false;
        }

        private void LoadData()
        {
            string qry = @"select 0 'sr', brandID , bName 'Brand Name' from tblBrand where bName like 
                           '%" + txtSearch.Text + "%' ";
            MainClass.LoadData(qry, dataGridView1);

        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmBrandAdd());
            LoadData();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);
            MainClass.BlurBackground(new frmBrandAdd() { editID = id });
            LoadData();
        }
    }

}
