namespace Hafta10_Odev_DepoKisiti
{
    /// <summary>
    /// where T : class kısıtına sahip Depo sınıfını özel referans tipiyle test etmek için kullanılan Kitap sınıfı.
    /// </summary>
    public class Kitap
    {
        public string Ad { get; set; }
        public string Yazar { get; set; }
        public int SayfaSayisi { get; set; }

        public Kitap(string ad, string yazar, int sayfaSayisi)
        {
            Ad = ad;
            Yazar = yazar;
            SayfaSayisi = sayfaSayisi;
        }

        public override string ToString()
        {
            return $"{Ad} - {Yazar} ({SayfaSayisi} syf.)";
        }
    }
}
