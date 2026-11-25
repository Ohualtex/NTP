using System;

namespace Hafta9_Sekiller
{
    /// <summary>
    /// Tüm geometrik şekiller için ortak özellikleri ve soyut sözleşmeleri tanımlayan özet (abstract) temel sınıf.
    /// Doğrudan new ile somutlaştırılamaz; yalnızca türetilerek kullanılır.
    /// </summary>
    public abstract class Sekil
    {
        /// <summary>
        /// Şeklin adı (örn. Daire, Dikdörtgen, Üçgen).
        /// </summary>
        public string Ad { get; set; }

        /// <summary>
        /// Temel sınıf kurucusu: Alt sınıflar base(ad) ile şekil ismini belirler.
        /// </summary>
        public Sekil(string ad)
        {
            Ad = ad;
        }

        /// <summary>
        /// Şeklin alanını hesaplayan özet metot. Gövdesi yoktur; her alt sınıf kendi formülüyle override etmek zorundadır.
        /// </summary>
        public abstract double Alan();

        /// <summary>
        /// Şeklin adını ve hesaplanan alanını yazdıran sanal (virtual) metot. Alt sınıflar isteğe bağlı olarak override edebilir.
        /// </summary>
        public virtual void Bilgi()
        {
            Console.WriteLine($"{Ad} - Alan: {Alan():F2}");
        }
    }
}
