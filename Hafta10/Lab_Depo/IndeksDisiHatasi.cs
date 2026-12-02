using System;

namespace Hafta10_Depo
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
