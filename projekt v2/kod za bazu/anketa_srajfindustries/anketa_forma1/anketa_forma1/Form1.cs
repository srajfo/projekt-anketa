using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
namespace anketa_forma1
{
    public partial class Form1 : Form
    {
        public Form1()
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
        private void MakeRounded(Button btn)
        {
            int radius = 20;
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(btn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(btn.Width - radius, btn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, btn.Height - radius, radius, radius, 90, 90);
            path.CloseAllFigures();
            btn.Region = new Region(path);
        }







        int adminClickCount = 0;

        private void bt_submit_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=localhost;Initial Catalog=srajfindustries_anketa;Integrated Security=True";

            // Validacija spola
            string spolTekst = cB_spol.SelectedItem?.ToString();
            string spolKod = null;

            if (spolTekst == "Muško")
                spolKod = "M";
            else if (spolTekst == "Žensko")
                spolKod = "Ž";
            else if (spolTekst == "Drugo")
                spolKod = "Drugo";
            else
            {
                MessageBox.Show("Molimo odaberite valjan spol.");
                return;
            }

            int osobaId = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                INSERT INTO osoba 
                (ime, prezime, spol, datum_rodenja, email, grad)
                OUTPUT INSERTED.osoba_id
                VALUES
                (@ime, @prezime, @spol, @datum_rodenja, @email, @grad)";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ime", tB_ime.Text.Trim());
                    cmd.Parameters.AddWithValue("@prezime", tB_prezime.Text.Trim());
                    cmd.Parameters.AddWithValue("@spol", spolKod);
                    cmd.Parameters.AddWithValue("@datum_rodenja", dTP_datum_rodenja.Value.Date);
                    cmd.Parameters.AddWithValue("@email", tB_email.Text.Trim());
                    cmd.Parameters.AddWithValue("@grad", cB_mjesto_usluge.SelectedItem?.ToString());

                    // Dohvati osoba_id
                    osobaId = (int)cmd.ExecuteScalar();
                }
            }

            MessageBox.Show("Podaci uspješno spremljeni!");

            // Otvori Form2 i proslijedi osoba_id
            Form2 drugaForma = new Form2(osobaId);
            drugaForma.Show();
            this.Hide();
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.X > this.Width - 50 && e.Y < 50)
            {
                adminClickCount++;

                if (adminClickCount >= 5)
                {
                    adminClickCount = 0;

                    this.Hide();
                    Form_admin admin = new Form_admin();
                    admin.ShowDialog();
                }
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void tB_ime_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
