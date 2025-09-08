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
    public partial class FrmDoctorEdit : Form
    {
        public FrmDoctorEdit()
        {
            InitializeComponent();
        }
        DatabaseConnection bgl = new DatabaseConnection();
        public string IdNo;
        private void FrmDoctorEdit_Load(object sender, EventArgs e)
        {
            mskIdendificationNumber.Text = IdNo;

            SqlCommand cmd = new SqlCommand("Select * from TBL_Doctors where DoctorTC=@p1", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", mskIdendificationNumber.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                txtName.Text = dr[1].ToString();
                txtSurname.Text = dr[2].ToString();
                comboBox1.Text = dr[3].ToString();
                txtPassword.Text = dr[4].ToString();
            }
            bgl.Connectt().Close();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("update TBL_Doctors set DoctorName=@p1,DoctorSurname=@p2,DoctorBranch=@p3,DoctorTC=@P4,DoctorPassword=@p5", bgl.Connectt());
            sqlCommand.Parameters.AddWithValue("@p1", txtName.Text);
            sqlCommand.Parameters.AddWithValue("@p2", txtSurname.Text);
            sqlCommand.Parameters.AddWithValue("@p3", comboBox1.Text);
            sqlCommand.Parameters.AddWithValue("@p4", txtPassword.Text);
            sqlCommand.Parameters.AddWithValue("@p5", mskIdendificationNumber.Text);
            sqlCommand.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Edited.");
        }
    }
}
