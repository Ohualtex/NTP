using System;
using System.Text;

namespace Hafta10_Odev_DepoKisiti
{
    class Program
    {
        private static int toplamEklemeSayaci = 0;

        private static void Bildir(object? e)
        {
            Console.WriteLine($"  -> Yeni eleman eklendi: {e}");
        }

        private static void SayacArtir(object? e)
        {
            toplamEklemeSayaci++;
            Console.WriteLine($"  -> [Sayaç] Toplam ekleme adedi: {toplamEklemeSayaci}");
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("=== HAFTA 10: HAZIRLIK ÖDEVİ (where T : class KISITI & LİSTELE) ===");
            Console.WriteLine();

            // NOT: Depo<T> where T : class kısıtına sahip olduğu için değer tipleri (ör. int, double, struct)
            // artık şablon parametresi olarak verilemez; aşağıdaki satır CS0452 derleme hatası verir:
            // Depo<int> sayilar = new Depo<int>();

            // 1. Referans tipi (string) ile Depo kullanımı ve Listele()
            Console.WriteLine("--- 1. DEPO<STRING> (REFERANS TİPİ) VE LISTELE() TESTİ ---");
            Depo<string> notlar = new Depo<string>();
            notlar.ElemanEklendi += Bildir;
            notlar.ElemanEklendi += SayacArtir;

            notlar.Ekle("Koleksiyonlar ve List<T>");
            notlar.Ekle("Dictionary<K, V> Anahtar-Değer Yapısı");
            notlar.Ekle("Stack ve Queue Veri Yapıları");

            Console.WriteLine($"Depo<string> içeriği ({notlar.Sayi} eleman):");
            notlar.Listele();
            Console.WriteLine();

            // 2. Kullanıcı tanımlı sınıf türü (Kitap) ile Depo kullanımı
            Console.WriteLine("--- 2. DEPO<KITAP> (ÖZEL SINIF TÜRÜ) VE SİLME/LİSTELEME TESTİ ---");
            Depo<Kitap> kitaplik = new Depo<Kitap>();
            kitaplik.ElemanEklendi += Bildir;
            kitaplik.ElemanEklendi += SayacArtir;

            kitaplik.Ekle(new Kitap("Clean Code", "Robert C. Martin", 464));
            kitaplik.Ekle(new Kitap("Design Patterns", "Gang of Four", 395));
            kitaplik.Ekle(new Kitap("C# 14 in a Nutshell", "Joseph Albahari", 1072));

            Console.WriteLine($"Kitaplık içeriği ({kitaplik.Sayi} kitap):");
            kitaplik.Listele();

            Kitap silinen = kitaplik.Sil(1);
            Console.WriteLine($"Silinen kitap: {silinen}");
            Console.WriteLine($"Silme sonrası güncel liste ({kitaplik.Sayi} kitap):");
            kitaplik.Listele();
            Console.WriteLine();

            // 3. İstisna ve kısıt gözlem özeti
            Console.WriteLine("--- 3. İSTİSNA KONTROLÜ VE WHERE T : CLASS GÖZLEMİ ---");
            try
            {
                kitaplik.Getir(8);
            }
            catch (IndeksDisiHatasi hata)
            {
                Console.WriteLine($"Hata yakalandı: {hata.Message}");
            }
            finally
            {
                Console.WriteLine("finally bloğu çalıştı: Kısıtlı Depo<Kitap> denetimi tamamlandı.");
            }

            Console.WriteLine();
            Console.WriteLine("📌 Kısıt Gözlemi: Depo<T> where T : class nedeniyle Depo<int> derleme zamanında");
            Console.WriteLine("   reddedilir (CS0452); sınıf yalnızca referans (class) türleriyle kullanılabilir.");
        }
    }
}
