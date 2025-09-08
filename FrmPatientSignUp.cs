using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography.Pkcs;



namespace Hospital_System
{
    public partial class FrmPatientSignUp : Form
    {
        public FrmPatientSignUp()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        DatabaseConnection bgl = new DatabaseConnection();
        private void btnSignUp_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("INSERT into TBL_Patients (PatientName, PatinetSurname, PatientTC, PatientPhone, PatientPassword, PatientGender) values(@p1,@p2,@p3,@p4,@p5,@p6)", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", txtName.Text);
            cmd.Parameters.AddWithValue("@p2", txtSurname.Text);
            cmd.Parameters.AddWithValue("@p3", mskIdentificationNumber.Text);
            cmd.Parameters.AddWithValue("@p4", mskPhone.Text);
            cmd.Parameters.AddWithValue("@p5", txtPassword.Text);
            cmd.Parameters.AddWithValue("@p6", cmbGender.Text);
            cmd.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Your registration has been completed.","Information",MessageBoxButtons.OK,MessageBoxIcon.Information);

        }
    }
}
