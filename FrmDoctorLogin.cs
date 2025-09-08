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
    public partial class FrmDoctorLogin : Form
    {
        public FrmDoctorLogin()
        {
            InitializeComponent();
        }
        DatabaseConnection bgl = new DatabaseConnection();
        private void FrmDoctorLogin_Load(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("Select * from TBL_Doctors where DoctorId=@p1 and DoctorPassword=@p2",bgl.Connectt());
            sqlCommand.Parameters.AddWithValue("@p1",mskID.Text);
            sqlCommand.Parameters.AddWithValue("@p2", txtPassword.Text);
            SqlDataReader dr = sqlCommand.ExecuteReader();
            if (dr.Read())
            {
                FrmDoctorDetail fr = new FrmDoctorDetail();
                fr.id = mskID.Text;
                fr.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error invalid id or password.");
            }
        }
    }
}
