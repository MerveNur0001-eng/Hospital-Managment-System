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

namespace Hospital_System
{
    public partial class FrmPatientEntry : Form
    {
        public FrmPatientEntry()
        {
            InitializeComponent();
        }

        DatabaseConnection bgl = new DatabaseConnection();
        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Select * from TBL_Patients Where PatientTc=@p1 and PatientPassword = @p2", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", mskID.Text);
            cmd.Parameters.AddWithValue("@p2",txtPassword.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                FrmPatientDetail fr = new FrmPatientDetail();
                fr.Id = mskID.Text;

                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error invalid Identification Number or Password");
            }
            bgl.Connectt().Close();
        }

        private void lnkSignUp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmPatientSignUp fr = new FrmPatientSignUp();
            fr.Show();

        }
    }
}
