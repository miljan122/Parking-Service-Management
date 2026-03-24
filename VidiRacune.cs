using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ParkingProba
{
    public partial class VidiRacune : Form
    {
        SqlConnection con = new SqlConnection(
            "Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True"
        );

        public VidiRacune()
        {
            InitializeComponent();
        }

        private void VidiRacune_Load(object sender, EventArgs e)
        {
            LoadRacuni();

            // 🔹 Dodaj dugme "Vidi račun" ako već ne postoji
            if (!guna2DataGridView1.Columns.Contains("VidiRacun"))
            {
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                btn.HeaderText = "Račun";
                btn.Name = "VidiRacun";
                btn.Text = "Vidi račun";
                btn.UseColumnTextForButtonValue = true;
                btn.Width = 100;
                guna2DataGridView1.Columns.Add(btn);
            }

            guna2DataGridView1.CellContentClick += guna2DataGridView1_CellContentClick;
        }

        private void LoadRacuni()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT 
                    Mesto,
                    Ime,
                    Prezime,
                    JMBG,
                    ModelAuta,
                    GodisteVozila,
                    Tablice,
                    VremePocetka,
                    VremeZavrsetka,
                    UkupnaMinutaza,
                    CenaPoSatu,
                    UkupanIznos
                FROM ParkingZauzeto
                WHERE VremeZavrsetka IS NOT NULL
                ORDER BY VremeZavrsetka DESC", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            guna2DataGridView1.DataSource = dt;
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == guna2DataGridView1.Columns["VidiRacun"].Index && e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];

                string mesto = row.Cells["Mesto"].Value?.ToString() ?? "";
                string ime = row.Cells["Ime"].Value?.ToString() ?? "";
                string prezime = row.Cells["Prezime"].Value?.ToString() ?? "";
                string jmbg = row.Cells["JMBG"].Value?.ToString() ?? "";
                string model = row.Cells["ModelAuta"].Value?.ToString() ?? "";
                string godiste = row.Cells["GodisteVozila"].Value?.ToString() ?? "";
                string tablice = row.Cells["Tablice"].Value?.ToString() ?? "";

                DateTime pocetak = Convert.ToDateTime(row.Cells["VremePocetka"].Value);
                DateTime? kraj = row.Cells["VremeZavrsetka"].Value == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(row.Cells["VremeZavrsetka"].Value);

                int minutaza = row.Cells["UkupnaMinutaza"].Value != DBNull.Value
                    ? Convert.ToInt32(row.Cells["UkupnaMinutaza"].Value)
                    : 0;

                double cenaPoSatu = row.Cells["CenaPoSatu"].Value != DBNull.Value
                    ? Convert.ToDouble(row.Cells["CenaPoSatu"].Value)
                    : 0;

                double ukupno = row.Cells["UkupanIznos"].Value != DBNull.Value
                    ? Convert.ToDouble(row.Cells["UkupanIznos"].Value)
                    : 0;

                // Tekst računa
                string racunTekst =
                    $"********** PARKING SERVIS **********\n\n" +
                    $"Mesto: {mesto}\n" +
                    $"Ime i prezime: {ime} {prezime}\n" +
                    $"JMBG: {jmbg}\n" +
                    $"Model auta: {model}\n" +
                    $"Godište: {godiste}\n" +
                    $"Tablice: {tablice}\n\n" +
                    $"Početak: {pocetak}\n" +
                    $"Završetak: {(kraj.HasValue ? kraj.Value.ToString() : "U toku")}\n" +
                    $"Trajanje: {minutaza} min\n" +
                    $"Cena po satu: {cenaPoSatu} din\n" +
                    $"------------------------------------\n" +
                    $"UKUPNO ZA NAPLATU: {ukupno} din\n" +
                    $"------------------------------------\n" +
                    $"Hvala na korišćenju!\n" +
                    $"************************************";

                GeneratePDF(racunTekst, ime, prezime);
            }
        }

        private void GeneratePDF(string racunTekst, string ime, string prezime)
        {
            try
            {
                string fileName = $"{ime}_{prezime}_Racun_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
                string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName);

                Document doc = new Document(PageSize.A6, 15, 15, 10, 10);
                PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // 🔹 Font i stil
                var naslovFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12, BaseColor.BLACK);
                var tekstFont = FontFactory.GetFont(FontFactory.COURIER, 9, BaseColor.BLACK);

                Paragraph naslov = new Paragraph("PARKING SERVIS\n\n", naslovFont);
                naslov.Alignment = Element.ALIGN_CENTER;
                doc.Add(naslov);

                Paragraph sadrzaj = new Paragraph(racunTekst, tekstFont);
                sadrzaj.Alignment = Element.ALIGN_LEFT;
                doc.Add(sadrzaj);

                doc.Close();

                MessageBox.Show($"Račun sačuvan na Desktop kao:\n{fileName}", "Račun PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Otvori PDF
                System.Diagnostics.Process.Start(filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri kreiranju PDF-a:\n" + ex.Message);
            }
        }
        private void FiltrirajPoDatumu()
        {
            DateTime od = dateTimePicker1.Value.Date;
            DateTime doDatum = dateTimePicker2.Value.Date.AddDays(1).AddSeconds(-1); // kraj dana

            con.Open();
            SqlCommand cmd = new SqlCommand(@"
        SELECT 
            Mesto,
            Ime,
            Prezime,
            JMBG,
            ModelAuta,
            GodisteVozila,
            Tablice,
            VremePocetka,
            VremeZavrsetka,
            UkupnaMinutaza,
            CenaPoSatu,
            UkupanIznos
        FROM ParkingZauzeto
        WHERE VremeZavrsetka IS NOT NULL
        AND VremePocetka >= @Od AND VremePocetka <= @Do
        ORDER BY VremeZavrsetka DESC", con);

            cmd.Parameters.AddWithValue("@Od", od);
            cmd.Parameters.AddWithValue("@Do", doDatum);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            guna2DataGridView1.DataSource = dt;
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            FiltrirajPoDatumu();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now.AddMonths(-1); // default: poslednji mesec
            dateTimePicker2.Value = DateTime.Now;

            LoadRacuni();
        }
    }
}
