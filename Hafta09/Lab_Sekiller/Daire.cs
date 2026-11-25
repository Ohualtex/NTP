using System;

namespace Hafta9_Sekiller
{
    /// <summary>
    /// Yarıçap bilgisiyle alan hesaplayan ve çizilebilen daire sınıfı.
    /// </summary>
    public class Daire : Sekil, ICizilebilir
    {
        public double YariCap { get; set; }

        public Daire(double r) : base("Daire")
        {
            YariCap = r;
        }

        /// <summary>
        /// Daire alanı formülü: π * r²
        /// </summary>
        public override double Alan()
        {
            return Math.PI * YariCap * YariCap;
        }

        /// <summary>
        /// Dairenin sembolik çizim çıktısı.
        /// </summary>
        public void Ciz()
        {
            Console.WriteLine("O (daire çiziliyor)");
        }
    }
}
