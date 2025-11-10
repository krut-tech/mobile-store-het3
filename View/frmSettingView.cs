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
    public partial class frmSettingView : Sample
    {
        public frmSettingView()
        {
            InitializeComponent();
        }

        private void AddControls(Form f)
        {
            Centerpanel.Controls.Clear();
            f.TopLevel = false;
            //  f.AutoScroll = true;
            Centerpanel.Controls.Add(f);
            // f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            f.Show();
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            AddControls(new frmUserView());
        }

        private void btnBrand_Click(object sender, EventArgs e)
        {
            AddControls(new frmBrand());
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            AddControls(new frmColorView());
        }
    }
}
