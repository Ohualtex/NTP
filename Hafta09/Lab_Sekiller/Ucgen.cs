using System;

namespace Hafta9_Sekiller
{
    /// <summary>
    /// Taban ve yükseklik bilgileriyle alan hesaplayan, sanal Bilgi() metodunu ezen ve çizilebilen üçgen sınıfı (Lab Görevi 1).
    /// </summary>
    public class Ucgen : Sekil, ICizilebilir
    {
        public double Taban { get; set; }
        public double Yukseklik { get; set; }

        public Ucgen(double taban, double yukseklik) : base("Üçgen")
        {
            Taban = taban;
            Yukseklik = yukseklik;
        }

        /// <summary>
        /// Üçgen alanı formülü: (Taban * Yükseklik) / 2
        /// </summary>
        public override double Alan()
        {
            return (Taban * Yukseklik) / 2.0;
        }

        /// <summary>
        /// Temel sınıftaki sanal Bilgi() metodunu taban ve yükseklik detaylarını gösterecek şekilde ezer (override).
        /// </summary>
        public override void Bilgi()
        {
            Console.WriteLine($"{Ad} (Taban:{Taban}, Yükseklik:{Yukseklik}) - Alan: {Alan():F2}");
        }

        /// <summary>
        /// Üçgenin sembolik çizim çıktısı.
        /// </summary>
        public void Ciz()
        {
            Console.WriteLine("/\\ (üçgen çiziliyor)");
        }
    }
}
