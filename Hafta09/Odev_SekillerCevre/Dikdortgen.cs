using System;

namespace Hafta9_Odev_SekillerCevre
{
    /// <summary>
    /// En ve boy üzerinden alan (En * Boy) ve çevre (2 * (En + Boy)) hesaplayan dikdörtgen sınıfı.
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

        public override double Alan()
        {
            return En * Boy;
        }

        public override double Cevre()
        {
            return 2 * (En + Boy);
        }

        public override void Bilgi()
        {
            Console.WriteLine($"{Ad} ({En}x{Boy}) - Alan: {Alan():F2}, Çevre: {Cevre():F2}");
        }

        public void Ciz()
        {
            Console.WriteLine("[] (dikdörtgen çiziliyor)");
        }
    }
}
