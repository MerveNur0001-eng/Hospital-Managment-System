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
    public partial class FrmPatientDetail : Form
    {
        public FrmPatientDetail()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
        public string Id;
        DatabaseConnection bgl = new DatabaseConnection();
        private void button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update TLB_Appointments set AppointmentSituation=1,PatientIdentificationNumber=@p1,PatientComplain=@p2 where AppointmentId=@p3",bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", LBLIdentificationNumber.Text);
            cmd.Parameters.AddWithValue("@p2", rchComplaint.Text);
            cmd.Parameters.AddWithValue("@p3", txtID.Text);
            cmd.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Successful!", "Information", MessageBoxButtons.OK);
        }

        private void FrmPatientDetail_Load(object sender, EventArgs e)
        {
            LBLIdentificationNumber.Text = Id;
            SqlCommand cmd = new SqlCommand("Select PatientName,PatinetSurname From TBL_PatientS Where PatientTC =@p1", bgl.Connectt());
            cmd.Parameters.AddWithValue("@p1", LBLIdentificationNumber.Text);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                LBLNameSurname.Text = dr[0] + " " + dr[1];
            }
            bgl.Connectt().Close();

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from TLB_Appointments where PatientIdentificationNumber =" + Id, bgl.Connectt());
            da.Fill(dt);
            dataGridView1.DataSource = dt;

            SqlCommand cmd2 = new SqlCommand("Select branchName from TLB_Branches", bgl.Connectt());
            SqlDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                cmbBranch.Items.Add(dr2[0]);
            }
            bgl.Connectt().Close();
        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoctors.Items.Clear();
            SqlCommand cmb3 = new SqlCommand("Select DoctorName, DoctorSurname From TBL_Doctors where DoctorBranch=@p1", bgl.Connectt());
            cmb3.Parameters.AddWithValue("@p1", cmbBranch.Text);
            SqlDataReader dr3 = cmb3.ExecuteReader();
            while (dr3.Read())
            {
                cmbDoctors.Items.Add(dr3[0] + " " + dr3[1]);
            }
        }

        private void cmbDoctors_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from TLB_Appointments where AppointmentBranch'" + cmbBranch.Text + "'" + "and AppointmentDoctor='" + cmbDoctors.Text + "'and AppointmentSituation", bgl.Connectt());
            da.Fill(dt);
            dataGridView2.DataSource = dt;
        }

        private void LNKedt_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            EditInformations fr = new EditInformations();
            fr.IdentificationNo = LBLIdentificationNumber.Text;
            fr.Show();

        }

        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView2.SelectedCells[0].RowIndex;
            txtID.Text = dataGridView2.Rows[secilen].Cells[0].Value.ToString();

        }
    }
}
