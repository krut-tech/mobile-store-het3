namespace mobile_store.View
{
    partial class frmSettingView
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
            panel1 = new Panel();
            Centerpanel = new Panel();
            btnUser = new Button();
            btnColor = new Button();
            btnBrand = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panel1.BackColor = Color.SkyBlue;
            panel1.Controls.Add(btnBrand);
            panel1.Controls.Add(btnColor);
            panel1.Controls.Add(btnUser);
            panel1.Location = new Point(12, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(266, 587);
            panel1.TabIndex = 0;
            // 
            // Centerpanel
            // 
            Centerpanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Centerpanel.Location = new Point(284, 12);
            Centerpanel.Name = "Centerpanel";
            Centerpanel.Size = new Size(739, 587);
            Centerpanel.TabIndex = 1;
            // 
            // btnUser
            // 
            btnUser.BackColor = Color.DodgerBlue;
            btnUser.BackgroundImageLayout = ImageLayout.Stretch;
            btnUser.FlatStyle = FlatStyle.Flat;
            btnUser.ForeColor = Color.Black;
            btnUser.Location = new Point(24, 42);
            btnUser.Name = "btnUser";
            btnUser.Size = new Size(101, 85);
            btnUser.TabIndex = 1;
            btnUser.Text = "User";
            btnUser.UseVisualStyleBackColor = false;
            btnUser.Click += btnUser_Click;
            // 
            // btnColor
            // 
            btnColor.BackColor = Color.DodgerBlue;
            btnColor.BackgroundImageLayout = ImageLayout.Stretch;
            btnColor.FlatStyle = FlatStyle.Flat;
            btnColor.ForeColor = Color.Black;
            btnColor.Location = new Point(24, 182);
            btnColor.Name = "btnColor";
            btnColor.Size = new Size(101, 85);
            btnColor.TabIndex = 2;
            btnColor.Text = "Color";
            btnColor.UseVisualStyleBackColor = false;
            btnColor.Click += btnColor_Click;
            // 
            // btnBrand
            // 
            btnBrand.BackColor = Color.DodgerBlue;
            btnBrand.BackgroundImageLayout = ImageLayout.Stretch;
            btnBrand.FlatStyle = FlatStyle.Flat;
            btnBrand.ForeColor = Color.Black;
            btnBrand.Location = new Point(148, 42);
            btnBrand.Name = "btnBrand";
            btnBrand.Size = new Size(101, 85);
            btnBrand.TabIndex = 3;
            btnBrand.Text = "Brand";
            btnBrand.UseVisualStyleBackColor = false;
            btnBrand.Click += btnBrand_Click;
            // 
            // frmSettingView
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1035, 611);
            Controls.Add(Centerpanel);
            Controls.Add(panel1);
            Name = "frmSettingView";
            Text = "frmSettingView";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel Centerpanel;
        private Button btnUser;
        private Button btnBrand;
        private Button btnColor;
    }
}