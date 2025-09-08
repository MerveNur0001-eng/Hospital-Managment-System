namespace Hospital_System
{
    partial class FrmDoctorLogin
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
            mskID = new MaskedTextBox();
            label3 = new Label();
            btnEnter = new Button();
            lnkSignUp = new LinkLabel();
            txtPassword = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // mskID
            // 
            mskID.Location = new Point(368, 208);
            mskID.Mask = "00000000000";
            mskID.Name = "mskID";
            mskID.Size = new Size(214, 42);
            mskID.TabIndex = 13;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(209, 290);
            label3.Name = "label3";
            label3.Size = new Size(133, 35);
            label3.TabIndex = 12;
            label3.Text = "Password:";
            // 
            // btnEnter
            // 
            btnEnter.Location = new Point(415, 375);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(117, 46);
            btnEnter.TabIndex = 11;
            btnEnter.Text = "Enter";
            btnEnter.UseVisualStyleBackColor = true;
            // 
            // lnkSignUp
            // 
            lnkSignUp.AutoSize = true;
            lnkSignUp.Location = new Point(618, 293);
            lnkSignUp.Name = "lnkSignUp";
            lnkSignUp.Size = new Size(103, 35);
            lnkSignUp.TabIndex = 10;
            lnkSignUp.TabStop = true;
            lnkSignUp.Text = "Sign up";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(368, 290);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(214, 42);
            txtPassword.TabIndex = 9;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(62, 211);
            label2.Name = "label2";
            label2.Size = new Size(280, 35);
            label2.TabIndex = 8;
            label2.Text = "Identification Number:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Script MT Bold", 28F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(237, 80);
            label1.Name = "label1";
            label1.Size = new Size(355, 67);
            label1.TabIndex = 7;
            label1.Text = "Doctor Log In";
            // 
            // FrmDoctorLogin
            // 
            AutoScaleDimensions = new SizeF(15F, 35F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(840, 506);
            Controls.Add(mskID);
            Controls.Add(label3);
            Controls.Add(btnEnter);
            Controls.Add(lnkSignUp);
            Controls.Add(txtPassword);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Corbel", 14F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmDoctorLogin";
            Text = "FrmDoctorLogin";
            Load += FrmDoctorLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MaskedTextBox mskID;
        private Label label3;
        private Button btnEnter;
        private LinkLabel lnkSignUp;
        private TextBox txtPassword;
        private Label label2;
        private Label label1;
    }
}