using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace anketa_forma1
{
    public partial class Form2 : Form
    {
        private int osobaId;

        public Form2(int osobaId)
        {
            InitializeComponent();
            this.osobaId = osobaId;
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
                if(c is GroupBox gbox)
                {
                    gbox.ForeColor = strongBlue;
                    gbox.BackColor = Color.Gray;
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

        private void bt_submit_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=srajfindustries_anketa;Integrated Security=True";

            if (!rB_privola_podatci.Checked)
            {
                MessageBox.Show("Morate dati privolu za obradu podataka kako biste nastavili.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                INSERT INTO anketa 
                (osoba_id, ocjena_kvaliteta, ocjena_brzina, ocjena_ljubaznost, ocjena_tocnost, ocjena_cijena_kvaliteta,
                 ponovna_uporaba, preporuka_drugima, komentar_pozitivno, komentar_poboljsanje, privola_obrada_podataka) 
                VALUES 
                (@osoba_id, @ocjena_kvaliteta, @ocjena_brzina, @ocjena_ljubaznost, @ocjena_tocnost, @ocjena_cijena_kvaliteta,
                 @ponovna_uporaba, @preporuka_drugima, @komentar_pozitivno, @komentar_poboljsanje, @privola_obrada_podataka)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@osoba_id", osobaId);
                    cmd.Parameters.AddWithValue("@ocjena_kvaliteta", nUD_kvaliteta_usluge.Value);
                    cmd.Parameters.AddWithValue("@ocjena_brzina", nUD_brzina_usluge.Value);
                    cmd.Parameters.AddWithValue("@ocjena_ljubaznost", nUD_ljubaznst_radnika.Value);
                    cmd.Parameters.AddWithValue("@ocjena_tocnost", nUD_tocnost_usluge.Value);
                    cmd.Parameters.AddWithValue("@ocjena_cijena_kvaliteta", nUD_omjer_cijene_kvalitete.Value);

                    string ponovnaUporaba = rB_ponovna_upotreba_DA.Checked ? "DA" : "NE";
                    cmd.Parameters.AddWithValue("@ponovna_uporaba", ponovnaUporaba);

                    string preporukaDrugima = rB_preporuka_DA.Checked ? "DA" : "NE";
                    cmd.Parameters.AddWithValue("@preporuka_drugima", preporukaDrugima);

                    cmd.Parameters.AddWithValue("@komentar_pozitivno", tB_pozitivan_komentar.Text.Trim());
                    cmd.Parameters.AddWithValue("@komentar_poboljsanje", tB_komentar_poboljsanja.Text.Trim());

                    cmd.Parameters.AddWithValue("@privola_obrada_podataka", 1);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Anketa uspješno spremljena!");
            this.Close();

        }

        private void nUD_kvaliteta_usluge_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
