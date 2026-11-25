using System;

namespace Hafta9_Odev_SekillerCevre
{
    /// <summary>
    /// Alan ve çevre hesaplamalarını zorunlu kılan özet (abstract) temel sınıf.
    /// </summary>
    public abstract class Sekil
    {
        public string Ad { get; set; }

        public Sekil(string ad)
        {
            Ad = ad;
        }

        /// <summary>
        /// Şeklin alanını hesaplayan özet metot.
        /// </summary>
        public abstract double Alan();

        /// <summary>
        /// Şeklin çevresini hesaplayan özet metot (Bölüm 8 Ödev gereksinimi).
        /// </summary>
        public abstract double Cevre();

        /// <summary>
        /// Şeklin adını, alanını ve çevresini formatlı biçimde yazdıran sanal metot.
        /// </summary>
        public virtual void Bilgi()
        {
            Console.WriteLine($"{Ad} - Alan: {Alan():F2}, Çevre: {Cevre():F2}");
        }
    }
}
