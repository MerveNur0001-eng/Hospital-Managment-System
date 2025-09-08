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
    public partial class FrmDoctorDetail : Form
    {
        public FrmDoctorDetail()
        {
            InitializeComponent();
        }
        DatabaseConnection bgl = new DatabaseConnection();
        public string id;
        //doctor ad soyyad çekme
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void LBLIdentificationNumber_Click(object sender, EventArgs e)
        {

        }

        private void FrmDoctorDetail_Load(object sender, EventArgs e)
        {
            LBLIdentificationNumber.Text = id;
            SqlCommand cmd = new SqlCommand("Select DoctorName,DoctorSurname From TBL_DOCTORS where DoctorId=@p1", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", LBLIdentificationNumber.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                LBLNameSurname.Text = dr[0] + " " + dr[10];
            }
            bgl.Connectt().Close();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from TBL_Appointments where AppointmentDoctor='" + LBLNameSurname.Text + "'", bgl.Connectt());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            FrmDoctorEdit fr = new FrmDoctorEdit();
            fr.IdNo = LBLIdentificationNumber.Text;
            fr.Show();
        }

        private void btnAnnouncements_Click(object sender, EventArgs e)
        {
            FrmAnnouncements fr = new FrmAnnouncements();
            fr.Show();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void RCHcomplaints_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int picked = dataGridView1.SelectedCells[0].RowIndex;
            RCHcomplaints.Text = dataGridView1.Rows[picked].Cells[7].Value.ToString();

        }

        private void DoctorDetail_Load(object sender, EventArgs e)
        {

        }
    }
}
