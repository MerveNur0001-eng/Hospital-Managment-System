namespace Hospital_System
{
    partial class EditInformations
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
            btnUpdate = new Button();
            CMBgender = new ComboBox();
            label6 = new Label();
            mskPhoneNumber = new MaskedTextBox();
            label5 = new Label();
            txtSurname = new TextBox();
            label4 = new Label();
            label1 = new Label();
            txtName = new TextBox();
            mskIdendificationNumber = new MaskedTextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Info;
            btnUpdate.Location = new Point(303, 470);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(209, 44);
            btnUpdate.TabIndex = 34;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // CMBgender
            // 
            CMBgender.FormattingEnabled = true;
            CMBgender.Items.AddRange(new object[] { "Woman", "Man" });
            CMBgender.Location = new Point(303, 320);
            CMBgender.Name = "CMBgender";
            CMBgender.Size = new Size(209, 43);
            CMBgender.TabIndex = 33;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(98, 258);
            label6.Name = "label6";
            label6.Size = new Size(199, 35);
            label6.TabIndex = 32;
            label6.Text = "Phone Number:";
            // 
            // mskPhoneNumber
            // 
            mskPhoneNumber.Location = new Point(303, 255);
            mskPhoneNumber.Mask = "(999) 000-0000";
            mskPhoneNumber.Name = "mskPhoneNumber";
            mskPhoneNumber.Size = new Size(209, 42);
            mskPhoneNumber.TabIndex = 31;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(165, 137);
            label5.Name = "label5";
            label5.Size = new Size(127, 35);
            label5.TabIndex = 30;
            label5.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(298, 134);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(214, 42);
            txtSurname.TabIndex = 29;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(159, 390);
            label4.Name = "label4";
            label4.Size = new Size(133, 35);
            label4.TabIndex = 28;
            label4.Text = "Password:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 197);
            label1.Name = "label1";
            label1.Size = new Size(280, 35);
            label1.TabIndex = 27;
            label1.Text = "Identification Number:";
            // 
            // txtName
            // 
            txtName.Location = new Point(298, 73);
            txtName.Name = "txtName";
            txtName.Size = new Size(214, 42);
            txtName.TabIndex = 26;
            // 
            // mskIdendificationNumber
            // 
            mskIdendificationNumber.Location = new Point(298, 194);
            mskIdendificationNumber.Mask = "00000000000";
            mskIdendificationNumber.Name = "mskIdendificationNumber";
            mskIdendificationNumber.Size = new Size(214, 42);
            mskIdendificationNumber.TabIndex = 25;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(184, 328);
            label3.Name = "label3";
            label3.Size = new Size(108, 35);
            label3.TabIndex = 24;
            label3.Text = "Gender:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(303, 387);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(209, 42);
            txtPassword.TabIndex = 23;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(199, 80);
            label2.Name = "label2";
            label2.Size = new Size(93, 35);
            label2.TabIndex = 22;
            label2.Text = "Name:";
            // 
            // EditInformations
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(632, 630);
            Controls.Add(btnUpdate);
            Controls.Add(CMBgender);
            Controls.Add(label6);
            Controls.Add(mskPhoneNumber);
            Controls.Add(label5);
            Controls.Add(txtSurname);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(mskIdendificationNumber);
            Controls.Add(label3);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            ForeColor = Color.Black;
            Margin = new Padding(5, 4, 5, 4);
            Name = "EditInformations";
            Text = "EditInformations";
            Load += EditInformations_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnUpdate;
        private ComboBox CMBgender;
        private Label label6;
        private MaskedTextBox mskPhoneNumber;
        private Label label5;
        private TextBox txtSurname;
        private Label label4;
        private Label label1;
        private TextBox txtName;
        private MaskedTextBox mskIdendificationNumber;
        private Label label3;
        private TextBox txtPassword;
        private Label label2;
    }
}