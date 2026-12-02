using System;
using System.Collections.Generic;

namespace Hafta10_Odev_DepoKisiti
{
    /// <summary>
    /// Depoya eleman eklendiğinde dinleyici metotları çağırmak için kullanılan temsilci (delegate).
    /// </summary>
    public delegate void ElemanEklendiHandler(object? eleman);

    /// <summary>
    /// Bölüm 8 Ödev: where T : class kısıtı sayesinde yalnızca referans (sınıf) türlerini kabul eden
    /// ve Listele() metoduyla içeriğini listeleyen şablon Depo sınıfı.
    /// </summary>
    public class Depo<T> where T : class
    {
        private readonly List<T> elemanlar = new List<T>();

        public event ElemanEklendiHandler? ElemanEklendi;

        public int Sayi => elemanlar.Count;

        /// <summary>
        /// Depoya referans tipli yeni bir eleman ekler ve bağlı olay dinleyicilerini tetikler.
        /// </summary>
        public void Ekle(T eleman)
        {
            ArgumentNullException.ThrowIfNull(eleman);
            elemanlar.Add(eleman);

            if (ElemanEklendi != null)
            {
                ElemanEklendi(eleman);
            }
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı döndürür; geçersiz indekste IndeksDisiHatasi fırlatır.
        /// </summary>
        public T Getir(int indeks)
        {
            if (indeks < 0 || indeks >= elemanlar.Count)
            {
                throw new IndeksDisiHatasi($"Geçersiz okuma indeksi: {indeks} (Mevcut eleman sayısı: {elemanlar.Count})");
            }

            return elemanlar[indeks];
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı listeden kaldırır; geçersiz indekste IndeksDisiHatasi fırlatır.
        /// </summary>
        public T Sil(int indeks)
        {
            if (indeks < 0 || indeks >= elemanlar.Count)
            {
                throw new IndeksDisiHatasi($"Geçersiz silme indeksi: {indeks} (Mevcut eleman sayısı: {elemanlar.Count})");
            }

            T silinen = elemanlar[indeks];
            elemanlar.RemoveAt(indeks);
            return silinen;
        }

        /// <summary>
        /// Depodaki tüm elemanları indeks numaralarıyla birlikte konsola listeler (Bölüm 8 Ödevi).
        /// </summary>
        public void Listele()
        {
            if (elemanlar.Count == 0)
            {
                Console.WriteLine("  (Depo şu anda boş.)");
                return;
            }

            for (int i = 0; i < elemanlar.Count; i++)
            {
                Console.WriteLine($"  [{i}] {elemanlar[i]}");
            }
        }
    }
}
