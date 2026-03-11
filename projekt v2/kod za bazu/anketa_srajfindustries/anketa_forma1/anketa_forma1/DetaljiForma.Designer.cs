namespace anketa_forma1
{
    partial class DetaljiForma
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
            this.dgvDetalji = new System.Windows.Forms.DataGridView();
            this.bt_back = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalji)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDetalji
            // 
            this.dgvDetalji.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDetalji.Location = new System.Drawing.Point(12, 28);
            this.dgvDetalji.Name = "dgvDetalji";
            this.dgvDetalji.Size = new System.Drawing.Size(975, 377);
            this.dgvDetalji.TabIndex = 0;
            this.dgvDetalji.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetalji_CellContentClick);
            // 
            // bt_back
            // 
            this.bt_back.Location = new System.Drawing.Point(335, 451);
            this.bt_back.Name = "bt_back";
            this.bt_back.Size = new System.Drawing.Size(315, 74);
            this.bt_back.TabIndex = 1;
            this.bt_back.Text = "natrag";
            this.bt_back.UseVisualStyleBackColor = true;
            this.bt_back.Click += new System.EventHandler(this.bt_back_Click);
            // 
            // DetaljiForma
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(999, 553);
            this.Controls.Add(this.bt_back);
            this.Controls.Add(this.dgvDetalji);
            this.Name = "DetaljiForma";
            this.Text = "DetaljiForma";
            this.Load += new System.EventHandler(this.DetaljiForma_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalji)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDetalji;
        private System.Windows.Forms.Button bt_back;
    }
}