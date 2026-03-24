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
    public partial class Form4 : Form
    {
        private SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT TOP 1 CenaPoSatu FROM ParkingConfig ORDER BY Id DESC", con);
            var cena = cmd.ExecuteScalar(); // može biti null
            con.Close();

            if (cena != null)
            {
                txtCena.Text = cena.ToString();
            }
            else
            {
                txtCena.Text = "100"; // default vrednost ako nema u bazi
            }
          
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtCena.Text, out decimal novaCena))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO ParkingConfig (CenaPoSatu) VALUES (@Cena)", con);
                cmd.Parameters.AddWithValue("@Cena", novaCena);
                cmd.ExecuteNonQuery();
                con.Close();
               
                MessageBox.Show("Cena uspešno promenjena!");
            }
            else
            {
                MessageBox.Show("Unesite validan broj!");
            }
            
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
