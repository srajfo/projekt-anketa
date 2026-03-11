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

namespace anketa_forma1
{
    public partial class DetaljiForma : Form
    {
        private int osobaId;
        public DetaljiForma(int id)
        {
            InitializeComponent();
            osobaId = id;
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

        private void DetaljiForma_Load(object sender, EventArgs e)
        {
            string cs = "Data Source=localhost;Initial Catalog=srajfindustries_anketa;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(cs))
            {
                conn.Open();

                string query = @"
            SELECT 
                o.osoba_id,
                o.ime,
                o.prezime,
                o.spol,
                o.datum_rodenja,
                o.email,
                o.grad,
                o.datum_unosa,
                a.anketa_id,
                a.ocjena_kvaliteta,
                a.ocjena_brzina,
                a.ocjena_ljubaznost,
                a.ocjena_tocnost,
                a.ocjena_cijena_kvaliteta,
                a.ponovna_uporaba,
                a.preporuka_drugima,
                a.komentar_pozitivno,
                a.komentar_poboljsanje,
                a.privola_obrada_podataka,
                a.datum_ispunjavanja
            FROM osoba o
            LEFT JOIN anketa a ON o.osoba_id = a.osoba_id
            WHERE o.osoba_id = @id;
        ";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", osobaId);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDetalji.DataSource = dt;

                // (Opcionalno) sakrij ID-eve
                dgvDetalji.Columns["osoba_id"].Visible = false;
                dgvDetalji.Columns["anketa_id"].Visible = false;
            }
        }



        private void dgvDetalji_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void bt_back_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
