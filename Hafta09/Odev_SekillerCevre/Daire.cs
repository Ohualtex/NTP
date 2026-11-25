using System;

namespace Hafta9_Odev_SekillerCevre
{
    /// <summary>
    /// Yarıçap üzerinden alan (π * r²) ve çevre (2 * π * r) hesaplayan daire sınıfı.
    /// </summary>
    public class Daire : Sekil, ICizilebilir
    {
        public double YariCap { get; set; }

        public Daire(double r) : base("Daire")
        {
            YariCap = r;
        }

        public override double Alan()
        {
            return Math.PI * YariCap * YariCap;
        }

        public override double Cevre()
        {
            return 2 * Math.PI * YariCap;
        }

        public void Ciz()
        {
            Console.WriteLine("O (daire çiziliyor)");
        }
    }
}
