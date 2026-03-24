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

namespace ParkingProba
{
    public partial class VidiCenu : Form
    {
        public VidiCenu()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");
        private void LoadData()
        {
            SqlCommand cmd5 = new SqlCommand("Select * from ParkingConfig ", con);
            SqlDataAdapter sda = new SqlDataAdapter(cmd5);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            guna2DataGridView1.DataSource = dt;
        }

        private void VidiCenu_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void guna2CirclePictureBox1_Click(object sender, EventArgs e)
        {
            MainClass.BlurBackground(new Form4());
            LoadData();
        }
    }
}
