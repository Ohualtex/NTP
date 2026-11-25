using System;
using System.Globalization;
using System.Text;

namespace Hafta9_Odev_SekillerCevre
{
    class Program
    {
        public static double ToplamAlanHesapla(Sekil[] sekiller)
        {
            double toplam = 0.0;
            foreach (Sekil s in sekiller)
            {
                toplam += s.Alan();
            }
            return toplam;
        }

        public static double ToplamCevreHesapla(Sekil[] sekiller)
        {
            double toplam = 0.0;
            foreach (Sekil s in sekiller)
            {
                toplam += s.Cevre();
            }
            return toplam;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Console.WriteLine("=== HAFTA 9: HAZIRLIK ÖDEVİ (ŞEKİLLER ÇEVRE VE ALAN HESABI) ===");
            Console.WriteLine();

            Sekil[] sekiller = new Sekil[]
            {
                new Daire(5),
                new Dikdortgen(4, 6),
                new Ucgen(3, 4, 5)
            };

            Console.WriteLine("--- 1. ŞEKİLLERİN BİLGİ VE ÇİZİM ÇIKTILARI (ÇOK BİÇİMLİLİK) ---");
            foreach (Sekil s in sekiller)
            {
                s.Bilgi();
                if (s is ICizilebilir ciz)
                {
                    ciz.Ciz();
                }
                Console.WriteLine();
            }

            Console.WriteLine("--- 2. KÜMÜLATİF TOPLAM ALAN VE ÇEVRE HESAPLAMALARI ---");
            double toplamAlan = ToplamAlanHesapla(sekiller);
            double toplamCevre = ToplamCevreHesapla(sekiller);

            Console.WriteLine($"Tüm Şekillerin Toplam Alanı   : {toplamAlan:F2}");
            Console.WriteLine($"Tüm Şekillerin Toplam Çevresi : {toplamCevre:F2}");
            Console.WriteLine();

            Console.WriteLine("--- 3. GELECEK HAFTA HAZIRLIK NOTU ---");
            Console.WriteLine("• Bir sonraki hafta İstisnai Durumlar (Exception Handling),");
            Console.WriteLine("  Temsilciler (Delegate) ve Olaylar (Event) konularına geçilecektir.");
        }
    }
}
