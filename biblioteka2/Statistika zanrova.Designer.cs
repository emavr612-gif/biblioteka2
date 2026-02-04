namespace biblioteka2
{
    partial class Statistika_zanrova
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
            this.btnUcitaj = new System.Windows.Forms.Button();
            this.lstStats = new System.Windows.Forms.ListBox();
            this.btnZatvori = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnUcitaj
            // 
            this.btnUcitaj.Location = new System.Drawing.Point(30, 33);
            this.btnUcitaj.Name = "btnUcitaj";
            this.btnUcitaj.Size = new System.Drawing.Size(189, 37);
            this.btnUcitaj.TabIndex = 0;
            this.btnUcitaj.Text = "Broj knjiga po žanrovima";
            this.btnUcitaj.UseVisualStyleBackColor = true;
            this.btnUcitaj.Click += new System.EventHandler(this.btnUcitaj_Click);
            // 
            // lstStats
            // 
            this.lstStats.FormattingEnabled = true;
            this.lstStats.ItemHeight = 20;
            this.lstStats.Location = new System.Drawing.Point(30, 93);
            this.lstStats.Name = "lstStats";
            this.lstStats.Size = new System.Drawing.Size(287, 104);
            this.lstStats.TabIndex = 1;
            this.lstStats.SelectedIndexChanged += new System.EventHandler(this.lstStats_SelectedIndexChanged);
            // 
            // btnZatvori
            // 
            this.btnZatvori.Location = new System.Drawing.Point(235, 33);
            this.btnZatvori.Name = "btnZatvori";
            this.btnZatvori.Size = new System.Drawing.Size(82, 37);
            this.btnZatvori.TabIndex = 2;
            this.btnZatvori.Text = "Zatvori";
            this.btnZatvori.UseVisualStyleBackColor = true;
            this.btnZatvori.Click += new System.EventHandler(this.btnZatvori_Click);
            // 
            // Statistika_zanrova
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(352, 229);
            this.Controls.Add(this.btnZatvori);
            this.Controls.Add(this.lstStats);
            this.Controls.Add(this.btnUcitaj);
            this.Name = "Statistika_zanrova";
            this.Text = "Statistika_zanrova";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnUcitaj;
        private System.Windows.Forms.ListBox lstStats;
        private System.Windows.Forms.Button btnZatvori;
    }
}