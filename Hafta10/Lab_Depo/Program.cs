using System;
using System.Text;

namespace Hafta10_Depo
{
    class Program
    {
        private static int toplamEklemeSayaci = 0;

        /// <summary>
        /// Olay dinleyici 1: Eklenen elemanı konsola bildirir.
        /// </summary>
        private static void Bildir(object? e)
        {
            Console.WriteLine($"  -> Yeni eleman eklendi: {e}");
        }

        /// <summary>
        /// Olay dinleyici 2 (Çoklu temsilci / Lab Görevi 2): Her eklemede genel sayacı artırır.
        /// </summary>
        private static void SayacArtir(object? e)
        {
            toplamEklemeSayaci++;
            Console.WriteLine($"  -> [Sayaç] Toplam ekleme adedi: {toplamEklemeSayaci}");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== HAFTA 10: İSTİSNALAR, TEMSİLCİLER/OLAYLAR VE ŞABLON TİPLER ===");
            Console.WriteLine();

            // 1. Depo<int> Testleri + Çoklu Temsilci (Multicast Delegate / Event)
            Console.WriteLine("--- 1. DEPO<INT> EKLEME, ÇOKLU OLAY DİNLEYİCİ VE SİLME TESTİ ---");
            Depo<int> sayilar = new Depo<int>();
            sayilar.ElemanEklendi += Bildir;
            sayilar.ElemanEklendi += SayacArtir; // Çoklu temsilci: ikinci metot bağlanıyor

            sayilar.Ekle(10);
            sayilar.Ekle(20);
            sayilar.Ekle(30);
            Console.WriteLine($"Toplam int eleman: {sayilar.Sayi}");

            int silinenSayi = sayilar.Sil(0);
            Console.WriteLine($"0. indeksten silinen eleman: {silinenSayi} (Güncel sayı: {sayilar.Sayi})");
            Console.WriteLine();

            // 2. Depo<int> İstisna Yönetimi (try / catch / finally)
            Console.WriteLine("--- 2. DEPO<INT> İSTİSNA YÖNETİMİ (GETİR & SİL) ---");
            try
            {
                Console.WriteLine($"0. indeks değeri: {sayilar.Getir(0)}");
                Console.WriteLine($"5. indeks değeri: {sayilar.Getir(5)}"); // Hata tetiklenir
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"Hata yakalandı (Getir): {hata.Message}");
            }
            finally
            {
                Console.WriteLine("finally bloğu çalıştı: Depo<int> okuma işlemi tamamlandı.");
            }

            try
            {
                sayilar.Sil(10); // Geçersiz silme indeksi
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"Hata yakalandı (Sil)  : {hata.Message}");
            }
            finally
            {
                Console.WriteLine("finally bloğu çalıştı: Depo<int> silme denetimi tamamlandı.");
            }
            Console.WriteLine();

            // 3. Depo<string> Testleri ve İstisna Yönetimi
            Console.WriteLine("--- 3. DEPO<STRING> ŞABLON TİPİ VE HATA YAKALAMA TESTİ ---");
            Depo<string> kelimeler = new Depo<string>();
            kelimeler.ElemanEklendi += Bildir;
            kelimeler.ElemanEklendi += SayacArtir;

            kelimeler.Ekle("merhaba");
            kelimeler.Ekle("dünya");
            kelimeler.Ekle("C# Generics");
            Console.WriteLine($"Toplam string eleman: {kelimeler.Sayi}");

            string silinenMetin = kelimeler.Sil(1);
            Console.WriteLine($"1. indeksten silinen kelime: \"{silinenMetin}\" (Güncel sayı: {kelimeler.Sayi})");

            try
            {
                Console.WriteLine($"0. indeks kelimesi : {kelimeler.Getir(0)}");
                Console.WriteLine($"99. indeks kelimesi: {kelimeler.Getir(99)}"); // Hata tetiklenir
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"Hata yakalandı (Getir): {hata.Message}");
            }
            finally
            {
                Console.WriteLine("finally bloğu çalıştı: Depo<string> okuma işlemi tamamlandı.");
            }

            try
            {
                kelimeler.Sil(-1); // Negatif indeks silme hatası
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"Hata yakalandı (Sil)  : {hata.Message}");
            }
            finally
            {
                Console.WriteLine("finally bloğu çalıştı: Depo<string> silme denetimi tamamlandı.");
            }
        }
    }
}
