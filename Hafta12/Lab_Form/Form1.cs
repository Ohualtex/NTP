using System;
using System.Windows.Forms;

namespace Hafta12_Form
{
    /// <summary>
    /// Kayıt ve Toplama Formu olay metotlarını barındıran ana form sınıfı.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Görev 2 & Adım 3: Boş Ad kontrolü yapar, sayıları toplayıp lblSonuc ve MessageBox ile gösterir.
        /// </summary>
        private void btnTopla_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show(
                    "Ad giriniz!",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAd.Focus();
                return;
            }

            try
            {
                int s1 = Convert.ToInt32(txtSayi1.Text);
                int s2 = Convert.ToInt32(txtSayi2.Text);
                int toplam = s1 + s2;

                lblSonuc.Text = "Toplam: " + toplam;

                MessageBox.Show(
                    $"Merhaba {txtAd.Text.Trim()}, toplam {toplam}.",
                    "Sonuç",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Lütfen geçerli sayı girin!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (OverflowException)
            {
                MessageBox.Show(
                    "Girilen sayı tam sayı sınırlarını aşıyor!",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Adım 4: Tüm metin kutularını Clear() ile temizler ve sonuç etiketini sıfırlar.
        /// </summary>
        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtAd.Clear();
            txtSayi1.Clear();
            txtSayi2.Clear();
            txtSifre.Clear();
            lblSonuc.Text = string.Empty;
            txtAd.Focus();
        }

        /// <summary>
        /// Görev 1: DialogResult onayı aldıktan sonra formu kapatır.
        /// </summary>
        private void btnCikis_Click(object? sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Çıkmak istiyor musunuz?",
                "Onay",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (sonuc == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
