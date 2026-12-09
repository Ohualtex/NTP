using System;
using System.IO;
using System.Text;

namespace Hafta11_Odev_GunlukMenu
{
    /// <summary>
    /// Menü tabanlı Günlük uygulamasında klasör hazırlama, kayıt ekleme ve kayıt listeleme işlemlerini yöneten sınıf.
    /// </summary>
    public class GunlukYoneticisi
    {
        private readonly string klasorYolu;
        private readonly string dosyaYolu;

        public string DosyaYolu => dosyaYolu;

        public GunlukYoneticisi(string klasorAdi = "Kayitlar", string dosyaAdi = "gunluk_menu.txt")
        {
            klasorYolu = Path.Combine(AppContext.BaseDirectory, klasorAdi);
            dosyaYolu = Path.Combine(klasorYolu, dosyaAdi);
        }

        /// <summary>
        /// Hedef klasör mevcut değilse oluşturur.
        /// </summary>
        private void KlasoruHazirla()
        {
            if (!Directory.Exists(klasorYolu))
            {
                Directory.CreateDirectory(klasorYolu);
            }
        }

        /// <summary>
        /// Günlük dosyasına tarih/saat damgasıyla yeni bir kayıt satırı ekler.
        /// </summary>
        public bool KayitEkle(string? notMetni)
        {
            if (string.IsNullOrWhiteSpace(notMetni))
            {
                Console.WriteLine("Uyarı: Boş günlük kaydı eklenemez.");
                return false;
            }

            KlasoruHazirla();
            using (StreamWriter yazici = new StreamWriter(dosyaYolu, append: true, encoding: Encoding.UTF8))
            {
                yazici.WriteLine($"[{DateTime.Now:dd.MM.yyyy HH:mm:ss}] {notMetni.Trim()}");
            }

            Console.WriteLine("Günlük kaydı başarıyla eklendi.");
            return true;
        }

        /// <summary>
        /// Günlük dosyasındaki tüm kayıtları numaralı biçimde okur ve konsola listeler.
        /// </summary>
        public void KayitlariListele()
        {
            if (!File.Exists(dosyaYolu))
            {
                Console.WriteLine("Henüz hiçbir günlük kaydı bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- TÜM GÜNLÜK KAYITLARI ---");
            int sira = 0;
            using (StreamReader okuyucu = new StreamReader(dosyaYolu, Encoding.UTF8))
            {
                string? satir;
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    sira++;
                    Console.WriteLine($"  {sira}. {satir}");
                }
            }

            if (sira == 0)
            {
                Console.WriteLine("  (Günlük dosyası boş.)");
            }
            else
            {
                Console.WriteLine($"Toplam kayıt sayısı: {sira}");
            }
        }
    }
}
