namespace anketa_forma1
{
    partial class AdminForma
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.dvgOsobe = new System.Windows.Forms.DataGridView();
            this.bt_izlaz = new System.Windows.Forms.Button();
            this.chartOcjene = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.dvgOsobe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOcjene)).BeginInit();
            this.SuspendLayout();
            // 
            // dvgOsobe
            // 
            this.dvgOsobe.AllowUserToAddRows = false;
            this.dvgOsobe.AllowUserToDeleteRows = false;
            this.dvgOsobe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dvgOsobe.Location = new System.Drawing.Point(12, 12);
            this.dvgOsobe.Name = "dvgOsobe";
            this.dvgOsobe.ReadOnly = true;
            this.dvgOsobe.Size = new System.Drawing.Size(291, 515);
            this.dvgOsobe.TabIndex = 0;
            this.dvgOsobe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dvgOsobe_CellContentClick);
            // 
            // bt_izlaz
            // 
            this.bt_izlaz.Location = new System.Drawing.Point(459, 418);
            this.bt_izlaz.Name = "bt_izlaz";
            this.bt_izlaz.Size = new System.Drawing.Size(335, 94);
            this.bt_izlaz.TabIndex = 1;
            this.bt_izlaz.Text = "natrag na pocetnu";
            this.bt_izlaz.UseVisualStyleBackColor = true;
            this.bt_izlaz.Click += new System.EventHandler(this.bt_izlaz_Click);
            // 
            // chartOcjene
            // 
            chartArea1.Name = "ChartArea1";
            this.chartOcjene.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartOcjene.Legends.Add(legend1);
            this.chartOcjene.Location = new System.Drawing.Point(358, 42);
            this.chartOcjene.Name = "chartOcjene";
            this.chartOcjene.Size = new System.Drawing.Size(516, 339);
            this.chartOcjene.TabIndex = 2;
            this.chartOcjene.Text = "chart1";
            this.chartOcjene.Click += new System.EventHandler(this.chart1_Click);
            // 
            // AdminForma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(931, 539);
            this.Controls.Add(this.chartOcjene);
            this.Controls.Add(this.bt_izlaz);
            this.Controls.Add(this.dvgOsobe);
            this.Name = "AdminForma";
            this.Text = "AdminForma";
            this.Load += new System.EventHandler(this.AdminForma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dvgOsobe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartOcjene)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dvgOsobe;
        private System.Windows.Forms.Button bt_izlaz;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartOcjene;
    }
}