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
    public partial class FrmSecretary : Form
    {
        public FrmSecretary()
        {
            InitializeComponent();
        }
        DatabaseConnection bgl = new DatabaseConnection();

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Select * from TLB_Secretary where SecretaryIdentificationNumber=@p1 and SecretaryPassword=@p2", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", mskID.Text);
            cmd.Parameters.AddWithValue("@p2", txtPassword.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                FrmSecretaryDetail detail = new FrmSecretaryDetail();
                detail.Idno = mskID.Text;
                detail.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Error! Invalid Identification Number or Password");
            }
            bgl.Connectt().Close();


        }

        private void FrmSecretary_Load(object sender, EventArgs e)
        {

        }
    }
}
