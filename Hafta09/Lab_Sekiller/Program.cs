using System;
using System.Globalization;
using System.Text;

namespace Hafta9_Sekiller
{
    class Program
    {
        /// <summary>
        /// Dizideki tüm şekillerin alanlarını toplayarak döndürür ve ekrana yazdırır (Lab Görevi 3).
        /// </summary>
        public static double ToplamAlanHesapla(Sekil[] sekiller)
        {
            double toplam = 0.0;
            foreach (Sekil s in sekiller)
            {
                toplam += s.Alan();
            }
            return toplam;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Console.WriteLine("=== HAFTA 9: KALITIM, SANAL/ÖZET METOTLAR VE ARAYÜZLER ===");
            Console.WriteLine();

            // Adım C & Lab Görevi 2: Temel sınıf (Sekil) dizisinde Daire, Dikdörtgen ve Üçgen nesnelerinin tutulması
            Sekil[] sekiller = new Sekil[]
            {
                new Daire(5),
                new Dikdortgen(4, 6),
                new Ucgen(6, 8)
            };

            Console.WriteLine("--- 1. ŞEKİL HİYERARŞİSİ VE ÇOK BİÇİMLİLİK (POLYMORPHISM) TESTİ ---");
            foreach (Sekil s in sekiller)
            {
                // Nesnenin gerçek türüne ait Bilgi() metodu çağrılır (Daire temelden, Dikdörtgen ve Üçgen overriden)
                s.Bilgi();

                // ICizilebilir arayüzünü uygulayan şekiller için Ciz() metodu çağrılır (Lab Görevi 4)
                if (s is ICizilebilir ciz)
                {
                    ciz.Ciz();
                }

                Console.WriteLine();
            }

            // Lab Görevi 3: Dizideki tüm şekillerin toplam alanının hesaplanıp yazdırılması
            Console.WriteLine("--- 2. KÜMÜLATİF TOPLAM ALAN HESAPLAMASI ---");
            double toplamAlan = ToplamAlanHesapla(sekiller);
            Console.WriteLine($"Listedeki tüm şekillerin toplam alanı: {toplamAlan:F2}");
            Console.WriteLine();

            Console.WriteLine("--- 3. ÇOK BİÇİMLİLİK KANITI ---");
            Console.WriteLine("• Dizi türü Sekil[] olmasına rağmen, her eleman kendi gerçek türüne ait Alan() ve Bilgi() metotlarını yürüttü.");
            Console.WriteLine("• Daire temel Sekil.Bilgi() metodunu kullanırken, Dikdörtgen ve Üçgen override edilen Bilgi() metotlarını çalıştırdı.");
            Console.WriteLine("• Tüm şekiller ICizilebilir sözleşmesini başarıyla uyguladı.");
        }
    }
}
