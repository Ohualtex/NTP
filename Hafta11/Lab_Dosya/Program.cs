#define HATA_AYIKLAMA

using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Hafta11_Dosya
{
    class Program
    {
        /// <summary>
        /// Bonus Görev: İki tam sayının değerini bellek adresleri (göstericiler) üzerinden takas eder.
        /// </summary>
        private static unsafe void Takas(int* a, int* b)
        {
            int gecici = *a;
            *a = *b;
            *b = gecici;
        }

        private static unsafe void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");

            Console.WriteLine("=== HAFTA 11: DOSYA İŞLEMLERİ (I/O), ÖNİŞLEMCİ VE GÖSTERİCİLER ===");
            Console.WriteLine();

            string klasor = Path.Combine(AppContext.BaseDirectory, "Kayitlar");
            string dosya = Path.Combine(klasor, "gunluk.txt");

            // Klasör yoksa oluştur
            if (!Directory.Exists(klasor))
            {
                Directory.CreateDirectory(klasor);
            }

            // Görev 1: File.Exists ile ilk çalıştırma kontrolü
            bool dosyaVardi = File.Exists(dosya);
            if (!dosyaVardi)
            {
                Console.WriteLine("Durum: İlk çalıştırma — günlük dosyası yeni oluşturuluyor.");
            }
            else
            {
                Console.WriteLine("Durum: Mevcut günlük dosyası bulundu; yeni kayıt sona eklenecek.");
            }

            // Bölüm A: Dosyaya ekleyerek yazma (append: true) ve using ile güvenli kapatma
            using (StreamWriter yazici = new StreamWriter(dosya, append: true, encoding: Encoding.UTF8))
            {
                yazici.WriteLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}: Program çalıştı.");
            }
            Console.WriteLine("Kayıt eklendi.");

            // Görev 2: Dosyadaki toplam satır sayısını hesaplama
            int toplamSatir = File.ReadAllLines(dosya, Encoding.UTF8).Length;
            Console.WriteLine($"Toplam kayıt (satır) sayısı: {toplamSatir}");

            // Bölüm B & Görev 3: Önişlemci koşullu derleme ile hata ayıklama satırları
#if HATA_AYIKLAMA
            Console.WriteLine($"[DEBUG] Dosya yolu          : {dosya}");
            Console.WriteLine($"[DEBUG] Toplam satır sayısı : {toplamSatir}");
#endif
            Console.WriteLine();

            // Bölüm A: StreamReader ile dosyadan satır satır okuma
            Console.WriteLine("--- Günlük İçeriği ---");
            using (StreamReader okuyucu = new StreamReader(dosya, Encoding.UTF8))
            {
                string? satir;
                while ((satir = okuyucu.ReadLine()) != null)
                {
                    Console.WriteLine(satir);
                }
            }
            Console.WriteLine();

            // Görev 4 (Bonus): unsafe blok ve gösterici (pointer) ile değer takası
            Console.WriteLine("--- BONUS: UNSAFE GÖSTERİCİ (POINTER) TAKAS TESTİ ---");
            int x = 15;
            int y = 42;
            Console.WriteLine($"Takas öncesi : x = {x}, y = {y}");
            Takas(&x, &y);
            Console.WriteLine($"Takas sonrası: x = {x}, y = {y}");
        }
    }
}
