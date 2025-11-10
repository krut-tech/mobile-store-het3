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
using System.IO;



namespace mobile_store.View
{
    public partial class frmProductView : SampleView
    {
        public frmProductView()
        {
            InitializeComponent();
        }

        private void frmProductView_Load(object sender, EventArgs e)
        {

            /*LoadData();
            // hide the id column
            dataGridView1.Columns[1].Visible = false;*/
        }

        /* private void LoadData()
             {
                 string qry = @"SELECT   0  sr, proID, p.pName 'Product Name', p.b.bName  'Brand', p.c.cName  'Color',ram, storage,
                            pPrice FROM tblProduct 
                             INNER JOIN tblColor c ON c.ColorID = p.ColorID
                             INNER JOIN tblBrand b ON b.brandID = p.brandID where pName like 
                                '%" + txtSearch.Text + "%' ";
                 MainClass.LoadData(qry, dataGridView1);

             }*/
        private void LoadData()
        {
            string qry = @"
        SELECT 
            0 AS sr, 
            p.proID, 
            p.pName AS 'Product Name', 
            b.bName AS 'Brand', 
            c.cName AS 'Color', 
            p.ram, 
            p.storage,
            p.pPrice 
        FROM tblProduct p
        INNER JOIN tblColor c ON c.ColorID = p.ColorID
        INNER JOIN tblBrand b ON b.brandID = p.brandID
        WHERE p.pName LIKE '%" + txtSearch.Text + "%'";

            MainClass.LoadData(qry, dataGridView1);
        }

        public override void btnAdd_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new frmProductAdd());
            LoadData();
        }

        public override void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        public override void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[1].Value);
            MainClass.BlurBackground(new frmProductAdd() { editID = id });
            LoadData();
        }
    }
}
