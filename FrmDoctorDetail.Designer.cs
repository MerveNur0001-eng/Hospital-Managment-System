namespace Hospital_System
{
    partial class FrmDoctorDetail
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
            groupBox1 = new GroupBox();
            LBLNameSurname = new Label();
            label3 = new Label();
            LBLIdentificationNumber = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            RCHcomplaints = new RichTextBox();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox4 = new GroupBox();
            btnExit = new Button();
            btnAnnouncements = new Button();
            btnEdit = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(LBLNameSurname);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(LBLIdentificationNumber);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(26, 26);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(467, 192);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Doctor Detail";
            // 
            // LBLNameSurname
            // 
            LBLNameSurname.AutoSize = true;
            LBLNameSurname.Location = new Point(292, 116);
            LBLNameSurname.Name = "LBLNameSurname";
            LBLNameSurname.Size = new Size(119, 35);
            LBLNameSurname.TabIndex = 7;
            LBLNameSurname.Text = "Null Null";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 116);
            label3.Name = "label3";
            label3.Size = new Size(203, 35);
            label3.TabIndex = 6;
            label3.Text = "Name Surname:";
            // 
            // LBLIdentificationNumber
            // 
            LBLIdentificationNumber.AutoSize = true;
            LBLIdentificationNumber.Location = new Point(292, 55);
            LBLIdentificationNumber.Name = "LBLIdentificationNumber";
            LBLIdentificationNumber.Size = new Size(169, 35);
            LBLIdentificationNumber.TabIndex = 5;
            LBLIdentificationNumber.Text = "00000000000";
            LBLIdentificationNumber.Click += LBLIdentificationNumber_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 55);
            label1.Name = "label1";
            label1.Size = new Size(280, 35);
            label1.TabIndex = 4;
            label1.Text = "Identification Number:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(RCHcomplaints);
            groupBox2.Location = new Point(26, 242);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(467, 337);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Appointment Detail";
            // 
            // RCHcomplaints
            // 
            RCHcomplaints.Location = new Point(11, 41);
            RCHcomplaints.Name = "RCHcomplaints";
            RCHcomplaints.Size = new Size(428, 290);
            RCHcomplaints.TabIndex = 1;
            RCHcomplaints.Text = "";
            RCHcomplaints.Click += RCHcomplaints_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Location = new Point(535, 18);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(653, 752);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Appointment List";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(647, 711);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnExit);
            groupBox4.Controls.Add(btnAnnouncements);
            groupBox4.Controls.Add(btnEdit);
            groupBox4.Location = new Point(38, 576);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(455, 194);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "groupBox4";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(27, 131);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(401, 47);
            btnExit.TabIndex = 3;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // btnAnnouncements
            // 
            btnAnnouncements.Location = new Point(185, 68);
            btnAnnouncements.Name = "btnAnnouncements";
            btnAnnouncements.Size = new Size(264, 49);
            btnAnnouncements.TabIndex = 1;
            btnAnnouncements.Text = "Announcements";
            btnAnnouncements.UseVisualStyleBackColor = true;
            btnAnnouncements.Click += btnAnnouncements_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(27, 68);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(124, 49);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // FrmDoctorDetail
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1200, 782);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmDoctorDetail";
            Text = "Doctor Detail";
            Load += DoctorDetail_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label LBLNameSurname;
        private Label label3;
        private Label LBLIdentificationNumber;
        private Label label1;
        private GroupBox groupBox2;
        private RichTextBox RCHcomplaints;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private GroupBox groupBox4;
        private Button btnExit;
        private Button btnAnnouncements;
        private Button btnEdit;
    }
}