namespace anketa_forma1
{
    partial class Form1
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
            this.tB_ime = new System.Windows.Forms.TextBox();
            this.tB_prezime = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.cB_spol = new System.Windows.Forms.ComboBox();
            this.dTP_datum_rodenja = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.tB_email = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cB_mjesto_usluge = new System.Windows.Forms.ComboBox();
            this.bt_submit = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // tB_ime
            // 
            this.tB_ime.Location = new System.Drawing.Point(223, 200);
            this.tB_ime.Name = "tB_ime";
            this.tB_ime.Size = new System.Drawing.Size(188, 20);
            this.tB_ime.TabIndex = 0;
            this.tB_ime.TextChanged += new System.EventHandler(this.tB_ime_TextChanged);
            // 
            // tB_prezime
            // 
            this.tB_prezime.Location = new System.Drawing.Point(223, 254);
            this.tB_prezime.Name = "tB_prezime";
            this.tB_prezime.Size = new System.Drawing.Size(188, 20);
            this.tB_prezime.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(158, 198);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "IME";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(115, 254);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 20);
            this.label2.TabIndex = 7;
            this.label2.Text = "PREZIME";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(145, 305);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 20);
            this.label3.TabIndex = 8;
            this.label3.Text = "SPOL";
            // 
            // cB_spol
            // 
            this.cB_spol.FormattingEnabled = true;
            this.cB_spol.Items.AddRange(new object[] {
            "Muško",
            "Žensko"});
            this.cB_spol.Location = new System.Drawing.Point(223, 305);
            this.cB_spol.Name = "cB_spol";
            this.cB_spol.Size = new System.Drawing.Size(121, 21);
            this.cB_spol.TabIndex = 9;
            // 
            // dTP_datum_rodenja
            // 
            this.dTP_datum_rodenja.Location = new System.Drawing.Point(223, 353);
            this.dTP_datum_rodenja.Name = "dTP_datum_rodenja";
            this.dTP_datum_rodenja.Size = new System.Drawing.Size(200, 20);
            this.dTP_datum_rodenja.TabIndex = 10;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(49, 354);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 20);
            this.label4.TabIndex = 11;
            this.label4.Text = "DATUM ROĐENJA";
            // 
            // tB_email
            // 
            this.tB_email.Location = new System.Drawing.Point(223, 408);
            this.tB_email.Name = "tB_email";
            this.tB_email.Size = new System.Drawing.Size(188, 20);
            this.tB_email.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(138, 408);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 20);
            this.label5.TabIndex = 13;
            this.label5.Text = "EMAIL";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label6.Location = new System.Drawing.Point(60, 458);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(136, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "MJESTO USUGE";
            // 
            // cB_mjesto_usluge
            // 
            this.cB_mjesto_usluge.FormattingEnabled = true;
            this.cB_mjesto_usluge.Items.AddRange(new object[] {
            "Čakovec",
            "Varaždin",
            "Koprivnica",
            "Krapina",
            "Novo Selo Rok"});
            this.cB_mjesto_usluge.Location = new System.Drawing.Point(223, 460);
            this.cB_mjesto_usluge.Name = "cB_mjesto_usluge";
            this.cB_mjesto_usluge.Size = new System.Drawing.Size(121, 21);
            this.cB_mjesto_usluge.TabIndex = 15;
            // 
            // bt_submit
            // 
            this.bt_submit.Location = new System.Drawing.Point(64, 521);
            this.bt_submit.Name = "bt_submit";
            this.bt_submit.Size = new System.Drawing.Size(359, 45);
            this.bt_submit.TabIndex = 16;
            this.bt_submit.Text = "SUBMIT";
            this.bt_submit.UseVisualStyleBackColor = true;
            this.bt_submit.Click += new System.EventHandler(this.bt_submit_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial Narrow", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label7.Location = new System.Drawing.Point(249, 65);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(582, 33);
            this.label7.TabIndex = 17;
            this.label7.Text = "Molimo vas popunite ponuđena polja vašim podatcima";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::anketa_forma1.Properties.Resources.logo_srajfindustries;
            this.pictureBox1.Location = new System.Drawing.Point(524, 155);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(514, 385);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1125, 607);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.bt_submit);
            this.Controls.Add(this.cB_mjesto_usluge);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.tB_email);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dTP_datum_rodenja);
            this.Controls.Add(this.cB_spol);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tB_prezime);
            this.Controls.Add(this.tB_ime);
            this.Name = "Form1";
            this.Text = "Form1";
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tB_ime;
        private System.Windows.Forms.TextBox tB_prezime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cB_spol;
        private System.Windows.Forms.DateTimePicker dTP_datum_rodenja;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tB_email;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cB_mjesto_usluge;
        private System.Windows.Forms.Button bt_submit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

