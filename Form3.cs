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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
using System.Drawing.Printing;



namespace ParkingProba
{
   

    public partial class Form3 : Form
    {
        string mesto;
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");
        PrintDocument printDoc = new PrintDocument();
        string racunTekst = "";

        public Form3(string m)
        {
            InitializeComponent();
            mesto = m;
            printDoc.PrintPage += new PrintPageEventHandler(PrintPageHandler);

            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Racun", 280, 600);
            printDoc.DefaultPageSettings.Margins = new Margins(10, 10, 10, 10);

        }
       
        private void Form3_Load(object sender, EventArgs e)
        {
            lblMesto.Text = "Parking mesto: " + mesto;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // validacija novih polja
            if (txtIme.Text == "" || txtPrezime.Text == "" || txtJMBG.Text == "" || txtModel.Text == "" || txtGodiste.Text == "" || txtTablice.Text == "")
            {
                MessageBox.Show("Molimo popunite sva polja!");
                return;
            }

            con.Open();
            SqlCommand cmd = new SqlCommand(@"INSERT INTO ParkingZauzeto 
        (Mesto, Ime, Prezime, JMBG, ModelAuta, GodisteVozila, Tablice, VremePocetka) 
        VALUES 
        (@Mesto, @Ime, @Prezime, @JMBG, @ModelAuta, @GodisteVozila, @Tablice, @VremePocetka)", con);

            cmd.Parameters.AddWithValue("@Mesto", mesto);
            cmd.Parameters.AddWithValue("@Ime", txtIme.Text);
            cmd.Parameters.AddWithValue("@Prezime", txtPrezime.Text);
            cmd.Parameters.AddWithValue("@JMBG", txtJMBG.Text);
            cmd.Parameters.AddWithValue("@ModelAuta", txtModel.Text);
            cmd.Parameters.AddWithValue("@GodisteVozila", txtGodiste.Text);
            cmd.Parameters.AddWithValue("@Tablice", txtTablice.Text);
            cmd.Parameters.AddWithValue("@VremePocetka", DateTime.Now);

            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Mesto zauzeto!");
            this.Close();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (txtIme.Text == "" || txtPrezime.Text == "")
            {
                MessageBox.Show("Unesite podatke pre štampe!");
                return;
            }

            racunTekst =
                $"Parking mesto: {mesto}\n" +
                $"Ime: {txtIme.Text}\n" +
                $"Prezime: {txtPrezime.Text}\n" +
                $"JMBG: {txtJMBG.Text}\n" +
                $"Model auta: {txtModel.Text}\n" +
                $"Godište vozila: {txtGodiste.Text}\n" +
                $"Tablice: {txtTablice.Text}\n" +
                $"Datum prijave: {DateTime.Now}\n\n" +
                $"----------------------------------------\n" +
                $"Hvala što koristite Parking servis!";

            PrintPreviewDialog ppd = new PrintPreviewDialog();
            ppd.Document = printDoc;
            ppd.ShowDialog();
        }

        private void PrintPageHandler(object sender, PrintPageEventArgs e)
        {
            Font naslovFont = new Font("Consolas", 12, FontStyle.Bold);
            Font tekstFont = new Font("Consolas", 9);
            float y = 20;

            StringFormat centrirano = new StringFormat();
            centrirano.Alignment = StringAlignment.Center;

            e.Graphics.DrawString("PARKING SERVIS", naslovFont, Brushes.Black, 140, y, centrirano);
            y += 30;
            e.Graphics.DrawString("--------------------------------", tekstFont, Brushes.Black, 10, y);
            y += 20;

            e.Graphics.DrawString(racunTekst, tekstFont, Brushes.Black, 10, y);
            y += 100;

          
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

