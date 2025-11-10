namespace mobile_store.Model
{
    partial class frmBrandAdd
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
            txtName = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(85, 187);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(251, 59);
            txtName.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 161);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 7;
            label2.Text = "Name";
            // 
            // frmBrandAdd
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(693, 567);
            Controls.Add(txtName);
            Controls.Add(label2);
            Name = "frmBrandAdd";
            Text = "frmBrandAdd";
            Load += frmBrandAdd_Load;
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(txtName, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label2;
    }
}