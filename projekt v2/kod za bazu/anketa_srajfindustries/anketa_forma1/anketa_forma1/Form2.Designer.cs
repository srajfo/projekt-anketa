namespace anketa_forma1
{
    partial class Form2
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
            this.bt_submit = new System.Windows.Forms.Button();
            this.nUD_kvaliteta_usluge = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nUD_brzina_usluge = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.nUD_ljubaznst_radnika = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.nUD_tocnost_usluge = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.nUD_omjer_cijene_kvalitete = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.rB_ponovna_upotreba_DA = new System.Windows.Forms.RadioButton();
            this.rB_ponovna_upotreba_NE = new System.Windows.Forms.RadioButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rB_preporuka_NE = new System.Windows.Forms.RadioButton();
            this.rB_preporuka_DA = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.tB_pozitivan_komentar = new System.Windows.Forms.TextBox();
            this.tB_komentar_poboljsanja = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.rB_privola_podatci = new System.Windows.Forms.RadioButton();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_kvaliteta_usluge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_brzina_usluge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_ljubaznst_radnika)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_tocnost_usluge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_omjer_cijene_kvalitete)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_submit
            // 
            this.bt_submit.Location = new System.Drawing.Point(817, 382);
            this.bt_submit.Name = "bt_submit";
            this.bt_submit.Size = new System.Drawing.Size(275, 180);
            this.bt_submit.TabIndex = 0;
            this.bt_submit.Text = "SUBMIT";
            this.bt_submit.UseVisualStyleBackColor = true;
            this.bt_submit.Click += new System.EventHandler(this.bt_submit_Click);
            // 
            // nUD_kvaliteta_usluge
            // 
            this.nUD_kvaliteta_usluge.Location = new System.Drawing.Point(306, 63);
            this.nUD_kvaliteta_usluge.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nUD_kvaliteta_usluge.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_kvaliteta_usluge.Name = "nUD_kvaliteta_usluge";
            this.nUD_kvaliteta_usluge.Size = new System.Drawing.Size(265, 20);
            this.nUD_kvaliteta_usluge.TabIndex = 1;
            this.nUD_kvaliteta_usluge.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_kvaliteta_usluge.ValueChanged += new System.EventHandler(this.nUD_kvaliteta_usluge_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(122, 63);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "KVALITETA USLUGE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(148, 105);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(141, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "BRZINA USLUGE";
            // 
            // nUD_brzina_usluge
            // 
            this.nUD_brzina_usluge.Location = new System.Drawing.Point(306, 105);
            this.nUD_brzina_usluge.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nUD_brzina_usluge.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_brzina_usluge.Name = "nUD_brzina_usluge";
            this.nUD_brzina_usluge.Size = new System.Drawing.Size(265, 20);
            this.nUD_brzina_usluge.TabIndex = 4;
            this.nUD_brzina_usluge.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label3.Location = new System.Drawing.Point(100, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(189, 20);
            this.label3.TabIndex = 5;
            this.label3.Text = "LJUBAZNOST RADNIKA";
            // 
            // nUD_ljubaznst_radnika
            // 
            this.nUD_ljubaznst_radnika.Location = new System.Drawing.Point(306, 148);
            this.nUD_ljubaznst_radnika.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nUD_ljubaznst_radnika.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_ljubaznst_radnika.Name = "nUD_ljubaznst_radnika";
            this.nUD_ljubaznst_radnika.Size = new System.Drawing.Size(265, 20);
            this.nUD_ljubaznst_radnika.TabIndex = 6;
            this.nUD_ljubaznst_radnika.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label4.Location = new System.Drawing.Point(133, 196);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(156, 20);
            this.label4.TabIndex = 7;
            this.label4.Text = "TOČNOST USLUGE";
            // 
            // nUD_tocnost_usluge
            // 
            this.nUD_tocnost_usluge.Location = new System.Drawing.Point(306, 196);
            this.nUD_tocnost_usluge.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nUD_tocnost_usluge.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_tocnost_usluge.Name = "nUD_tocnost_usluge";
            this.nUD_tocnost_usluge.Size = new System.Drawing.Size(265, 20);
            this.nUD_tocnost_usluge.TabIndex = 8;
            this.nUD_tocnost_usluge.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(66, 241);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(225, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "OMJER CIJENE I KVALITETE";
            // 
            // nUD_omjer_cijene_kvalitete
            // 
            this.nUD_omjer_cijene_kvalitete.Location = new System.Drawing.Point(306, 241);
            this.nUD_omjer_cijene_kvalitete.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.nUD_omjer_cijene_kvalitete.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nUD_omjer_cijene_kvalitete.Name = "nUD_omjer_cijene_kvalitete";
            this.nUD_omjer_cijene_kvalitete.Size = new System.Drawing.Size(265, 20);
            this.nUD_omjer_cijene_kvalitete.TabIndex = 10;
            this.nUD_omjer_cijene_kvalitete.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label6.Location = new System.Drawing.Point(51, 286);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(240, 40);
            this.label6.TabIndex = 11;
            this.label6.Text = "BISTE LI PONOVO \r\nUPOTRIJEBILI NAŠU USLUGU";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // rB_ponovna_upotreba_DA
            // 
            this.rB_ponovna_upotreba_DA.AutoSize = true;
            this.rB_ponovna_upotreba_DA.Location = new System.Drawing.Point(9, 19);
            this.rB_ponovna_upotreba_DA.Name = "rB_ponovna_upotreba_DA";
            this.rB_ponovna_upotreba_DA.Size = new System.Drawing.Size(40, 17);
            this.rB_ponovna_upotreba_DA.TabIndex = 12;
            this.rB_ponovna_upotreba_DA.TabStop = true;
            this.rB_ponovna_upotreba_DA.Text = "DA";
            this.rB_ponovna_upotreba_DA.UseVisualStyleBackColor = true;
            // 
            // rB_ponovna_upotreba_NE
            // 
            this.rB_ponovna_upotreba_NE.AutoSize = true;
            this.rB_ponovna_upotreba_NE.Location = new System.Drawing.Point(55, 19);
            this.rB_ponovna_upotreba_NE.Name = "rB_ponovna_upotreba_NE";
            this.rB_ponovna_upotreba_NE.Size = new System.Drawing.Size(40, 17);
            this.rB_ponovna_upotreba_NE.TabIndex = 13;
            this.rB_ponovna_upotreba_NE.TabStop = true;
            this.rB_ponovna_upotreba_NE.Text = "NE";
            this.rB_ponovna_upotreba_NE.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.rB_ponovna_upotreba_NE);
            this.groupBox1.Controls.Add(this.rB_ponovna_upotreba_DA);
            this.groupBox1.Location = new System.Drawing.Point(306, 280);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(120, 46);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label7.Location = new System.Drawing.Point(65, 351);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(224, 40);
            this.label7.TabIndex = 15;
            this.label7.Text = "BISTE LI NAS PREPORUČILI\r\n DRUGIM KUPCIMA";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox2.Controls.Add(this.rB_preporuka_NE);
            this.groupBox2.Controls.Add(this.rB_preporuka_DA);
            this.groupBox2.Location = new System.Drawing.Point(306, 345);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(120, 46);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            // 
            // rB_preporuka_NE
            // 
            this.rB_preporuka_NE.AutoSize = true;
            this.rB_preporuka_NE.Location = new System.Drawing.Point(55, 19);
            this.rB_preporuka_NE.Name = "rB_preporuka_NE";
            this.rB_preporuka_NE.Size = new System.Drawing.Size(40, 17);
            this.rB_preporuka_NE.TabIndex = 13;
            this.rB_preporuka_NE.TabStop = true;
            this.rB_preporuka_NE.Text = "NE";
            this.rB_preporuka_NE.UseVisualStyleBackColor = true;
            // 
            // rB_preporuka_DA
            // 
            this.rB_preporuka_DA.AutoSize = true;
            this.rB_preporuka_DA.Location = new System.Drawing.Point(9, 19);
            this.rB_preporuka_DA.Name = "rB_preporuka_DA";
            this.rB_preporuka_DA.Size = new System.Drawing.Size(40, 17);
            this.rB_preporuka_DA.TabIndex = 12;
            this.rB_preporuka_DA.TabStop = true;
            this.rB_preporuka_DA.Text = "DA";
            this.rB_preporuka_DA.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label8.Location = new System.Drawing.Point(103, 410);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(186, 40);
            this.label8.TabIndex = 16;
            this.label8.Text = "POZITIVAN KOMENTAR\r\n(NEOBAVEZNO)";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label9.Location = new System.Drawing.Point(73, 477);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(216, 40);
            this.label9.TabIndex = 17;
            this.label9.Text = "KOMENTAR POBOLJŠANJA\r\n (NEOBAVEZNO)";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // tB_pozitivan_komentar
            // 
            this.tB_pozitivan_komentar.Location = new System.Drawing.Point(306, 430);
            this.tB_pozitivan_komentar.Name = "tB_pozitivan_komentar";
            this.tB_pozitivan_komentar.Size = new System.Drawing.Size(265, 20);
            this.tB_pozitivan_komentar.TabIndex = 18;
            // 
            // tB_komentar_poboljsanja
            // 
            this.tB_komentar_poboljsanja.Location = new System.Drawing.Point(306, 497);
            this.tB_komentar_poboljsanja.Name = "tB_komentar_poboljsanja";
            this.tB_komentar_poboljsanja.Size = new System.Drawing.Size(265, 20);
            this.tB_komentar_poboljsanja.TabIndex = 19;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label10.Location = new System.Drawing.Point(32, 542);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(259, 20);
            this.label10.TabIndex = 20;
            this.label10.Text = "VAŠI PODATCI ĆE BITI ZAPISANI";
            // 
            // rB_privola_podatci
            // 
            this.rB_privola_podatci.AutoSize = true;
            this.rB_privola_podatci.Location = new System.Drawing.Point(306, 545);
            this.rB_privola_podatci.Name = "rB_privola_podatci";
            this.rB_privola_podatci.Size = new System.Drawing.Size(109, 17);
            this.rB_privola_podatci.TabIndex = 14;
            this.rB_privola_podatci.TabStop = true;
            this.rB_privola_podatci.Text = "SVIJESTAN SAM";
            this.rB_privola_podatci.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(100, 50);
            this.pictureBox1.TabIndex = 21;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(8, 8);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(100, 50);
            this.pictureBox2.TabIndex = 22;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::anketa_forma1.Properties.Resources.logo_srajfindustries;
            this.pictureBox3.Location = new System.Drawing.Point(730, 63);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(470, 302);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 23;
            this.pictureBox3.TabStop = false;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1358, 616);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.rB_privola_podatci);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.tB_komentar_poboljsanja);
            this.Controls.Add(this.tB_pozitivan_komentar);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.nUD_omjer_cijene_kvalitete);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.nUD_tocnost_usluge);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nUD_ljubaznst_radnika);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nUD_brzina_usluge);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.nUD_kvaliteta_usluge);
            this.Controls.Add(this.bt_submit);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.nUD_kvaliteta_usluge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_brzina_usluge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_ljubaznst_radnika)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_tocnost_usluge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nUD_omjer_cijene_kvalitete)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button bt_submit;
        private System.Windows.Forms.NumericUpDown nUD_kvaliteta_usluge;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nUD_brzina_usluge;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nUD_ljubaznst_radnika;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown nUD_tocnost_usluge;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nUD_omjer_cijene_kvalitete;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.RadioButton rB_ponovna_upotreba_DA;
        private System.Windows.Forms.RadioButton rB_ponovna_upotreba_NE;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rB_preporuka_NE;
        private System.Windows.Forms.RadioButton rB_preporuka_DA;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox tB_pozitivan_komentar;
        private System.Windows.Forms.TextBox tB_komentar_poboljsanja;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.RadioButton rB_privola_podatci;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox3;
    }
}