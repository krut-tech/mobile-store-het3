using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using mobile_store.Model;

namespace mobile_store.View
{
    public partial class frmUserView : SampleView 
    {
        public frmUserView()
        {
            InitializeComponent();
        }

        private void frmUserView_Load(object sender, EventArgs e)
        {
            LoadData();
            // hide the id column
            dataGridView1.Columns[1].Visible = false;
        }

        private void LoadData()
        {
            string qry = @"select 0 'sr', userID , uName,uPass,uPhone,uEmail  from tblUser where uName like 
                           '%"+txtSearch.Text+"%' ";
            MainClass.LoadData(qry, dataGridView1 );

        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new fmUserAdd());
            LoadData();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);
            MainClass.BlurBackground(new fmUserAdd() {editID = id } );
            LoadData();
        }

    }
}
