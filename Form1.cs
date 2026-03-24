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

namespace ParkingProba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Insert into ParkingMesto (Mesto) Values (@Mesto)",con);
            cmd.Parameters.AddWithValue("@Mesto",guna2TextBox1.Text);
            con.Open();
            cmd.ExecuteNonQuery();
            MessageBox.Show("Uspesno ste registrovali parking mesto!");
            con.Close();
        
        }

      

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 f2 = new Form2();
            f2.ShowDialog();

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form4 f4 = new Form4();
            f4.ShowDialog();
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
