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

namespace anketa_forma1
{
    public partial class AdminForma : Form
    {
        public AdminForma()
        {
            InitializeComponent();
            this.BackColor = Color.FromArgb(40, 40, 40); // tamna pozadina
            Color strongBlue = Color.FromArgb(0, 200, 255); // jaka plava
            Color lightGray = Color.FromArgb(200, 200, 200); // svijetlo siva

            foreach (Control c in this.Controls)
            {
                if (c is Label lbl)
                {
                    lbl.ForeColor = strongBlue;
                    lbl.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                }

                if (c is Button btn)
                {
                    btn.BackColor = lightGray;
                    btn.ForeColor = strongBlue;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = strongBlue;
                    btn.FlatAppearance.BorderSize = 2;
                    btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                }

                if (c is TextBox tb)
                {
                    tb.BackColor = Color.Gray;
                    tb.ForeColor = Color.Black;
                    tb.Font = new Font("Segoe UI", 12);
                }

                if (c is NumericUpDown nud)
                {
                    nud.BackColor = Color.Gray;
                    nud.ForeColor = Color.Black;
                    nud.Font = new Font("Segoe UI", 12);
                }

                if (c is ComboBox cb)
                {
                    cb.BackColor = Color.Gray;
                    cb.ForeColor = Color.Black;
                    cb.Font = new Font("Segoe UI", 12);
                }

                if (c is RadioButton rb)
                {
                    rb.ForeColor = strongBlue;
                    rb.Font = new Font("Segoe UI", 12);
                }

                if (c is CheckBox ch)
                {
                    ch.ForeColor = strongBlue;
                    ch.Font = new Font("Segoe UI", 12);
                }

                if (c is GroupBox gb)
                {
                    gb.ForeColor = strongBlue;
                    gb.Font = new Font("Segoe UI", 13, FontStyle.Bold);
                }
            }
        }

        private void AdminForma_Load(object sender, EventArgs e)
        {
            string cs = "Data Source=localhost;Initial Catalog=srajfindustries_anketa;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();

                // -----------------------------
                // 1) UČITAVANJE OSOBA U GRID
                // -----------------------------
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT osoba_id, ime + ' ' + prezime AS ImePrezime FROM osoba ORDER BY prezime, ime", conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dvgOsobe.DataSource = dt;

                dvgOsobe.Columns["osoba_id"].Visible = false;
                dvgOsobe.Columns["ImePrezime"].HeaderText = "Ime i prezime";

                // -----------------------------
                // 2) PRIPREMA GRAFA
                // -----------------------------
                chartOcjene.Series.Clear();

                // Dodaj 5 linija (serija)
                chartOcjene.Series.Add("Kvaliteta");
                chartOcjene.Series.Add("Brzina");
                chartOcjene.Series.Add("Ljubaznost");
                chartOcjene.Series.Add("Točnost");
                chartOcjene.Series.Add("Cijena/Kvaliteta");

                // Postavi sve serije kao linije
                foreach (var s in chartOcjene.Series)
                {
                    s.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                    s.BorderWidth = 3;
                }

                // -----------------------------
                // 3) FUNKCIJA ZA PUNJENJE SERIJA
                // -----------------------------
                void NapuniSeriju(string sql, string seriesName)
                {
                    SqlCommand cmd = new SqlCommand(sql, conn);
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        chartOcjene.Series[seriesName].Points.AddXY(
                            dr[0].ToString(),   // ocjena
                            dr[1]               // broj
                        );
                    }

                    dr.Close();
                }

                // -----------------------------
                // 4) POZIV FUNKCIJA ZA SVE OCJENE
                // -----------------------------
                NapuniSeriju("SELECT ocjena_kvaliteta, COUNT(*) FROM anketa GROUP BY ocjena_kvaliteta ORDER BY ocjena_kvaliteta", "Kvaliteta");
                NapuniSeriju("SELECT ocjena_brzina, COUNT(*) FROM anketa GROUP BY ocjena_brzina ORDER BY ocjena_brzina", "Brzina");
                NapuniSeriju("SELECT ocjena_ljubaznost, COUNT(*) FROM anketa GROUP BY ocjena_ljubaznost ORDER BY ocjena_ljubaznost", "Ljubaznost");
                NapuniSeriju("SELECT ocjena_tocnost, COUNT(*) FROM anketa GROUP BY ocjena_tocnost ORDER BY ocjena_tocnost", "Točnost");
                NapuniSeriju("SELECT ocjena_cijena_kvaliteta, COUNT(*) FROM anketa GROUP BY ocjena_cijena_kvaliteta ORDER BY ocjena_cijena_kvaliteta", "Cijena/Kvaliteta");

                // -----------------------------
                // 5) UREĐIVANJE GRAFA (dashboard stil)
                // -----------------------------
                chartOcjene.ChartAreas[0].AxisX.Title = "Ocjena (1-5)";
                chartOcjene.ChartAreas[0].AxisY.Title = "Broj glasova";

                chartOcjene.Legends[0].Title = "Kategorije ocjena";
            }
        }




        private void dgvOsobe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int osobaId = Convert.ToInt32(dvgOsobe.Rows[e.RowIndex].Cells["osoba_id"].Value);

                DetaljiForma df = new DetaljiForma(osobaId);
                df.Show();
            }
        }

        private void dvgOsobe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int osobaId = Convert.ToInt32(dvgOsobe.Rows[e.RowIndex].Cells["osoba_id"].Value);

                DetaljiForma df = new DetaljiForma(osobaId);
                df.Show();
            }
        }

        private void bt_izlaz_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 forma = new Form1();
            forma.Show();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }
    }

}
