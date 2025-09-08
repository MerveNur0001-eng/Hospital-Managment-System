namespace Hospital_System
{
    partial class FrmEnteries
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmEnteries));
            btnPatientEnteries = new Button();
            btnDoctorEnteries = new Button();
            btnSecretaryEnteries = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnPatientEnteries
            // 
            btnPatientEnteries.BackgroundImage = (Image)resources.GetObject("btnPatientEnteries.BackgroundImage");
            btnPatientEnteries.BackgroundImageLayout = ImageLayout.Stretch;
            btnPatientEnteries.Location = new Point(52, 198);
            btnPatientEnteries.Name = "btnPatientEnteries";
            btnPatientEnteries.Size = new Size(204, 120);
            btnPatientEnteries.TabIndex = 0;
            btnPatientEnteries.UseVisualStyleBackColor = true;
            btnPatientEnteries.Click += button1_Click;
            // 
            // btnDoctorEnteries
            // 
            btnDoctorEnteries.BackgroundImage = (Image)resources.GetObject("btnDoctorEnteries.BackgroundImage");
            btnDoctorEnteries.BackgroundImageLayout = ImageLayout.Stretch;
            btnDoctorEnteries.Location = new Point(313, 198);
            btnDoctorEnteries.Name = "btnDoctorEnteries";
            btnDoctorEnteries.Size = new Size(192, 120);
            btnDoctorEnteries.TabIndex = 1;
            btnDoctorEnteries.UseVisualStyleBackColor = true;
            btnDoctorEnteries.Click += btnDoctorEnteries_Click;
            // 
            // btnSecretaryEnteries
            // 
            btnSecretaryEnteries.BackgroundImage = (Image)resources.GetObject("btnSecretaryEnteries.BackgroundImage");
            btnSecretaryEnteries.BackgroundImageLayout = ImageLayout.Stretch;
            btnSecretaryEnteries.Location = new Point(569, 198);
            btnSecretaryEnteries.Name = "btnSecretaryEnteries";
            btnSecretaryEnteries.Size = new Size(192, 120);
            btnSecretaryEnteries.TabIndex = 2;
            btnSecretaryEnteries.UseVisualStyleBackColor = true;
            btnSecretaryEnteries.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(111, 344);
            label1.Name = "label1";
            label1.Size = new Size(70, 24);
            label1.TabIndex = 3;
            label1.Text = "Patient";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(375, 344);
            label2.Name = "label2";
            label2.Size = new Size(69, 24);
            label2.TabIndex = 4;
            label2.Text = "Doctor";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(624, 344);
            label3.Name = "label3";
            label3.Size = new Size(93, 24);
            label3.TabIndex = 5;
            label3.Text = "Secretary";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(71, 21);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(655, 135);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Harlow Solid Italic", 18F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point);
            label4.Location = new Point(385, 68);
            label4.Name = "label4";
            label4.Size = new Size(265, 45);
            label4.TabIndex = 7;
            label4.Text = "Merve Hospital";
            // 
            // FrmEnteries
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(880, 432);
            Controls.Add(label4);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnSecretaryEnteries);
            Controls.Add(btnDoctorEnteries);
            Controls.Add(btnPatientEnteries);
            Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Bold, GraphicsUnit.Point);
            MaximizeBox = false;
            Name = "FrmEnteries";
            Text = "Merve Hospital";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPatientEnteries;
        private Button btnDoctorEnteries;
        private Button btnSecretaryEnteries;
        private Label label1;
        private Label label2;
        private Label label3;
        private PictureBox pictureBox1;
        private Label label4;
    }
}