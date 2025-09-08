namespace Hospital_System
{
    partial class FrmDoctorPanel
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
            label1 = new Label();
            txtName = new TextBox();
            cmbBranch = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label6 = new Label();
            txtSurname = new TextBox();
            mskIdentificationNumber = new MaskedTextBox();
            txtPassword = new TextBox();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 60);
            label1.Name = "label1";
            label1.Size = new Size(93, 35);
            label1.TabIndex = 1;
            label1.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(172, 60);
            txtName.Name = "txtName";
            txtName.Size = new Size(325, 42);
            txtName.TabIndex = 1;
            // 
            // cmbBranch
            // 
            cmbBranch.FormattingEnabled = true;
            cmbBranch.Location = new Point(172, 203);
            cmbBranch.Name = "cmbBranch";
            cmbBranch.Size = new Size(325, 43);
            cmbBranch.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 367);
            label2.Name = "label2";
            label2.Size = new Size(133, 35);
            label2.TabIndex = 10;
            label2.Text = "Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 203);
            label3.Name = "label3";
            label3.Size = new Size(104, 35);
            label3.TabIndex = 11;
            label3.Text = "Branch:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 129);
            label4.Name = "label4";
            label4.Size = new Size(127, 35);
            label4.TabIndex = 12;
            label4.Text = "Surname:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(23, 280);
            label6.Name = "label6";
            label6.Size = new Size(280, 35);
            label6.TabIndex = 14;
            label6.Text = "Identification Number:";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(169, 126);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(328, 42);
            txtSurname.TabIndex = 2;
            // 
            // mskIdentificationNumber
            // 
            mskIdentificationNumber.Location = new Point(322, 280);
            mskIdentificationNumber.Mask = "00000000000";
            mskIdentificationNumber.Name = "mskIdentificationNumber";
            mskIdentificationNumber.Size = new Size(175, 42);
            mskIdentificationNumber.TabIndex = 4;
            mskIdentificationNumber.ValidatingType = typeof(int);
            mskIdentificationNumber.MaskInputRejected += mskIdentificationNumber_MaskInputRejected;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(175, 364);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(328, 42);
            txtPassword.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(575, 48);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(1186, 516);
            dataGridView1.TabIndex = 18;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 224, 192);
            btnAdd.Location = new Point(125, 445);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(142, 48);
            btnAdd.TabIndex = 19;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(192, 255, 192);
            btnUpdate.Location = new Point(224, 516);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(142, 48);
            btnUpdate.TabIndex = 20;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += button2_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(255, 224, 192);
            btnDelete.Location = new Point(322, 445);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(142, 48);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // FrmDoctorPanel
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1773, 630);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(txtPassword);
            Controls.Add(mskIdentificationNumber);
            Controls.Add(txtSurname);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cmbBranch);
            Controls.Add(txtName);
            Controls.Add(label1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmDoctorPanel";
            Text = "Doctor Panel";
            Load += FrmDoctorPanel_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtName;
        private ComboBox cmbBranch;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label6;
        private TextBox txtSurname;
        private MaskedTextBox mskIdentificationNumber;
        private TextBox txtPassword;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
    }
}