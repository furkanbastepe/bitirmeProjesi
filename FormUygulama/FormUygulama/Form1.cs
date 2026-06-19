using System;
using System.Linq;
using System.Windows.Forms;
using OkulVeri;

namespace FormUygulama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FakulteleriYukle();
        }

        // Fakülteleri ComboBox'a doldurur (bölüm eklerken seçilsin diye)
        private void FakulteleriYukle()
        {
            using (var db = new OkulContext())
            {
                cmbFakulte.DataSource = db.Fakulteler.ToList();
                cmbFakulte.DisplayMember = "Ad";        // ekranda görünen
                cmbFakulte.ValueMember = "FakulteId";   // arka planda tutulan değer
            }
        }

        // Yeni fakülte ekler
        private void btnFakulteEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFakulteAd.Text))
            {
                MessageBox.Show("Lütfen fakülte adı girin.");
                return;
            }

            using (var db = new OkulContext())
            {
                db.Fakulteler.Add(new Fakulte { Ad = txtFakulteAd.Text });
                db.SaveChanges();
            }

            txtFakulteAd.Clear();
            FakulteleriYukle();             // liste güncellensin
            MessageBox.Show("Fakülte eklendi.");
        }

        // Yeni bölüm ekler (seçili fakülteye bağlı)
        private void btnBolumEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBolumAd.Text) || cmbFakulte.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bölüm adı girin ve bir fakülte seçin.");
                return;
            }

            using (var db = new OkulContext())
            {
                db.Bolumler.Add(new Bolum
                {
                    Ad = txtBolumAd.Text,
                    FakulteId = (int)cmbFakulte.SelectedValue
                });
                db.SaveChanges();
            }

            txtBolumAd.Clear();
            MessageBox.Show("Bölüm eklendi.");
        }
    }
}
