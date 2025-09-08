using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hospital_System
{
    public partial class EditInformations : Form
    {
        public EditInformations()
        {
            InitializeComponent();
        }

        public string IdentificationNo;
        DatabaseConnection bgl = new DatabaseConnection();
        private void EditInformations_Load(object sender, EventArgs e)
        {
            mskIdendificationNumber.Text = IdentificationNo;
            SqlCommand command = new SqlCommand("Select * from Patients where PatientTC =@p1", bgl.Connectt());
            command.Parameters.AddWithValue("@p1", mskIdendificationNumber.Text);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                txtName.Text = dr[1].ToString();
                txtSurname.Text = dr[2].ToString();
                mskPhoneNumber.Text = dr[4].ToString();
                txtPassword.Text = dr[5].ToString();
                CMBgender.Text = dr[6].ToString();
            }
            bgl.Connectt().Close();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand command2 = new SqlCommand("update TBL_Patients set PatientName=@p1,PatinetSurname=@p2,PatientPhone=@p3,PatientPassword=@p4,PatientGender=@p5 where PatientTC=@p6", bgl.Connectt());
            command2.Parameters.AddWithValue("@p1", txtName.Text);
            command2.Parameters.AddWithValue("@p2", txtSurname.Text);
            command2.Parameters.AddWithValue("@p3", mskPhoneNumber.Text);
            command2.Parameters.AddWithValue("@p4", txtPassword.Text);
            command2.Parameters.AddWithValue("@p5", CMBgender.Text);
            command2.Parameters.AddWithValue("@p6", mskIdendificationNumber.Text);
            command2.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Your informations have been updated", "Information", MessageBoxButtons.OK);



        }
    }
}
