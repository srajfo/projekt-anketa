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
    public partial class Form_admin : Form
    {

        int brojPokusaja = 3;
        public Form_admin()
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bt_prijava_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=srajfindustries_anketa;Integrated Security=True";
            string korisnik = tB_Korisnicko_Ime.Text;
            string lozinka = tB_Lozinka.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Admin WHERE Ime = @ime AND Lozinka = @lozinka";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ime", korisnik);
                cmd.Parameters.AddWithValue("@lozinka", lozinka);

                int rezultat = (int)cmd.ExecuteScalar();

                if (rezultat == 1)
                {
                    MessageBox.Show("Uspješna prijava!");

                    // Ovdje otvaraš admin formu
                    this.Hide();
                    AdminForma admin = new AdminForma();
                    admin.Show();
                }
                else
                {
                    brojPokusaja--;

                    if (brojPokusaja > 0)
                    {
                        MessageBox.Show("Pogrešno! Preostalo pokušaja: " + brojPokusaja);
                        tB_Korisnicko_Ime.Text = "";
                        tB_Lozinka.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Iskorišteni svi pokušaji! Povratak na početnu formu.");

                        this.Hide();
                        Form1 pocetna = new Form1();
                        pocetna.Show();
                    }
                }
            }
        }

        private void tB_Korisnicko_Ime_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
