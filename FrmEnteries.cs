namespace Hospital_System
{
    public partial class FrmEnteries : Form
    {
        public FrmEnteries()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmPatientEntry fr = new FrmPatientEntry();
            fr.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FrmSecretary fr = new FrmSecretary();
            fr.Show();
            this.Hide();
        }

        private void btnDoctorEnteries_Click(object sender, EventArgs e)
        {
            FrmDoctorLogin fr = new FrmDoctorLogin();
            fr.Show();
            this.Hide();
        }
    }
}