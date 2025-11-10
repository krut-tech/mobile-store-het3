namespace mobile_store.Model
{
    partial class frmColorAdd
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
            txtName.Location = new Point(74, 211);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(251, 59);
            txtName.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(74, 185);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 9;
            label2.Text = "Name";
            // 
            // frmColorAdd
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1137, 638);
            Controls.Add(txtName);
            Controls.Add(label2);
            Name = "frmColorAdd";
            Text = "frmColorAdd";
            Load += frmColorAdd_Load;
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