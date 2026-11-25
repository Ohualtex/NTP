using System;

namespace Hafta9_Odev_SekillerCevre
{
    /// <summary>
    /// Üç kenar üzerinden çevre (a + b + c) ve Heron formülüyle alan hesaplayan üçgen sınıfı.
    /// </summary>
    public class Ucgen : Sekil, ICizilebilir
    {
        public double KenarA { get; set; }
        public double KenarB { get; set; }
        public double KenarC { get; set; }

        public Ucgen(double a, double b, double c) : base("Üçgen")
        {
            KenarA = a;
            KenarB = b;
            KenarC = c;
        }

        /// <summary>
        /// Üçgen çevresi: a + b + c
        /// </summary>
        public override double Cevre()
        {
            return KenarA + KenarB + KenarC;
        }

        /// <summary>
        /// Üçgen alanı: Heron formülü u = (a+b+c)/2, Alan = √(u*(u-a)*(u-b)*(u-c))
        /// </summary>
        public override double Alan()
        {
            double u = Cevre() / 2.0;
            double carpim = u * (u - KenarA) * (u - KenarB) * (u - KenarC);
            return carpim > 0 ? Math.Sqrt(carpim) : 0.0;
        }

        public override void Bilgi()
        {
            Console.WriteLine($"{Ad} ({KenarA}-{KenarB}-{KenarC}) - Alan: {Alan():F2}, Çevre: {Cevre():F2}");
        }

        public void Ciz()
        {
            Console.WriteLine("/\\ (üçgen çiziliyor)");
        }
    }
}
