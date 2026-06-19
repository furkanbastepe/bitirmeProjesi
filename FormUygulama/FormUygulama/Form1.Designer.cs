namespace FormUygulama
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Tasarımcısı tarafından üretilen kod

        private void InitializeComponent()
        {
            this.lblFakulteBaslik = new System.Windows.Forms.Label();
            this.lblFakulteAd = new System.Windows.Forms.Label();
            this.txtFakulteAd = new System.Windows.Forms.TextBox();
            this.btnFakulteEkle = new System.Windows.Forms.Button();
            this.lblBolumBaslik = new System.Windows.Forms.Label();
            this.lblBolumAd = new System.Windows.Forms.Label();
            this.txtBolumAd = new System.Windows.Forms.TextBox();
            this.lblFakulteSec = new System.Windows.Forms.Label();
            this.cmbFakulte = new System.Windows.Forms.ComboBox();
            this.btnBolumEkle = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblFakulteBaslik
            //
            this.lblFakulteBaslik.AutoSize = true;
            this.lblFakulteBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFakulteBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblFakulteBaslik.Name = "lblFakulteBaslik";
            this.lblFakulteBaslik.Size = new System.Drawing.Size(98, 19);
            this.lblFakulteBaslik.Text = "Fakülte Ekle";
            //
            // lblFakulteAd
            //
            this.lblFakulteAd.AutoSize = true;
            this.lblFakulteAd.Location = new System.Drawing.Point(22, 52);
            this.lblFakulteAd.Name = "lblFakulteAd";
            this.lblFakulteAd.Size = new System.Drawing.Size(66, 15);
            this.lblFakulteAd.Text = "Fakülte Adı:";
            //
            // txtFakulteAd
            //
            this.txtFakulteAd.Location = new System.Drawing.Point(110, 49);
            this.txtFakulteAd.Name = "txtFakulteAd";
            this.txtFakulteAd.Size = new System.Drawing.Size(180, 23);
            //
            // btnFakulteEkle
            //
            this.btnFakulteEkle.Location = new System.Drawing.Point(300, 48);
            this.btnFakulteEkle.Name = "btnFakulteEkle";
            this.btnFakulteEkle.Size = new System.Drawing.Size(75, 25);
            this.btnFakulteEkle.Text = "Ekle";
            this.btnFakulteEkle.UseVisualStyleBackColor = true;
            this.btnFakulteEkle.Click += new System.EventHandler(this.btnFakulteEkle_Click);
            //
            // lblBolumBaslik
            //
            this.lblBolumBaslik.AutoSize = true;
            this.lblBolumBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBolumBaslik.Location = new System.Drawing.Point(20, 110);
            this.lblBolumBaslik.Name = "lblBolumBaslik";
            this.lblBolumBaslik.Size = new System.Drawing.Size(86, 19);
            this.lblBolumBaslik.Text = "Bölüm Ekle";
            //
            // lblBolumAd
            //
            this.lblBolumAd.AutoSize = true;
            this.lblBolumAd.Location = new System.Drawing.Point(22, 144);
            this.lblBolumAd.Name = "lblBolumAd";
            this.lblBolumAd.Size = new System.Drawing.Size(64, 15);
            this.lblBolumAd.Text = "Bölüm Adı:";
            //
            // txtBolumAd
            //
            this.txtBolumAd.Location = new System.Drawing.Point(110, 141);
            this.txtBolumAd.Name = "txtBolumAd";
            this.txtBolumAd.Size = new System.Drawing.Size(180, 23);
            //
            // lblFakulteSec
            //
            this.lblFakulteSec.AutoSize = true;
            this.lblFakulteSec.Location = new System.Drawing.Point(22, 177);
            this.lblFakulteSec.Name = "lblFakulteSec";
            this.lblFakulteSec.Size = new System.Drawing.Size(49, 15);
            this.lblFakulteSec.Text = "Fakülte:";
            //
            // cmbFakulte
            //
            this.cmbFakulte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFakulte.Location = new System.Drawing.Point(110, 174);
            this.cmbFakulte.Name = "cmbFakulte";
            this.cmbFakulte.Size = new System.Drawing.Size(180, 23);
            //
            // btnBolumEkle
            //
            this.btnBolumEkle.Location = new System.Drawing.Point(110, 210);
            this.btnBolumEkle.Name = "btnBolumEkle";
            this.btnBolumEkle.Size = new System.Drawing.Size(180, 28);
            this.btnBolumEkle.Text = "Bölüm Ekle";
            this.btnBolumEkle.UseVisualStyleBackColor = true;
            this.btnBolumEkle.Click += new System.EventHandler(this.btnBolumEkle_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(404, 261);
            this.Controls.Add(this.btnBolumEkle);
            this.Controls.Add(this.cmbFakulte);
            this.Controls.Add(this.lblFakulteSec);
            this.Controls.Add(this.txtBolumAd);
            this.Controls.Add(this.lblBolumAd);
            this.Controls.Add(this.lblBolumBaslik);
            this.Controls.Add(this.btnFakulteEkle);
            this.Controls.Add(this.txtFakulteAd);
            this.Controls.Add(this.lblFakulteAd);
            this.Controls.Add(this.lblFakulteBaslik);
            this.Name = "Form1";
            this.Text = "Bölüm / Fakülte Ekle";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblFakulteBaslik;
        private System.Windows.Forms.Label lblFakulteAd;
        private System.Windows.Forms.TextBox txtFakulteAd;
        private System.Windows.Forms.Button btnFakulteEkle;
        private System.Windows.Forms.Label lblBolumBaslik;
        private System.Windows.Forms.Label lblBolumAd;
        private System.Windows.Forms.TextBox txtBolumAd;
        private System.Windows.Forms.Label lblFakulteSec;
        private System.Windows.Forms.ComboBox cmbFakulte;
        private System.Windows.Forms.Button btnBolumEkle;
    }
}
