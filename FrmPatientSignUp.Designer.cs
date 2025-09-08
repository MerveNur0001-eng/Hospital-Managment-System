namespace Hospital_System
{
    partial class FrmPatientSignUp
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
            btnSignUp = new Button();
            txtPassword = new TextBox();
            mskIdentificationNumber = new MaskedTextBox();
            txtSurname = new TextBox();
            label6 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            label1 = new Label();
            mskPhone = new MaskedTextBox();
            label5 = new Label();
            cmbGender = new ComboBox();
            SuspendLayout();
            // 
            // btnSignUp
            // 
            btnSignUp.BackColor = SystemColors.ActiveCaption;
            btnSignUp.Location = new Point(316, 597);
            btnSignUp.Margin = new Padding(4);
            btnSignUp.Name = "btnSignUp";
            btnSignUp.Size = new Size(275, 67);
            btnSignUp.TabIndex = 32;
            btnSignUp.Text = "Sign Up";
            btnSignUp.UseVisualStyleBackColor = false;
            btnSignUp.Click += btnSignUp_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(316, 427);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(275, 42);
            txtPassword.TabIndex = 5;
            // 
            // mskIdentificationNumber
            // 
            mskIdentificationNumber.Location = new Point(320, 269);
            mskIdentificationNumber.Margin = new Padding(4);
            mskIdentificationNumber.Mask = "00000000000";
            mskIdentificationNumber.Name = "mskIdentificationNumber";
            mskIdentificationNumber.Size = new Size(271, 42);
            mskIdentificationNumber.TabIndex = 3;
            mskIdentificationNumber.ValidatingType = typeof(int);
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(316, 165);
            txtSurname.Margin = new Padding(4);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(275, 42);
            txtSurname.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 272);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(280, 35);
            label6.TabIndex = 28;
            label6.Text = "Identification Number:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(159, 165);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(127, 35);
            label4.TabIndex = 27;
            label4.Text = "Surname:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 350);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(199, 35);
            label3.TabIndex = 26;
            label3.Text = "Phone Number:";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(165, 430);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(133, 35);
            label2.TabIndex = 25;
            label2.Text = "Password:";
            // 
            // txtName
            // 
            txtName.Location = new Point(320, 72);
            txtName.Margin = new Padding(4);
            txtName.Name = "txtName";
            txtName.Size = new Size(271, 42);
            txtName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 72);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(93, 35);
            label1.TabIndex = 22;
            label1.Text = "Name:";
            // 
            // mskPhone
            // 
            mskPhone.Location = new Point(320, 347);
            mskPhone.Margin = new Padding(4);
            mskPhone.Mask = "(999) 000-0000";
            mskPhone.Name = "mskPhone";
            mskPhone.Size = new Size(271, 42);
            mskPhone.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(190, 499);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(108, 35);
            label5.TabIndex = 36;
            label5.Text = "Gender:";
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Female", "Male" });
            cmbGender.Location = new Point(316, 499);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(275, 43);
            cmbGender.TabIndex = 6;
            // 
            // FrmPatientSignUp
            // 
            AcceptButton = btnSignUp;
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.Moccasin;
            ClientSize = new Size(695, 713);
            Controls.Add(cmbGender);
            Controls.Add(label5);
            Controls.Add(mskPhone);
            Controls.Add(btnSignUp);
            Controls.Add(txtPassword);
            Controls.Add(mskIdentificationNumber);
            Controls.Add(txtSurname);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtName);
            Controls.Add(label1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPatientSignUp";
            Text = "FrmSignUp";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDelete;
        private Button btnSignUp;
        private TextBox txtPassword;
        private MaskedTextBox mskIdentificationNumber;
        private TextBox txtSurname;
        private Label label6;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox cmbBranch;
        private TextBox txtName;
        private Label label1;
        private MaskedTextBox mskPhone;
        private Label label5;
        private ComboBox cmbGender;
    }
}