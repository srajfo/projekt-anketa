namespace anketa_forma1
{
    partial class Form_admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tB_Korisnicko_Ime = new System.Windows.Forms.TextBox();
            this.tB_Lozinka = new System.Windows.Forms.TextBox();
            this.bt_prijava = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(96, 107);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(110, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Korisničko ime";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(142, 174);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Lozinka";
            // 
            // tB_Korisnicko_Ime
            // 
            this.tB_Korisnicko_Ime.Location = new System.Drawing.Point(212, 107);
            this.tB_Korisnicko_Ime.Name = "tB_Korisnicko_Ime";
            this.tB_Korisnicko_Ime.Size = new System.Drawing.Size(421, 20);
            this.tB_Korisnicko_Ime.TabIndex = 2;
            this.tB_Korisnicko_Ime.TextChanged += new System.EventHandler(this.tB_Korisnicko_Ime_TextChanged);
            // 
            // tB_Lozinka
            // 
            this.tB_Lozinka.Location = new System.Drawing.Point(212, 176);
            this.tB_Lozinka.Name = "tB_Lozinka";
            this.tB_Lozinka.Size = new System.Drawing.Size(421, 20);
            this.tB_Lozinka.TabIndex = 3;
            this.tB_Lozinka.UseSystemPasswordChar = true;
            // 
            // bt_prijava
            // 
            this.bt_prijava.Location = new System.Drawing.Point(246, 271);
            this.bt_prijava.Name = "bt_prijava";
            this.bt_prijava.Size = new System.Drawing.Size(352, 49);
            this.bt_prijava.TabIndex = 4;
            this.bt_prijava.Text = "prijava";
            this.bt_prijava.UseVisualStyleBackColor = true;
            this.bt_prijava.Click += new System.EventHandler(this.bt_prijava_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(254, 23);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(324, 33);
            this.label3.TabIndex = 5;
            this.label3.Text = "PRIJAVA U ADMIN SUSTAV";
            // 
            // Form_admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 373);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.bt_prijava);
            this.Controls.Add(this.tB_Lozinka);
            this.Controls.Add(this.tB_Korisnicko_Ime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form_admin";
            this.Text = "Form_admin";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tB_Korisnicko_Ime;
        private System.Windows.Forms.TextBox tB_Lozinka;
        private System.Windows.Forms.Button bt_prijava;
        private System.Windows.Forms.Label label3;
    }
}