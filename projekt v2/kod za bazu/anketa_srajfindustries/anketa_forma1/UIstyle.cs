public static class UIStyle
{
    public static void ApplyTheme(Control parent)
    {
        Color cyanBlue = Color.FromArgb(0, 180, 220);
        parent.BackColor = Color.FromArgb(230, 230, 230);

        foreach (Control c in parent.Controls)
        {
            if (c is Label)
            {
                c.ForeColor = cyanBlue;
                c.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            }

            if (c is Button)
            {
                c.BackColor = Color.White;
                c.ForeColor = cyanBlue;
                c.FlatStyle = FlatStyle.Flat;
                ((Button)c).FlatAppearance.BorderColor = cyanBlue;
                ((Button)c).FlatAppearance.BorderSize = 2;
                c.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            }

            if (c is TextBox || c is NumericUpDown || c is ComboBox)
            {
                c.BackColor = Color.White;
                c.ForeColor = cyanBlue;
                c.Font = new Font("Segoe UI", 10);
            }

            if (c is RadioButton || c is CheckBox)
            {
                c.ForeColor = cyanBlue;
                c.Font = new Font("Segoe UI", 10);
            }

            if (c is GroupBox)
            {
                c.ForeColor = cyanBlue;
                c.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            }
        }
    }
}
