using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingProba
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");
        private void Form2_Load(object sender, EventArgs e)
        {
            flowLayoutPanel1.Controls.Clear(); // očisti sve pre ponovnog učitavanja

            string qry = "SELECT * FROM ParkingMesto";
            SqlCommand cmd = new SqlCommand(qry, con);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                Guna.UI2.WinForms.Guna2Button b = new Guna.UI2.WinForms.Guna2Button();
                b.Width = 130;
                b.Height = 160; // povećaj visinu da stane tekst
                b.Margin = new Padding(10);

                b.FillColor = IsMestoZauzeto(row["Mesto"].ToString()) ? Color.Red : Color.FromArgb(46, 204, 113);

                // tekst
                b.Text = row["Mesto"].ToString();
                b.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                b.TextAlign = HorizontalAlignment.Center;

           
                b.ImageSize = new Size(50, 50);
                b.ImageAlign = HorizontalAlignment.Center;

                // POMERI TEKST ISPOD IKONE
                b.TextOffset = new Point(0, 20); // prilagodi da stane

                b.Click += ParkingButton_Click;

                flowLayoutPanel1.Controls.Add(b);
            }
        }
            private bool IsMestoZauzeto(string mesto)
        {
            bool zauzeto = false;
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ParkingZauzeto WHERE Mesto=@Mesto AND VremeZavrsetka IS NULL", con);
            cmd.Parameters.AddWithValue("@Mesto", mesto);
            int count = (int)cmd.ExecuteScalar();
            if (count > 0)
                zauzeto = true;
            con.Close();
            return zauzeto;
        }

        private void ParkingButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Guna.UI2.WinForms.Guna2Button;
            string mesto = btn.Text;

            con.Open();
            SqlCommand checkCmd = new SqlCommand("SELECT TOP 1 * FROM ParkingZauzeto WHERE Mesto=@Mesto AND VremeZavrsetka IS NULL", con);
            checkCmd.Parameters.AddWithValue("@Mesto", mesto);
            SqlDataReader dr = checkCmd.ExecuteReader();

            if (dr.Read())
            {
                string ime = dr["Ime"].ToString();
                string prezime = dr["Prezime"].ToString();
                string model = dr["ModelAuta"].ToString();
                DateTime pocetak = (DateTime)dr["VremePocetka"];
                dr.Close();
                con.Close();

                DateTime kraj = DateTime.Now;
                TimeSpan trajanje = kraj - pocetak;

                // 🔹 Učitaj dinamičku cenu po satu iz baze
                decimal cenaPoSatu = 100; // default
                con.Open();
                SqlCommand cenaCmd = new SqlCommand("SELECT TOP 1 CenaPoSatu FROM ParkingConfig ORDER BY Id DESC", con);
                var result = cenaCmd.ExecuteScalar();
                if (result != null)
                    cenaPoSatu = Convert.ToDecimal(result);
                con.Close();

                // obračun proporcionalno po minutama
                int ukupnaMinutaza = (int)Math.Round(trajanje.TotalMinutes);
                double ukupno = (trajanje.TotalMinutes / 60.0) * (double)cenaPoSatu;
                ukupno = Math.Round(ukupno, 2);

                string racunTekst =
                    $"*** PARKING SERVIS ***\n" +
                    $"Mesto: {mesto}\n" +
                    $"Ime: {ime} {prezime}\n" +
                    $"Model: {model}\n" +
                    $"--------------------------\n" +
                    $"Početak: {pocetak}\n" +
                    $"Kraj: {kraj}\n" +
                    $"Trajanje: {ukupnaMinutaza} min\n" +
                    $"Cena po satu: {cenaPoSatu} din\n" +
                    $"--------------------------\n" +
                    $"Ukupno: {ukupno} din\n" +
                    $"Hvala na korišćenju!\n" +
                    $"--------------------------";

                DialogResult r = MessageBox.Show(racunTekst + "\n\nŠtampati račun i završiti parkiranje?", "Račun", MessageBoxButtons.YesNo);

                if (r == DialogResult.Yes)
                {
                    con.Open();
                    SqlCommand endCmd = new SqlCommand(@"
                UPDATE ParkingZauzeto 
                SET 
                    VremeZavrsetka=@VremeZavrsetka, 
                    UkupnaMinutaza=@UkupnaMinutaza,
                    CenaPoSatu=@CenaPoSatu,
                    UkupanIznos=@UkupanIznos
                WHERE Mesto=@Mesto AND VremeZavrsetka IS NULL", con);

                    endCmd.Parameters.AddWithValue("@VremeZavrsetka", kraj);
                    endCmd.Parameters.AddWithValue("@UkupnaMinutaza", ukupnaMinutaza);
                    endCmd.Parameters.AddWithValue("@CenaPoSatu", cenaPoSatu);
                    endCmd.Parameters.AddWithValue("@UkupanIznos", ukupno);
                    endCmd.Parameters.AddWithValue("@Mesto", mesto);
                    endCmd.ExecuteNonQuery();
                    con.Close();

                    btn.FillColor = Color.FromArgb(46, 204, 113);

                    PrintReceipt(racunTekst);

                    MessageBox.Show("Račun odštampan. Mesto je sada slobodno!");
                }
            }
            else
            {
                dr.Close();
                con.Close();

                Form3 f3 = new Form3(mesto);
                f3.ShowDialog();
                btn.FillColor = Color.Red;
            }
        }




        // -----------------------------------------
        // 🔹 DODAJ OVU FUNKCIJU ISPOD, UNUTAR KLASE
        // -----------------------------------------
        private void PrintReceipt(string racunTekst)
        {
            PrintDocument printDoc = new PrintDocument();

            // ako koristiš mali POS printer, možeš postaviti ime ovde
            // printDoc.PrinterSettings.PrinterName = "POS-58";

            printDoc.DefaultPageSettings.PaperSize = new PaperSize("Custom", 280, 600); // mali slip
            printDoc.PrintPage += (sender, e) =>
            {
                Font font = new Font("Consolas", 10, FontStyle.Regular);
                e.Graphics.DrawString(racunTekst, font, Brushes.Black, new PointF(10, 10));
            };

            try
            {
                printDoc.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška prilikom štampe: " + ex.Message);
            }
        }
    }
}



    

