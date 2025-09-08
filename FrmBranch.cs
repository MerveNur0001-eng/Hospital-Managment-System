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
    public partial class FrmBranch : Form
    {
        public FrmBranch()
        {
            InitializeComponent();
        }

        DatabaseConnection bgl = new DatabaseConnection();
        private void FrmBranch_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter("Select * from TLB_Branches", bgl.Connectt());
            da.Fill(dt);
            dataGridView1.DataSource = dt;


        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("insert into TLB_Branches (BranchName) values (@b1)", bgl.Connectt());
            cmd.Parameters.AddWithValue("@b1", txtBranch.Text);
            cmd.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Branch has been added.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int picked = dataGridView1.SelectedCells[0].RowIndex;
            txtId.Text = dataGridView1.Rows[picked].Cells[0].Value.ToString();
            txtBranch.Text = dataGridView1.Rows[picked].Cells[1].Value.ToString();


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            SqlCommand sqlCommand = new SqlCommand("delete from TLB_Branches where BranchId=@b1", bgl.Connectt());
            sqlCommand.Parameters.AddWithValue("@b1", txtId.Text);
            sqlCommand.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Branch has been deleted.");

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("update TLB_Branches set BranchName=@p1 where branchId=@p2", bgl.Connectt());
            cmd.Parameters.AddWithValue("p1", txtBranch.Text);
            cmd.Parameters.AddWithValue("@p2", txtId.Text);
            cmd.ExecuteNonQuery();
            bgl.Connectt().Close();
            MessageBox.Show("Branch has been updated.");
        }
    }
}
