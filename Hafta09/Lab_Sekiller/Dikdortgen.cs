using System;

namespace Hafta9_Sekiller
{
    /// <summary>
    /// En ve boy bilgileriyle alan hesaplayan, sanal Bilgi() metodunu ezen ve çizilebilen dikdörtgen sınıfı.
    /// </summary>
    public class Dikdortgen : Sekil, ICizilebilir
    {
        public double En { get; set; }
        public double Boy { get; set; }

        public Dikdortgen(double en, double boy) : base("Dikdörtgen")
        {
            En = en;
            Boy = boy;
        }

        /// <summary>
        /// Dikdörtgen alanı formülü: En * Boy
        /// </summary>
        public override double Alan()
        {
            return En * Boy;
        }

        /// <summary>
        /// Temel sınıftaki sanal Bilgi() metodunu boyut detaylarını da gösterecek şekilde ezer (override).
        /// </summary>
        public override void Bilgi()
        {
            Console.WriteLine($"{Ad} ({En}x{Boy}) - Alan: {Alan():F2}");
        }

        /// <summary>
        /// Dikdörtgenin sembolik çizim çıktısı.
        /// </summary>
        public void Ciz()
        {
            Console.WriteLine("[] (dikdörtgen çiziliyor)");
        }
    }
}
