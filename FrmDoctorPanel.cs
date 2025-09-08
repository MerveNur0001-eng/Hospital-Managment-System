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
    public partial class FrmDoctorPanel : Form
    {
        public FrmDoctorPanel()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("Update TBL_DOctors set DoctorName=@d1,DoctorSurname=@d2,DoctorDepartment=@d3,DoctorPassword=@d5 where DoctorTC=@d4", bgl.Connectt());
            sqlCommand.Parameters.AddWithValue("@d1", txtName.Text);
            sqlCommand.Parameters.AddWithValue("@d2", txtSurname.Text);
            sqlCommand.Parameters.AddWithValue("@d3", cmbBranch.Text);
            sqlCommand.Parameters.AddWithValue("@d4", mskIdentificationNumber.Text);
            sqlCommand.Parameters.AddWithValue("@d4", txtPassword.Text);
            sqlCommand.ExecuteNonQuery();
            bgl.Connectt();
            MessageBox.Show("Doctor has been updated.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        DatabaseConnection bgl = new DatabaseConnection();

        private void FrmDoctorPanel_Load(object sender, EventArgs e)
        {
            DataTable dt1 = new DataTable();
            SqlDataAdapter da1 = new SqlDataAdapter("Select * from TBL_Doctors", bgl.Connectt());

            da1.Fill(dt1);
            dataGridView1.DataSource = dt1;

            
            SqlCommand sqlCommand = new SqlCommand("Select BranchName from TLB_Branches", bgl.Connectt());
            SqlDataReader dr2 = sqlCommand.ExecuteReader();
            while (dr2.Read())
            {
                cmbBranch.Items.Add(dr2[0]);

            }
            bgl.Connectt().Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("insert into TBL_Doctors (DoctorName,DoctorSurname,DoctorDepartment,DoctorTC,DoctorPassword) values (@d1,@d2,@d3,@d4,@d5)", bgl.Connectt());
            sqlCommand.Parameters.AddWithValue("@d1", txtName.Text);
            sqlCommand.Parameters.AddWithValue("@d2", txtSurname.Text);
            sqlCommand.Parameters.AddWithValue("@d3", cmbBranch.Text);
            sqlCommand.Parameters.AddWithValue("@d4", mskIdentificationNumber.Text);
            sqlCommand.Parameters.AddWithValue("@d4", txtPassword.Text);
            sqlCommand.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Doctor added.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int secilen = dataGridView1.SelectedCells[0].RowIndex;
            txtName.Text = dataGridView1.Rows[secilen].Cells[1].Value.ToString();
            txtSurname.Text = dataGridView1.Rows[secilen].Cells[2].Value.ToString();
            cmbBranch.Text = dataGridView1.Rows[secilen].Cells[3].Value.ToString();
            mskIdentificationNumber.Text = dataGridView1.Rows[secilen].Cells[4].Value.ToString();
            txtPassword.Text = dataGridView1.Rows[secilen].Cells[5].Value.ToString();
        }

        private void mskIdentificationNumber_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand commandd = new SqlCommand("Delete from TBL_Doctors where DoctorTC=@p1", bgl.Connectt());
            commandd.Parameters.AddWithValue("@p1", mskIdentificationNumber.Text);
            bgl.Connectt().Close();
            MessageBox.Show("Registiration has been deleted.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

        }
    }
}
