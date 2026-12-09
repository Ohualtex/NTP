using System;
using System.Globalization;
using System.Text;

namespace Hafta11_Odev_GunlukMenu
{
    class Program
    {
        private static void MenuyuYazdir()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("       GÜNLÜK UYGULAMASI ANA MENÜ        ");
            Console.WriteLine("=========================================");
            Console.WriteLine("  1) Yeni Kayıt Ekle");
            Console.WriteLine("  2) Tüm Kayıtları Listele");
            Console.WriteLine("  3) Çıkış");
            Console.Write("Seçiminiz (1-3): ");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Console.WriteLine("=== HAFTA 11: HAZIRLIK ÖDEVİ (MENÜLÜ GÜNLÜK UYGULAMASI) ===");
            Console.WriteLine();

            GunlukYoneticisi gunluk = new GunlukYoneticisi();
            bool devam = true;

            while (devam)
            {
                MenuyuYazdir();
                string? secim = Console.ReadLine();

                // Standart girdi akımı sonlandığında (EOF) güvenli çıkış
                if (secim == null)
                {
                    break;
                }

                Console.WriteLine();
                switch (secim.Trim())
                {
                    case "1":
                        Console.Write("Günlük notunuzu yazınız: ");
                        string? notMetni = Console.ReadLine();
                        gunluk.KayitEkle(notMetni);
                        break;

                    case "2":
                        gunluk.KayitlariListele();
                        break;

                    case "3":
                        Console.WriteLine("Programdan çıkılıyor... İyi çalışmalar!");
                        devam = false;
                        break;

                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 1, 2 veya 3 giriniz.");
                        break;
                }

                Console.WriteLine();
            }
        }
    }
}
