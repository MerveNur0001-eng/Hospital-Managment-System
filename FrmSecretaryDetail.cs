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
using System.Windows.Forms.Design.Behavior;

namespace Hospital_System
{
    public partial class FrmSecretaryDetail : Form
    {
        public FrmSecretaryDetail()
        {
            InitializeComponent();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("update ");
        }
        public string Idno;
        DatabaseConnection bgl = new DatabaseConnection();
        private void FrmSecretaryDetail_Load(object sender, EventArgs e)
        {
            lblIdentificationNumber.Text = Idno;
            SqlCommand cmd1 = new SqlCommand("Select SecretaryNameSurname from TLB_Secretary where SecretaryIdentificationNumber=@p1", bgl.Connectt());
            cmd1.Parameters.AddWithValue("@p1", lblIdentificationNumber.Text);
            SqlDataReader d1 = cmd1.ExecuteReader();
            while (d1.Read())
            {
                lblNameSurname.Text = d1[0].ToString();

            }
            bgl.Connectt().Close();

            //branşları data gride aktarma
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from TLB_Branches", bgl.Connectt());
            da.Fill(dt);
            dataGridView1.DataSource = dt;
            //doktorları listeye aktarma
            DataTable dt2 = new DataTable();
            SqlDataAdapter da2 = new SqlDataAdapter("Select (DoctorName+ ' ' +DoctorSurname) as 'Doctors' , DoctorDepartment from TBL_Doctors", bgl.Connectt());
            da2.Fill(dt2);
            dataGridView2.DataSource = dt2;
            //branşı comboboxa aktarma
            SqlCommand cmd2 = new SqlCommand("Select BranchName from TLB_Branches", bgl.Connectt());
            SqlDataReader dr2 = cmd2.ExecuteReader();
            while (dr2.Read())
            {
                cmbBranch.Items.Add(dr2[0].ToString());
            }
            bgl.Connectt().Close();


        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SqlCommand commandsave = new SqlCommand("insert into TLB_Appointments (AppointmentDate,AppointmentTime,AppointmentBranch,AppointmentDoctor) values (@r1,@r2,@r3,@r4", bgl.Connectt());
            commandsave.Parameters.AddWithValue("@r1", mskDate.ToString());
            commandsave.Parameters.AddWithValue("@r2", mskTime.ToString());
            commandsave.Parameters.AddWithValue("@r3", cmbBranch.ToString());
            commandsave.Parameters.AddWithValue("@r4", cmbDoctor.ToString());
            commandsave.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Successful.");

        }

        private void cmbBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbDoctor.Items.Clear();
            SqlCommand command = new SqlCommand("Select DoctorName,DoctorSurname from TBL_Doctors where DoctorBranch=@p1", bgl.Connectt());
            command.Parameters.AddWithValue("@p1", cmbBranch.Text);
            SqlDataReader dr = command.ExecuteReader();
            while (dr.Read())
            {
                cmbDoctor.Items.Add(dr[0] + " " + dr[1]);
            }
            bgl.Connectt().Close();
        }

        private void button1btnAnnouncement_Click(object sender, EventArgs e)
        {
            SqlCommand cmd3 = new SqlCommand("insert into TLB_Announcement (Announcement) values (@d1)", bgl.Connectt());
            cmd3.Parameters.AddWithValue("@d1", rchAnnouncement.Text);
            cmd3.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Announcement created.");
        }

        private void btnDoctorPanel_Click(object sender, EventArgs e)
        {
            FrmDoctorPanel drp = new FrmDoctorPanel();
            drp.Show();


        }

        private void btnBranchPanel_Click(object sender, EventArgs e)
        {
            FrmBranch frb = new FrmBranch();
            frb.Show();

        }

        private void btnAppointmentList_Click(object sender, EventArgs e)
        {
            FrmAppointmentList frb = new FrmAppointmentList();
            frb.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmAnnouncements frb = new FrmAnnouncements();
            frb.Show();
        }
    }
}
