namespace godis
{
    partial class frmRegister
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
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtFirstname = new TextBox();
            txtLastname = new TextBox();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            btnSaveRecord = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(12, 12);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(237, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 41);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(237, 23);
            txtPassword.TabIndex = 1;
            // 
            // txtFirstname
            // 
            txtFirstname.Location = new Point(12, 70);
            txtFirstname.Name = "txtFirstname";
            txtFirstname.PlaceholderText = "Firstname";
            txtFirstname.Size = new Size(237, 23);
            txtFirstname.TabIndex = 2;
            // 
            // txtLastname
            // 
            txtLastname.Location = new Point(12, 99);
            txtLastname.Name = "txtLastname";
            txtLastname.PlaceholderText = "Lastname";
            txtLastname.Size = new Size(237, 23);
            txtLastname.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "ACT1E", "BSOA1A", "HM1A" });
            comboBox1.Location = new Point(12, 138);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(237, 23);
            comboBox1.TabIndex = 4;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "ACT", "HM", "BSOA", "ENTREPRENUERSHIP" });
            comboBox2.Location = new Point(12, 167);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(237, 23);
            comboBox2.TabIndex = 5;
            // 
            // btnSaveRecord
            // 
            btnSaveRecord.Font = new Font("Segoe UI", 12F);
            btnSaveRecord.Location = new Point(12, 210);
            btnSaveRecord.Name = "btnSaveRecord";
            btnSaveRecord.Size = new Size(237, 44);
            btnSaveRecord.TabIndex = 6;
            btnSaveRecord.Text = "Save Record";
            btnSaveRecord.UseVisualStyleBackColor = true;
            btnSaveRecord.Click += btnSaveRecord_Click;
            // 
            // frmRegister
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(261, 283);
            Controls.Add(btnSaveRecord);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(txtLastname);
            Controls.Add(txtFirstname);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Name = "frmRegister";
            Text = "frmRegister";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtFirstname;
        private TextBox txtLastname;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button btnSaveRecord;
    }
}