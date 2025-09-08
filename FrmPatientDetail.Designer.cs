namespace Hospital_System
{
    partial class FrmPatientDetail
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
            cmbBranch = new ComboBox();
            groupBox2 = new GroupBox();
            txtID = new TextBox();
            label2 = new Label();
            LNKedit = new LinkLabel();
            btnMakeAppointment = new Button();
            label7 = new Label();
            rchComplaint = new RichTextBox();
            label6 = new Label();
            cmbDoctors = new ComboBox();
            label5 = new Label();
            groupBox3 = new GroupBox();
            dataGridView1 = new DataGridView();
            groupBox4 = new GroupBox();
            dataGridView2 = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(LBLNameSurname);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(LBLIdentificationNumber);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(35, 35);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(507, 235);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // LBLNameSurname
            // 
            LBLNameSurname.AutoSize = true;
            LBLNameSurname.Location = new Point(218, 128);
            LBLNameSurname.Name = "LBLNameSurname";
            LBLNameSurname.Size = new Size(119, 35);
            LBLNameSurname.TabIndex = 3;
            LBLNameSurname.Text = "Null Null";
            LBLNameSurname.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 128);
            label3.Name = "label3";
            label3.Size = new Size(203, 35);
            label3.TabIndex = 2;
            label3.Text = "Name Surname:";
            // 
            // LBLIdentificationNumber
            // 
            LBLIdentificationNumber.AutoSize = true;
            LBLIdentificationNumber.Location = new Point(295, 71);
            LBLIdentificationNumber.Name = "LBLIdentificationNumber";
            LBLIdentificationNumber.Size = new Size(169, 35);
            LBLIdentificationNumber.TabIndex = 1;
            LBLIdentificationNumber.Text = "00000000000";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 71);
            label1.Name = "label1";
            label1.Size = new Size(280, 35);
            label1.TabIndex = 0;
            label1.Text = "Identification Number:";
            // 
            // cmbBranch
            // 
            cmbBranch.FormattingEnabled = true;
            cmbBranch.Location = new Point(151, 89);
            cmbBranch.Name = "cmbBranch";
            cmbBranch.Size = new Size(182, 43);
            cmbBranch.TabIndex = 1;
            cmbBranch.SelectedIndexChanged += cmbBranch_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtID);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(LNKedit);
            groupBox2.Controls.Add(btnMakeAppointment);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(rchComplaint);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(cmbDoctors);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cmbBranch);
            groupBox2.Location = new Point(49, 276);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(493, 536);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // txtID
            // 
            txtID.Location = new Point(151, 38);
            txtID.Name = "txtID";
            txtID.Size = new Size(182, 42);
            txtID.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 38);
            label2.Name = "label2";
            label2.Size = new Size(48, 35);
            label2.TabIndex = 8;
            label2.Text = "ID:";
            // 
            // LNKedit
            // 
            LNKedit.AutoSize = true;
            LNKedit.Location = new Point(29, 483);
            LNKedit.Name = "LNKedit";
            LNKedit.Size = new Size(62, 35);
            LNKedit.TabIndex = 7;
            LNKedit.TabStop = true;
            LNKedit.Text = "Edit";
            // 
            // btnMakeAppointment
            // 
            btnMakeAppointment.BackColor = Color.FromArgb(0, 192, 192);
            btnMakeAppointment.Font = new Font("Corbel", 10F, FontStyle.Bold, GraphicsUnit.Point);
            btnMakeAppointment.Location = new Point(128, 404);
            btnMakeAppointment.Name = "btnMakeAppointment";
            btnMakeAppointment.Size = new Size(226, 61);
            btnMakeAppointment.TabIndex = 4;
            btnMakeAppointment.Text = "Make an appointment";
            btnMakeAppointment.UseVisualStyleBackColor = false;
            btnMakeAppointment.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 264);
            label7.Name = "label7";
            label7.Size = new Size(145, 35);
            label7.TabIndex = 6;
            label7.Text = "Complaint:";
            // 
            // rchComplaint
            // 
            rchComplaint.Location = new Point(151, 241);
            rchComplaint.Name = "rchComplaint";
            rchComplaint.Size = new Size(182, 144);
            rchComplaint.TabIndex = 5;
            rchComplaint.Text = "";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(29, 163);
            label6.Name = "label6";
            label6.Size = new Size(102, 35);
            label6.TabIndex = 5;
            label6.Text = "Doctor:";
            // 
            // cmbDoctors
            // 
            cmbDoctors.FormattingEnabled = true;
            cmbDoctors.Location = new Point(151, 160);
            cmbDoctors.Name = "cmbDoctors";
            cmbDoctors.Size = new Size(182, 43);
            cmbDoctors.TabIndex = 4;
            cmbDoctors.SelectedIndexChanged += cmbDoctors_SelectedIndexChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(29, 89);
            label5.Name = "label5";
            label5.Size = new Size(104, 35);
            label5.TabIndex = 3;
            label5.Text = "Branch:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView1);
            groupBox3.Location = new Point(564, 47);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(766, 364);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Appointment History";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(3, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.RowTemplate.Height = 33;
            dataGridView1.Size = new Size(760, 323);
            dataGridView1.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dataGridView2);
            groupBox4.Location = new Point(564, 436);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(766, 325);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Active Appointments";
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Dock = DockStyle.Fill;
            dataGridView2.Location = new Point(3, 38);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.RowTemplate.Height = 33;
            dataGridView2.Size = new Size(760, 284);
            dataGridView2.TabIndex = 0;
            dataGridView2.CellClick += dataGridView2_CellClick;
            // 
            // FrmPatientDetail
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 192, 255);
            ClientSize = new Size(1375, 814);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPatientDetail";
            Text = "Patient Detail";
            Load += FrmPatientDetail_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label LBLNameSurname;
        private Label label3;
        private Label LBLIdentificationNumber;
        private Label label1;
        private ComboBox cmbBranch;
        private GroupBox groupBox2;
        private Label label7;
        private RichTextBox rchComplaint;
        private Label label6;
        private ComboBox cmbDoctors;
        private Label label5;
        private Button btnMakeAppointment;
        private GroupBox groupBox3;
        private DataGridView dataGridView1;
        private GroupBox groupBox4;
        private DataGridView dataGridView2;
        private LinkLabel LNKedit;
        private Label label2;
        private TextBox txtID;
    }
}