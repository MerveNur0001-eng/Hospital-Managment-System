namespace Hospital_System
{
    partial class FrmSecretaryDetail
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
            lblNameSurname = new Label();
            lblIdentificationNumber = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            button1btnAnnouncement = new Button();
            rchAnnouncement = new RichTextBox();
            groupBox3 = new GroupBox();
            btnSave = new Button();
            checkBox1 = new CheckBox();
            cmbDoctor = new ComboBox();
            mskIdentificationNumber = new MaskedTextBox();
            cmbBranch = new ComboBox();
            mskTime = new MaskedTextBox();
            mskDate = new MaskedTextBox();
            txtID = new TextBox();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            groupBox4 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox5 = new GroupBox();
            dataGridView2 = new DataGridView();
            groupBox6 = new GroupBox();
            btnAppointmentList = new Button();
            btnBranchPanel = new Button();
            btnDoctorPanel = new Button();
            button1 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblNameSurname);
            groupBox1.Controls.Add(lblIdentificationNumber);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(493, 170);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // lblNameSurname
            // 
            lblNameSurname.AutoSize = true;
            lblNameSurname.Location = new Point(293, 94);
            lblNameSurname.Name = "lblNameSurname";
            lblNameSurname.Size = new Size(119, 35);
            lblNameSurname.TabIndex = 3;
            lblNameSurname.Text = "Null Null";
            // 
            // lblIdentificationNumber
            // 
            lblIdentificationNumber.AutoSize = true;
            lblIdentificationNumber.Location = new Point(293, 38);
            lblIdentificationNumber.Name = "lblIdentificationNumber";
            lblIdentificationNumber.Size = new Size(169, 35);
            lblIdentificationNumber.TabIndex = 2;
            lblIdentificationNumber.Text = "00000000000";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(80, 94);
            label2.Name = "label2";
            label2.Size = new Size(203, 35);
            label2.TabIndex = 1;
            label2.Text = "Name Surname:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 38);
            label1.Name = "label1";
            label1.Size = new Size(280, 35);
            label1.TabIndex = 0;
            label1.Text = "Identification Number:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1btnAnnouncement);
            groupBox2.Controls.Add(rchAnnouncement);
            groupBox2.Location = new Point(0, 193);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(490, 441);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Create Announcement";
            // 
            // button1btnAnnouncement
            // 
            button1btnAnnouncement.Location = new Point(9, 382);
            button1btnAnnouncement.Name = "button1btnAnnouncement";
            button1btnAnnouncement.Size = new Size(450, 53);
            button1btnAnnouncement.TabIndex = 3;
            button1btnAnnouncement.Text = "Create";
            button1btnAnnouncement.UseVisualStyleBackColor = true;
            button1btnAnnouncement.Click += button1btnAnnouncement_Click;
            // 
            // rchAnnouncement
            // 
            rchAnnouncement.Location = new Point(9, 41);
            rchAnnouncement.Name = "rchAnnouncement";
            rchAnnouncement.Size = new Size(450, 318);
            rchAnnouncement.TabIndex = 2;
            rchAnnouncement.Text = "";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnSave);
            groupBox3.Controls.Add(checkBox1);
            groupBox3.Controls.Add(cmbDoctor);
            groupBox3.Controls.Add(mskIdentificationNumber);
            groupBox3.Controls.Add(cmbBranch);
            groupBox3.Controls.Add(mskTime);
            groupBox3.Controls.Add(mskDate);
            groupBox3.Controls.Add(txtID);
            groupBox3.Controls.Add(label10);
            groupBox3.Controls.Add(label9);
            groupBox3.Controls.Add(label8);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label5);
            groupBox3.Font = new Font("Corbel", 12F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox3.Location = new Point(530, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(492, 622);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "groupBox3";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(17, 487);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(450, 53);
            btnSave.TabIndex = 14;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(129, 420);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(130, 33);
            checkBox1.TabIndex = 13;
            checkBox1.Text = "Situation";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // cmbDoctor
            // 
            cmbDoctor.FormattingEnabled = true;
            cmbDoctor.Location = new Point(96, 301);
            cmbDoctor.Name = "cmbDoctor";
            cmbDoctor.Size = new Size(182, 37);
            cmbDoctor.TabIndex = 12;
            // 
            // mskIdentificationNumber
            // 
            mskIdentificationNumber.Location = new Point(252, 357);
            mskIdentificationNumber.Mask = "00000000000";
            mskIdentificationNumber.Name = "mskIdentificationNumber";
            mskIdentificationNumber.Size = new Size(171, 37);
            mskIdentificationNumber.TabIndex = 11;
            mskIdentificationNumber.ValidatingType = typeof(int);
            // 
            // cmbBranch
            // 
            cmbBranch.FormattingEnabled = true;
            cmbBranch.Location = new Point(96, 233);
            cmbBranch.Name = "cmbBranch";
            cmbBranch.Size = new Size(182, 37);
            cmbBranch.TabIndex = 10;
            cmbBranch.SelectedIndexChanged += cmbBranch_SelectedIndexChanged;
            // 
            // mskTime
            // 
            mskTime.Location = new Point(96, 162);
            mskTime.Mask = "00:00";
            mskTime.Name = "mskTime";
            mskTime.Size = new Size(150, 37);
            mskTime.TabIndex = 9;
            mskTime.ValidatingType = typeof(DateTime);
            // 
            // mskDate
            // 
            mskDate.Location = new Point(96, 102);
            mskDate.Mask = "00/00/0000";
            mskDate.Name = "mskDate";
            mskDate.Size = new Size(150, 37);
            mskDate.TabIndex = 8;
            mskDate.ValidatingType = typeof(DateTime);
            // 
            // txtID
            // 
            txtID.Location = new Point(96, 48);
            txtID.Name = "txtID";
            txtID.Size = new Size(150, 37);
            txtID.TabIndex = 7;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(8, 360);
            label10.Name = "label10";
            label10.Size = new Size(240, 29);
            label10.TabIndex = 5;
            label10.Text = "Identification Number:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 301);
            label9.Name = "label9";
            label9.Size = new Size(88, 29);
            label9.TabIndex = 4;
            label9.Text = "Doctor:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 236);
            label8.Name = "label8";
            label8.Size = new Size(90, 29);
            label8.TabIndex = 3;
            label8.Text = "Branch:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 165);
            label7.Name = "label7";
            label7.Size = new Size(70, 29);
            label7.TabIndex = 2;
            label7.Text = "Time:";
            label7.Click += label7_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 105);
            label6.Name = "label6";
            label6.Size = new Size(67, 29);
            label6.TabIndex = 1;
            label6.Text = "Date:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(8, 56);
            label5.Name = "label5";
            label5.Size = new Size(41, 29);
            label5.TabIndex = 0;
            label5.Text = "ID:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridView1);
            groupBox4.Location = new Point(1047, 28);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(488, 335);
            groupBox4.TabIndex = 3;
            groupBox4.TabStop = false;
            groupBox4.Text = "Branches";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(482, 294);
            dataGridView1.TabIndex = 0;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(dataGridView2);
            groupBox5.Location = new Point(1050, 369);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(485, 379);
            groupBox5.TabIndex = 1;
            groupBox5.TabStop = false;
            groupBox5.Text = "Doctors";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(3, 38);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.RowTemplate.Height = 33;
            dataGridView2.Size = new Size(479, 338);
            dataGridView2.TabIndex = 0;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(button1);
            groupBox6.Controls.Add(btnAppointmentList);
            groupBox6.Controls.Add(btnBranchPanel);
            groupBox6.Controls.Add(btnDoctorPanel);
            groupBox6.Location = new Point(9, 640);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(960, 167);
            groupBox6.TabIndex = 4;
            groupBox6.TabStop = false;
            groupBox6.Text = "groupBox6";
            // 
            // btnAppointmentList
            // 
            btnAppointmentList.Location = new Point(440, 44);
            btnAppointmentList.Name = "btnAppointmentList";
            btnAppointmentList.Size = new Size(234, 64);
            btnAppointmentList.TabIndex = 2;
            btnAppointmentList.Text = "Appointment List";
            btnAppointmentList.UseVisualStyleBackColor = true;
            btnAppointmentList.Click += btnAppointmentList_Click;
            // 
            // btnBranchPanel
            // 
            btnBranchPanel.Location = new Point(219, 44);
            btnBranchPanel.Name = "btnBranchPanel";
            btnBranchPanel.Size = new Size(184, 64);
            btnBranchPanel.TabIndex = 1;
            btnBranchPanel.Text = "Branch Panel";
            btnBranchPanel.UseVisualStyleBackColor = true;
            btnBranchPanel.Click += btnBranchPanel_Click;
            // 
            // btnDoctorPanel
            // 
            btnDoctorPanel.Location = new Point(6, 41);
            btnDoctorPanel.Name = "btnDoctorPanel";
            btnDoctorPanel.Size = new Size(184, 64);
            btnDoctorPanel.TabIndex = 0;
            btnDoctorPanel.Text = "Doctor Panel";
            btnDoctorPanel.UseVisualStyleBackColor = true;
            btnDoctorPanel.Click += btnDoctorPanel_Click;
            // 
            // button1
            // 
            button1.Location = new Point(704, 41);
            button1.Name = "button1";
            button1.Size = new Size(219, 67);
            button1.TabIndex = 3;
            button1.Text = "Announcement";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // FrmSecretaryDetail
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(1561, 829);
            Controls.Add(groupBox6);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmSecretaryDetail";
            Text = "Secretary Detail";
            Load += FrmSecretaryDetail_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            groupBox6.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblNameSurname;
        private Label lblIdentificationNumber;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private Button button1btnAnnouncement;
        private RichTextBox rchAnnouncement;
        private GroupBox groupBox3;
        private Label label7;
        private Label label6;
        private Label label5;
        private Button btnUpdate;
        private Button btnSave;
        private CheckBox checkBox1;
        private ComboBox cmbDoctor;
        private MaskedTextBox mskIdentificationNumber;
        private ComboBox cmbBranch;
        private MaskedTextBox mskTime;
        private MaskedTextBox mskDate;
        private TextBox txtID;
        private Label label10;
        private Label label9;
        private Label label8;
        private GroupBox groupBox4;
        private DataGridView dataGridView1;
        private GroupBox groupBox5;
        private DataGridView dataGridView2;
        private GroupBox groupBox6;
        private Button btnAppointmentList;
        private Button btnBranchPanel;
        private Button btnDoctorPanel;
        private Button button1;
    }
}