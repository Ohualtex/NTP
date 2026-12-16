using System;
using System.Windows.Forms;

namespace Hafta12_Odev_HesapMakinesi
{
    /// <summary>
    /// Bölüm 8 Ödev: Dört işlem düğmelerini ve sıfıra bölme kontrolünü içeren Windows Forms hesap makinesi.
    /// </summary>
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Metin kutularındaki değerleri okur ve sayıya dönüştürür; boş veya geçersiz formatta uyarı verir.
        /// </summary>
        private bool TrySayilariOku(out double sayi1, out double sayi2)
        {
            sayi1 = 0;
            sayi2 = 0;

            if (string.IsNullOrWhiteSpace(txtSayi1.Text) || string.IsNullOrWhiteSpace(txtSayi2.Text))
            {
                MessageBox.Show(
                    "Lütfen her iki sayı alanını da doldurunuz!",
                    "Eksik Girdi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                sayi1 = Convert.ToDouble(txtSayi1.Text.Trim());
                sayi2 = Convert.ToDouble(txtSayi2.Text.Trim());
                return true;
            }
            catch (FormatException)
            {
                MessageBox.Show(
                    "Lütfen geçerli sayısal değerler giriniz!",
                    "Biçim Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
            catch (OverflowException)
            {
                MessageBox.Show(
                    "Girilen sayı sınırların dışında!",
                    "Taşma Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Ortak dört işlem yürütücüsü: girdi doğrulamasının ardından işlemi uygular ve sonucu yazdırır.
        /// </summary>
        private void IslemCalistir(string islemAdi, string sembol, Func<double, double, double> islem)
        {
            if (!TrySayilariOku(out double s1, out double s2))
            {
                return;
            }

            double sonuc = islem(s1, s2);
            lblSonuc.Text = $"{islemAdi}: {s1} {sembol} {s2} = {sonuc:G}";
        }

        private void btnTopla_Click(object? sender, EventArgs e)
        {
            IslemCalistir("Toplam", "+", (a, b) => a + b);
        }

        private void btnCikar_Click(object? sender, EventArgs e)
        {
            IslemCalistir("Fark", "-", (a, b) => a - b);
        }

        private void btnCarp_Click(object? sender, EventArgs e)
        {
            IslemCalistir("Çarpım", "×", (a, b) => a * b);
        }

        private void btnBol_Click(object? sender, EventArgs e)
        {
            if (!TrySayilariOku(out double s1, out double s2))
            {
                return;
            }

            // Bölüm 8 Ödev şartı: 0'a bölme kontrolü
            if (s2 == 0)
            {
                lblSonuc.Text = "Hata: 0'a bölünemez!";
                MessageBox.Show(
                    "Bir sayı sıfıra (0) bölünemez!",
                    "Sıfıra Bölme Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                txtSayi2.Focus();
                txtSayi2.SelectAll();
                return;
            }

            double bolum = s1 / s2;
            lblSonuc.Text = $"Bölüm: {s1} ÷ {s2} = {bolum:F2}";
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            txtSayi1.Clear();
            txtSayi2.Clear();
            lblSonuc.Text = "Sonuç: -";
            txtSayi1.Focus();
        }

        private void btnCikis_Click(object? sender, EventArgs e)
        {
            DialogResult onay = MessageBox.Show(
                "Hesap makinesinden çıkmak istiyor musunuz?",
                "Çıkış Onayı",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (onay == DialogResult.OK)
            {
                this.Close();
            }
        }
    }
}
