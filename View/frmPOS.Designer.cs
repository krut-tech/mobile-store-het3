namespace mobile_store.View
{
    partial class frmPOS
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPOS));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            groupbox = new Guna.UI2.WinForms.Guna2GroupBox();
            BrandPanel = new FlowLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            ucProduct2 = new ucProduct();
            guna2GroupBox2 = new Guna.UI2.WinForms.Guna2GroupBox();
            lblMax = new Label();
            lblMin = new Label();
            TrackBar1 = new Guna.UI2.WinForms.Guna2TrackBar();
            TrackBar2 = new Guna.UI2.WinForms.Guna2TrackBar();
            gripup2 = new Guna.UI2.WinForms.Guna2GroupBox();
            RamPanel = new FlowLayoutPanel();
            guna2CheckBox1 = new Guna.UI2.WinForms.Guna2CheckBox();
            guna2CheckBox2 = new Guna.UI2.WinForms.Guna2CheckBox();
            guna2CheckBox4 = new Guna.UI2.WinForms.Guna2CheckBox();
            guna2CheckBox5 = new Guna.UI2.WinForms.Guna2CheckBox();
            guna2CheckBox6 = new Guna.UI2.WinForms.Guna2CheckBox();
            dataGridView1 = new DataGridView();
            dgvSr = new DataGridViewTextBoxColumn();
            dgvid = new DataGridViewTextBoxColumn();
            dgvProID = new DataGridViewTextBoxColumn();
            dgvName = new DataGridViewTextBoxColumn();
            dgvQty = new DataGridViewTextBoxColumn();
            dgvPrice = new DataGridViewTextBoxColumn();
            dgvAmount = new DataGridViewTextBoxColumn();
            dgvCost = new DataGridViewTextBoxColumn();
            txtSearch = new TextBox();
            btnSave = new Button();
            btnClear = new Button();
            txtTotal = new TextBox();
            txtRec = new TextBox();
            txtChange = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtCustomer = new TextBox();
            groupbox.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            guna2GroupBox2.SuspendLayout();
            gripup2.SuspendLayout();
            RamPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupbox
            // 
            groupbox.Controls.Add(BrandPanel);
            groupbox.CustomizableEdges = customizableEdges1;
            groupbox.Font = new Font("Segoe UI", 9F);
            groupbox.ForeColor = Color.FromArgb(125, 137, 149);
            groupbox.Location = new Point(12, 63);
            groupbox.Name = "groupbox";
            groupbox.ShadowDecoration.CustomizableEdges = customizableEdges2;
            groupbox.Size = new Size(228, 190);
            groupbox.TabIndex = 0;
            groupbox.Text = "Brands";
            // 
            // BrandPanel
            // 
            BrandPanel.BackColor = Color.White;
            BrandPanel.FlowDirection = FlowDirection.TopDown;
            BrandPanel.Location = new Point(3, 43);
            BrandPanel.Name = "BrandPanel";
            BrandPanel.Size = new Size(222, 144);
            BrandPanel.TabIndex = 0;
            BrandPanel.Paint += BrandPanel_Paint;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(ucProduct2);
            flowLayoutPanel1.Location = new Point(246, 63);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(498, 606);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // ucProduct2
            // 
            ucProduct2.id = 0;
            ucProduct2.Location = new Point(3, 3);
            ucProduct2.Name = "ucProduct2";
            ucProduct2.PCost = null;
            ucProduct2.pImage = (Image)resources.GetObject("ucProduct2.pImage");
            ucProduct2.PName = " Product Name";
            ucProduct2.pPrice = "192,250";
            ucProduct2.pRating = 0F;
            ucProduct2.Size = new Size(0, 0);
            ucProduct2.TabIndex = 1;
            // 
            // guna2GroupBox2
            // 
            guna2GroupBox2.Controls.Add(lblMax);
            guna2GroupBox2.Controls.Add(lblMin);
            guna2GroupBox2.Controls.Add(TrackBar1);
            guna2GroupBox2.Controls.Add(TrackBar2);
            guna2GroupBox2.CustomizableEdges = customizableEdges3;
            guna2GroupBox2.Font = new Font("Segoe UI", 9F);
            guna2GroupBox2.ForeColor = Color.FromArgb(125, 137, 149);
            guna2GroupBox2.Location = new Point(12, 259);
            guna2GroupBox2.Name = "guna2GroupBox2";
            guna2GroupBox2.ShadowDecoration.CustomizableEdges = customizableEdges4;
            guna2GroupBox2.Size = new Size(228, 190);
            guna2GroupBox2.TabIndex = 0;
            guna2GroupBox2.Text = "Price Range";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(151, 112);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(60, 20);
            lblMax.TabIndex = 1;
            lblMax.Text = "360,000";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(9, 112);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(17, 20);
            lblMin.TabIndex = 1;
            lblMin.Text = "0";
            // 
            // TrackBar1
            // 
            TrackBar1.FillColor = Color.FromArgb(160, 113, 255);
            TrackBar1.Location = new Point(7, 64);
            TrackBar1.Name = "TrackBar1";
            TrackBar1.Size = new Size(107, 29);
            TrackBar1.TabIndex = 0;
            TrackBar1.ThumbColor = Color.FromArgb(160, 113, 255);
            TrackBar1.Scroll += TrackBar1_Scroll;
            // 
            // TrackBar2
            // 
            TrackBar2.FillColor = Color.FromArgb(160, 113, 255);
            TrackBar2.Location = new Point(111, 64);
            TrackBar2.Name = "TrackBar2";
            TrackBar2.Size = new Size(114, 29);
            TrackBar2.TabIndex = 0;
            TrackBar2.ThumbColor = Color.FromArgb(160, 113, 255);
            TrackBar2.Scroll += TrackBar2_Scroll;
            // 
            // gripup2
            // 
            gripup2.Controls.Add(RamPanel);
            gripup2.CustomizableEdges = customizableEdges5;
            gripup2.Font = new Font("Segoe UI", 9F);
            gripup2.ForeColor = Color.FromArgb(125, 137, 149);
            gripup2.Location = new Point(12, 455);
            gripup2.Name = "gripup2";
            gripup2.ShadowDecoration.CustomizableEdges = customizableEdges6;
            gripup2.Size = new Size(228, 214);
            gripup2.TabIndex = 0;
            gripup2.Text = "RAM";
            // 
            // RamPanel
            // 
            RamPanel.BackColor = Color.White;
            RamPanel.Controls.Add(guna2CheckBox1);
            RamPanel.Controls.Add(guna2CheckBox2);
            RamPanel.Controls.Add(guna2CheckBox4);
            RamPanel.Controls.Add(guna2CheckBox5);
            RamPanel.Controls.Add(guna2CheckBox6);
            RamPanel.FlowDirection = FlowDirection.TopDown;
            RamPanel.Location = new Point(3, 43);
            RamPanel.Name = "RamPanel";
            RamPanel.Size = new Size(222, 168);
            RamPanel.TabIndex = 1;
            // 
            // guna2CheckBox1
            // 
            guna2CheckBox1.AutoSize = true;
            guna2CheckBox1.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox1.CheckedState.BorderRadius = 0;
            guna2CheckBox1.CheckedState.BorderThickness = 0;
            guna2CheckBox1.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox1.Location = new Point(3, 3);
            guna2CheckBox1.Name = "guna2CheckBox1";
            guna2CheckBox1.Size = new Size(62, 24);
            guna2CheckBox1.TabIndex = 3;
            guna2CheckBox1.Text = "2 GB";
            guna2CheckBox1.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox1.UncheckedState.BorderRadius = 0;
            guna2CheckBox1.UncheckedState.BorderThickness = 0;
            guna2CheckBox1.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox1.CheckedChanged += guna2CheckBox1_CheckedChanged;
            // 
            // guna2CheckBox2
            // 
            guna2CheckBox2.AutoSize = true;
            guna2CheckBox2.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox2.CheckedState.BorderRadius = 0;
            guna2CheckBox2.CheckedState.BorderThickness = 0;
            guna2CheckBox2.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox2.Location = new Point(3, 33);
            guna2CheckBox2.Name = "guna2CheckBox2";
            guna2CheckBox2.Size = new Size(62, 24);
            guna2CheckBox2.TabIndex = 4;
            guna2CheckBox2.Text = "4 GB";
            guna2CheckBox2.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox2.UncheckedState.BorderRadius = 0;
            guna2CheckBox2.UncheckedState.BorderThickness = 0;
            guna2CheckBox2.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox2.CheckStateChanged += guna2CheckBox1_CheckedChanged;
            // 
            // guna2CheckBox4
            // 
            guna2CheckBox4.AutoSize = true;
            guna2CheckBox4.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox4.CheckedState.BorderRadius = 0;
            guna2CheckBox4.CheckedState.BorderThickness = 0;
            guna2CheckBox4.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox4.Location = new Point(3, 63);
            guna2CheckBox4.Name = "guna2CheckBox4";
            guna2CheckBox4.Size = new Size(62, 24);
            guna2CheckBox4.TabIndex = 5;
            guna2CheckBox4.Text = "6 GB";
            guna2CheckBox4.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox4.UncheckedState.BorderRadius = 0;
            guna2CheckBox4.UncheckedState.BorderThickness = 0;
            guna2CheckBox4.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox4.CheckStateChanged += guna2CheckBox1_CheckedChanged;
            // 
            // guna2CheckBox5
            // 
            guna2CheckBox5.AutoSize = true;
            guna2CheckBox5.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox5.CheckedState.BorderRadius = 0;
            guna2CheckBox5.CheckedState.BorderThickness = 0;
            guna2CheckBox5.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox5.Location = new Point(3, 93);
            guna2CheckBox5.Name = "guna2CheckBox5";
            guna2CheckBox5.Size = new Size(62, 24);
            guna2CheckBox5.TabIndex = 6;
            guna2CheckBox5.Text = "8 GB";
            guna2CheckBox5.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox5.UncheckedState.BorderRadius = 0;
            guna2CheckBox5.UncheckedState.BorderThickness = 0;
            guna2CheckBox5.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox5.CheckStateChanged += guna2CheckBox1_CheckedChanged;
            // 
            // guna2CheckBox6
            // 
            guna2CheckBox6.AutoSize = true;
            guna2CheckBox6.CheckedState.BorderColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox6.CheckedState.BorderRadius = 0;
            guna2CheckBox6.CheckedState.BorderThickness = 0;
            guna2CheckBox6.CheckedState.FillColor = Color.FromArgb(94, 148, 255);
            guna2CheckBox6.Location = new Point(3, 123);
            guna2CheckBox6.Name = "guna2CheckBox6";
            guna2CheckBox6.Size = new Size(70, 24);
            guna2CheckBox6.TabIndex = 7;
            guna2CheckBox6.Text = "16 GB";
            guna2CheckBox6.UncheckedState.BorderColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox6.UncheckedState.BorderRadius = 0;
            guna2CheckBox6.UncheckedState.BorderThickness = 0;
            guna2CheckBox6.UncheckedState.FillColor = Color.FromArgb(125, 137, 149);
            guna2CheckBox6.CheckStateChanged += guna2CheckBox1_CheckedChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            dataGridView1.BackgroundColor = Color.Gainsboro;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { dgvSr, dgvid, dgvProID, dgvName, dgvQty, dgvPrice, dgvAmount, dgvCost });
            dataGridView1.Location = new Point(750, 66);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(361, 464);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            // 
            // dgvSr
            // 
            dgvSr.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dgvSr.FillWeight = 30F;
            dgvSr.HeaderText = "Sr";
            dgvSr.MinimumWidth = 30;
            dgvSr.Name = "dgvSr";
            dgvSr.ReadOnly = true;
            dgvSr.Width = 30;
            // 
            // dgvid
            // 
            dgvid.HeaderText = "ID";
            dgvid.MinimumWidth = 6;
            dgvid.Name = "dgvid";
            dgvid.ReadOnly = true;
            dgvid.Visible = false;
            dgvid.Width = 125;
            // 
            // dgvProID
            // 
            dgvProID.HeaderText = "ProID";
            dgvProID.MinimumWidth = 6;
            dgvProID.Name = "dgvProID";
            dgvProID.ReadOnly = true;
            dgvProID.Visible = false;
            dgvProID.Width = 125;
            // 
            // dgvName
            // 
            dgvName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvName.HeaderText = "Product";
            dgvName.MinimumWidth = 6;
            dgvName.Name = "dgvName";
            dgvName.ReadOnly = true;
            // 
            // dgvQty
            // 
            dgvQty.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dgvQty.FillWeight = 50F;
            dgvQty.HeaderText = "Qty";
            dgvQty.MinimumWidth = 50;
            dgvQty.Name = "dgvQty";
            dgvQty.ReadOnly = true;
            dgvQty.Width = 50;
            // 
            // dgvPrice
            // 
            dgvPrice.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dgvPrice.FillWeight = 70F;
            dgvPrice.HeaderText = "Price";
            dgvPrice.MinimumWidth = 70;
            dgvPrice.Name = "dgvPrice";
            dgvPrice.ReadOnly = true;
            dgvPrice.Width = 70;
            // 
            // dgvAmount
            // 
            dgvAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dgvAmount.FillWeight = 70F;
            dgvAmount.HeaderText = "Amount";
            dgvAmount.MinimumWidth = 70;
            dgvAmount.Name = "dgvAmount";
            dgvAmount.ReadOnly = true;
            dgvAmount.Width = 70;
            // 
            // dgvCost
            // 
            dgvCost.HeaderText = "Cost";
            dgvCost.MinimumWidth = 6;
            dgvCost.Name = "dgvCost";
            dgvCost.ReadOnly = true;
            dgvCost.Visible = false;
            dgvCost.Width = 125;
            // 
            // txtSearch
            // 
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Location = new Point(249, 30);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Hear";
            txtSearch.Size = new Size(294, 30);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.DodgerBlue;
            btnSave.Location = new Point(923, 1);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 41);
            btnSave.TabIndex = 5;
            btnSave.Text = "SAVE";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.BackColor = Color.Crimson;
            btnClear.Location = new Point(1033, 1);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(107, 41);
            btnClear.TabIndex = 4;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // txtTotal
            // 
            txtTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtTotal.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTotal.ForeColor = Color.Gray;
            txtTotal.Location = new Point(978, 536);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(133, 34);
            txtTotal.TabIndex = 3;
            txtTotal.Text = "00";
            txtTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // txtRec
            // 
            txtRec.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtRec.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRec.ForeColor = Color.Gray;
            txtRec.Location = new Point(978, 576);
            txtRec.Name = "txtRec";
            txtRec.Size = new Size(133, 34);
            txtRec.TabIndex = 3;
            txtRec.Text = "00";
            txtRec.TextAlign = HorizontalAlignment.Right;
            txtRec.TextChanged += txtRec_TextChanged;
            // 
            // txtChange
            // 
            txtChange.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            txtChange.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtChange.ForeColor = Color.Gray;
            txtChange.Location = new Point(978, 616);
            txtChange.Name = "txtChange";
            txtChange.Size = new Size(133, 34);
            txtChange.TabIndex = 3;
            txtChange.Text = "00";
            txtChange.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(859, 536);
            label1.Name = "label1";
            label1.Size = new Size(113, 28);
            label1.TabIndex = 6;
            label1.Text = "Grand Total";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(859, 576);
            label2.Name = "label2";
            label2.Size = new Size(89, 28);
            label2.TabIndex = 6;
            label2.Text = "Received";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(859, 616);
            label3.Name = "label3";
            label3.Size = new Size(78, 28);
            label3.TabIndex = 6;
            label3.Text = "Change";
            // 
            // txtCustomer
            // 
            txtCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtCustomer.ForeColor = Color.Gray;
            txtCustomer.Location = new Point(809, 7);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.PlaceholderText = "Customer Name";
            txtCustomer.Size = new Size(108, 30);
            txtCustomer.TabIndex = 3;
            // 
            // frmPOS
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1141, 681);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSave);
            Controls.Add(btnClear);
            Controls.Add(txtChange);
            Controls.Add(txtRec);
            Controls.Add(txtTotal);
            Controls.Add(txtCustomer);
            Controls.Add(txtSearch);
            Controls.Add(dataGridView1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(gripup2);
            Controls.Add(guna2GroupBox2);
            Controls.Add(groupbox);
            Name = "frmPOS";
            Text = "frmPOS";
            Load += frmPOS_Load;
            groupbox.ResumeLayout(false);
            flowLayoutPanel1.ResumeLayout(false);
            guna2GroupBox2.ResumeLayout(false);
            guna2GroupBox2.PerformLayout();
            gripup2.ResumeLayout(false);
            RamPanel.ResumeLayout(false);
            RamPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2GroupBox groupbox;
        private FlowLayoutPanel flowLayoutPanel1;
        private ucProduct ucProduct2;
        private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox2;
        private Guna.UI2.WinForms.Guna2GroupBox gripup2;
        public DataGridView dataGridView1;
        private FlowLayoutPanel BrandPanel;
        private FlowLayoutPanel RamPanel;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox1;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox2;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox4;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox5;
        private Guna.UI2.WinForms.Guna2CheckBox guna2CheckBox6;
        public TextBox txtSearch;
        private Button btnSave;
        private Button btnClear;
        public TextBox txtTotal;
        public TextBox txtRec;
        public TextBox txtChange;
        private Label label1;
        private Label label2;
        private Label label3;
        private Guna.UI2.WinForms.Guna2TrackBar TrackBar1;
        private Guna.UI2.WinForms.Guna2TrackBar TrackBar2;
        private Label lblMax;
        private Label lblMin;
        private DataGridViewTextBoxColumn dgvSr;
        private DataGridViewTextBoxColumn dgvid;
        private DataGridViewTextBoxColumn dgvProID;
        private DataGridViewTextBoxColumn dgvName;
        private DataGridViewTextBoxColumn dgvQty;
        private DataGridViewTextBoxColumn dgvPrice;
        private DataGridViewTextBoxColumn dgvAmount;
        private DataGridViewTextBoxColumn dgvCost;
        public TextBox txtCustomer;
    }
}