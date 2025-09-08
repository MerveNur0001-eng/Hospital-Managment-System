namespace Hospital_System
{
    partial class FrmDoctorEdit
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
            label5 = new Label();
            txtSurname = new TextBox();
            txtName = new TextBox();
            label2 = new Label();
            label4 = new Label();
            txtPassword = new TextBox();
            label1 = new Label();
            mskIdendificationNumber = new MaskedTextBox();
            comboBox1 = new ComboBox();
            label3 = new Label();
            btnEdit = new Button();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(171, 187);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(127, 35);
            label5.TabIndex = 21;
            label5.Text = "Surname:";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(336, 168);
            txtSurname.Margin = new Padding(4);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(319, 42);
            txtSurname.TabIndex = 20;
            // 
            // txtName
            // 
            txtName.Location = new Point(336, 93);
            txtName.Margin = new Padding(4);
            txtName.Name = "txtName";
            txtName.Size = new Size(319, 42);
            txtName.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(182, 100);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(93, 35);
            label2.TabIndex = 18;
            label2.Text = "Name:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 400);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(133, 35);
            label4.TabIndex = 23;
            label4.Text = "Password:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(336, 393);
            txtPassword.Margin = new Padding(4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(312, 42);
            txtPassword.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(18, 251);
            label1.Name = "label1";
            label1.Size = new Size(280, 35);
            label1.TabIndex = 25;
            label1.Text = "Identification Number:";
            // 
            // mskIdendificationNumber
            // 
            mskIdendificationNumber.Location = new Point(336, 248);
            mskIdendificationNumber.Mask = "00000000000";
            mskIdendificationNumber.Name = "mskIdendificationNumber";
            mskIdendificationNumber.Size = new Size(214, 42);
            mskIdendificationNumber.TabIndex = 24;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(336, 324);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(340, 43);
            comboBox1.TabIndex = 26;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(194, 327);
            label3.Name = "label3";
            label3.Size = new Size(104, 35);
            label3.TabIndex = 27;
            label3.Text = "Branch:";
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(397, 489);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(124, 49);
            btnEdit.TabIndex = 28;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // FrmDoctorEdit
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.Silver;
            ClientSize = new Size(815, 587);
            Controls.Add(btnEdit);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(label1);
            Controls.Add(mskIdendificationNumber);
            Controls.Add(label4);
            Controls.Add(txtPassword);
            Controls.Add(label5);
            Controls.Add(txtSurname);
            Controls.Add(txtName);
            Controls.Add(label2);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmDoctorEdit";
            Text = "Doctor Edit";
            Load += FrmDoctorEdit_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private TextBox txtSurname;
        private TextBox txtName;
        private Label label2;
        private Label label4;
        private TextBox txtPassword;
        private Label label1;
        private MaskedTextBox mskIdendificationNumber;
        private ComboBox comboBox1;
        private Label label3;
        private Button btnEdit;
    }
}