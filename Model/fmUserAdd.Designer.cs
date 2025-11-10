namespace mobile_store.Model
{
    partial class fmUserAdd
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
            label2 = new Label();
            txtName = new TextBox();
            txtUser = new TextBox();
            label3 = new Label();
            txtPass = new TextBox();
            label4 = new Label();
            txtEmail = new TextBox();
            label5 = new Label();
            txtPhone = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 157);
            label2.Name = "label2";
            label2.Size = new Size(56, 23);
            label2.TabIndex = 5;
            label2.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(46, 183);
            txtName.Multiline = true;
            txtName.Name = "txtName";
            txtName.Size = new Size(251, 59);
            txtName.TabIndex = 0;
            // 
            // txtUser
            // 
            txtUser.Location = new Point(324, 183);
            txtUser.Multiline = true;
            txtUser.Name = "txtUser";
            txtUser.Size = new Size(251, 59);
            txtUser.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(324, 157);
            label3.Name = "label3";
            label3.Size = new Size(87, 23);
            label3.TabIndex = 6;
            label3.Text = "Username";
            // 
            // txtPass
            // 
            txtPass.Location = new Point(606, 183);
            txtPass.Multiline = true;
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(251, 59);
            txtPass.TabIndex = 2;
            txtPass.UseSystemPasswordChar = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(606, 157);
            label4.Name = "label4";
            label4.Size = new Size(80, 23);
            label4.TabIndex = 7;
            label4.Text = "Password";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(324, 317);
            txtEmail.Multiline = true;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(251, 59);
            txtEmail.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(324, 291);
            label5.Name = "label5";
            label5.Size = new Size(51, 23);
            label5.TabIndex = 9;
            label5.Text = "Email";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(46, 317);
            txtPhone.Multiline = true;
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(251, 59);
            txtPhone.TabIndex = 3;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(46, 291);
            label6.Name = "label6";
            label6.Size = new Size(59, 23);
            label6.TabIndex = 8;
            label6.Text = "Phone";
            // 
            // fmUserAdd
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 708);
            Controls.Add(txtEmail);
            Controls.Add(label5);
            Controls.Add(txtPhone);
            Controls.Add(label6);
            Controls.Add(txtPass);
            Controls.Add(label4);
            Controls.Add(txtUser);
            Controls.Add(label3);
            Controls.Add(txtName);
            Controls.Add(label2);
            Name = "fmUserAdd";
            Text = "fmUserAdd";
            Load += fmUserAdd_Load;
            Controls.SetChildIndex(label2, 0);
            Controls.SetChildIndex(txtName, 0);
            Controls.SetChildIndex(label3, 0);
            Controls.SetChildIndex(txtUser, 0);
            Controls.SetChildIndex(label4, 0);
            Controls.SetChildIndex(txtPass, 0);
            Controls.SetChildIndex(label6, 0);
            Controls.SetChildIndex(txtPhone, 0);
            Controls.SetChildIndex(label5, 0);
            Controls.SetChildIndex(txtEmail, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private TextBox txtName;
        private TextBox txtUser;
        private Label label3;
        private TextBox txtPass;
        private Label label4;
        private TextBox txtEmail;
        private Label label5;
        private TextBox txtPhone;
        private Label label6;
    }
}