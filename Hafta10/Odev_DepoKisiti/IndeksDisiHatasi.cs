using System;

namespace Hafta10_Odev_DepoKisiti
{
    /// <summary>
    /// Depo üzerinde geçersiz bir indeksle erişim veya silme denendiğinde fırlatılan özel istisna sınıfı.
    /// </summary>
    public class IndeksDisiHatasi : Exception
    {
        public IndeksDisiHatasi(string mesaj) : base(mesaj)
        {
        }
    }
}
