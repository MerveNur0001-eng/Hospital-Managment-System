namespace Hospital_System
{
    partial class FrmPatientEntry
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
            label2 = new Label();
            txtPassword = new TextBox();
            lnkSignUp = new LinkLabel();
            btnEnter = new Button();
            label3 = new Label();
            mskID = new MaskedTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Script MT Bold", 28F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(201, 41);
            label1.Name = "label1";
            label1.Size = new Size(323, 67);
            label1.TabIndex = 0;
            label1.Text = "Patient Entry";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 172);
            label2.Name = "label2";
            label2.Size = new Size(280, 35);
            label2.TabIndex = 1;
            label2.Text = "Identification Number:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(332, 251);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(214, 42);
            txtPassword.TabIndex = 2;
            // 
            // lnkSignUp
            // 
            lnkSignUp.AutoSize = true;
            lnkSignUp.Location = new Point(582, 254);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(103, 35);
            lnkSignUp.TabIndex = 3;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Sign up";
            lnkSignUp.LinkClicked += lnkSignUp_LinkClicked;
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(379, 336);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(117, 46);
            btnEnter.TabIndex = 4;
            btnEnter.Text = "Enter";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(173, 251);
            label3.Name = "label3";
            label3.Size = new Size(133, 35);
            label3.TabIndex = 5;
            label3.Text = "Password:";
            // 
            // mskID
            // 
            mskID.Location = new Point(332, 169);
            mskID.Mask = "00000000000";
            mskID.Name = "mskID";
            mskID.Size = new Size(214, 42);
            mskID.TabIndex = 6;
            // 
            // FrmPatientEntry
            // 
            AcceptButton = btnEnter;
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.LightGreen;
            ClientSize = new Size(778, 431);
            Controls.Add(mskID);
            Controls.Add(label3);
            Controls.Add(btnEnter);
            Controls.Add(lnkSignUp);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "FrmPatientEntry";
            Text = "FrmPatientEntry";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtPassword;
        private LinkLabel lnkSignUp;
        private Button btnEnter;
        private Label label3;
        private MaskedTextBox mskID;
    }
}