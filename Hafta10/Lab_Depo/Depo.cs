using System;
using System.Collections.Generic;

namespace Hafta10_Depo
{
    /// <summary>
    /// Depoya yeni bir eleman eklendiğinde dinleyici metotları çağırmak için kullanılan temsilci (delegate).
    /// </summary>
    public delegate void ElemanEklendiHandler(object? eleman);

    /// <summary>
    /// Türden bağımsız olarak eleman saklayan, olay (event) tetikleyen ve sınır dışı erişimlerde özel istisna fırlatan şablon (generic) sınıf.
    /// </summary>
    public class Depo<T>
    {
        private readonly List<T> elemanlar = new List<T>();

        /// <summary>
        /// Depoya eleman eklendiğinde tetiklenen olay (birden fazla metot += ile bağlanabilir).
        /// </summary>
        public event ElemanEklendiHandler? ElemanEklendi;

        /// <summary>
        /// Depoda bulunan mevcut eleman sayısı.
        /// </summary>
        public int Sayi => elemanlar.Count;

        /// <summary>
        /// Depoya yeni eleman ekler ve bağlı dinleyiciler varsa ElemanEklendi olayını tetikler.
        /// </summary>
        public void Ekle(T eleman)
        {
            elemanlar.Add(eleman);
            if (ElemanEklendi != null)
            {
                ElemanEklendi(eleman);
            }
        }

        /// <summary>
        /// Belirtilen indeksteki elemanı döndürür; indeks sınır dışındaysa IndeksDisiHatasi fırlatır.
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
        /// Belirtilen indeksteki elemanı listeden siler ve döndürür; indeks geçersizse IndeksDisiHatasi fırlatır (Lab Görevi 1).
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
    }
}
