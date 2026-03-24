using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace ParkingProba
{
    public partial class FormAdmin : Form
    {
        SqlConnection con = new SqlConnection("Data Source=DESKTOP-FUSGD8B\\SQLEXPRESS;Initial Catalog=ParkingServices;Integrated Security=True;TrustServerCertificate=True");

        public FormAdmin()
        {
            InitializeComponent();
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
            dtpOd.Value = DateTime.Now.AddMonths(-1);
            dtpDo.Value = DateTime.Now;
            UcitajPoslednjuCenu();
            OsveziStatistiku();
        }

        // Promena cene
        private void btnPromeniCenu_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtNovaCena.Text, out decimal novaCena))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO ParkingConfig (CenaPoSatu) VALUES (@Cena)", con);
                cmd.Parameters.AddWithValue("@Cena", novaCena);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show($"Nova cena po satu ({novaCena} din) sačuvana!");
            }
            else
            {
                MessageBox.Show("Unesite validan broj za cenu.");
            }
        }

        // Ucitaj poslednju cenu
        private void UcitajPoslednjuCenu()
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT TOP 1 CenaPoSatu FROM ParkingConfig ORDER BY Id DESC", con);
            var cena = cmd.ExecuteScalar();
            con.Close();
            txtNovaCena.Text = cena?.ToString() ?? "100";
        }

        // Osveži sve grafikone i statistiku
        private void OsveziStatistiku()
        {
            DateTime od = dtpOd.Value.Date;
            DateTime doDatum = dtpDo.Value.Date.AddDays(1).AddSeconds(-1);

            con.Open();
            SqlCommand cmd = new SqlCommand(@"
                SELECT CAST(VremePocetka AS DATE) AS Datum,
                       COUNT(*) AS BrojParkiranja,
                       SUM(UkupanIznos) AS Zarada,
                       AVG(UkupnaMinutaza) AS ProsekMinuta
                FROM ParkingZauzeto
                WHERE VremeZavrsetka IS NOT NULL
                  AND VremePocetka >= @Od AND VremePocetka <= @Do
                GROUP BY CAST(VremePocetka AS DATE)
                ORDER BY Datum ASC", con);
            cmd.Parameters.AddWithValue("@Od", od);
            cmd.Parameters.AddWithValue("@Do", doDatum);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            // Ukupni podaci
            double ukupnaZarada = 0;
            double ukupnoParkiranja = 0;
            double prosecnoVreme = 0;
            int count = 0;

            foreach (DataRow row in dt.Rows)
            {
                if (row["Zarada"] != DBNull.Value) ukupnaZarada += Convert.ToDouble(row["Zarada"]);
                if (row["BrojParkiranja"] != DBNull.Value) ukupnoParkiranja += Convert.ToDouble(row["BrojParkiranja"]);
                if (row["ProsekMinuta"] != DBNull.Value)
                {
                    prosecnoVreme += Convert.ToDouble(row["ProsekMinuta"]);
                    count++;
                }
            }
            lblUkupnaZarada.Text = $"Ukupna zarada: {ukupnaZarada} din";
            lblUkupanBrojParkiranja.Text = $"Ukupno parkiranja: {ukupnoParkiranja}";
            lblProsecnoVreme.Text = count > 0 ? $"Prosečno vreme: {Math.Round(prosecnoVreme / count, 2)} min" : "Prosečno vreme: 0 min";

            // Grafikon Zarada
            chartZarada.Series.Clear();
            chartZarada.ChartAreas.Clear();
            chartZarada.ChartAreas.Add(new ChartArea("CA1"));
            Series s1 = new Series("Zarada");
            s1.ChartType = SeriesChartType.Column;
            s1.XValueType = ChartValueType.Date;
            foreach (DataRow row in dt.Rows)
            {
                DateTime datum = Convert.ToDateTime(row["Datum"]);
                double zarada = row["Zarada"] != DBNull.Value ? Convert.ToDouble(row["Zarada"]) : 0;
                s1.Points.AddXY(datum, zarada);
            }
            chartZarada.Series.Add(s1);
            chartZarada.ChartAreas[0].AxisX.LabelStyle.Format = "dd.MM";
            chartZarada.ChartAreas[0].AxisX.Interval = 1;

            // Grafikon Broj parkiranja
            chartBrojParkiranja.Series.Clear();
            chartBrojParkiranja.ChartAreas.Clear();
            chartBrojParkiranja.ChartAreas.Add(new ChartArea("CA2"));
            Series s2 = new Series("Broj parkiranja");
            s2.ChartType = SeriesChartType.Line;
            s2.XValueType = ChartValueType.Date;
            foreach (DataRow row in dt.Rows)
            {
                DateTime datum = Convert.ToDateTime(row["Datum"]);
                int broj = row["BrojParkiranja"] != DBNull.Value ? Convert.ToInt32(row["BrojParkiranja"]) : 0;
                s2.Points.AddXY(datum, broj);
            }
            chartBrojParkiranja.Series.Add(s2);
            chartBrojParkiranja.ChartAreas[0].AxisX.LabelStyle.Format = "dd.MM";
            chartBrojParkiranja.ChartAreas[0].AxisX.Interval = 1;

            // Grafikon prosečno vreme
            chartProsekVremena.Series.Clear();
            chartProsekVremena.ChartAreas.Clear();
            chartProsekVremena.ChartAreas.Add(new ChartArea("CA3"));
            Series s3 = new Series("Prosečno vreme");
            s3.ChartType = SeriesChartType.Line;
            s3.XValueType = ChartValueType.Date;
            foreach (DataRow row in dt.Rows)
            {
                DateTime datum = Convert.ToDateTime(row["Datum"]);
                double vreme = row["ProsekMinuta"] != DBNull.Value ? Convert.ToDouble(row["ProsekMinuta"]) : 0;
                s3.Points.AddXY(datum, vreme);
            }
            chartProsekVremena.Series.Add(s3);
            chartProsekVremena.ChartAreas[0].AxisX.LabelStyle.Format = "dd.MM";
            chartProsekVremena.ChartAreas[0].AxisX.Interval = 1;
        }

        // Dugme filtriraj
        private void btnFiltriraj_Click(object sender, EventArgs e)
        {
            OsveziStatistiku();
        }

        // Dugme osveži
        private void btnOsvezi_Click(object sender, EventArgs e)
        {
            dtpOd.Value = DateTime.Now.AddMonths(-1);
            dtpDo.Value = DateTime.Now;
            UcitajPoslednjuCenu();
            OsveziStatistiku();
        }

        private void FormAdmin_Load_1(object sender, EventArgs e)
        {
            dtpOd.Value = DateTime.Now.AddMonths(-1);
            dtpDo.Value = DateTime.Now;
            UcitajPoslednjuCenu();
            OsveziStatistiku();
        }

        private void btnOsvezi_Click_1(object sender, EventArgs e)
        {
            dtpOd.Value = DateTime.Now.AddMonths(-1);
            dtpDo.Value = DateTime.Now;
            UcitajPoslednjuCenu();
            OsveziStatistiku();
        }

        private void btnFiltriraj_Click_1(object sender, EventArgs e)
        {
            OsveziStatistiku();
        }

        private void btnPromeniCenu_Click_1(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtNovaCena.Text, out decimal novaCena))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO ParkingConfig (CenaPoSatu) VALUES (@Cena)", con);
                cmd.Parameters.AddWithValue("@Cena", novaCena);
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show($"Nova cena po satu ({novaCena} din) sačuvana!");
            }
            else
            {
                MessageBox.Show("Unesite validan broj za cenu.");
            }
        }

        private void txtNovaCena_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
