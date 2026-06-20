using System;

namespace CinemaSiteCms.Model
{
    public class Film : Icerik
    {
        public string Ozet { get; set; }
        public DateTime Tarih { get; set; }
        public bool Aktif { get; set; }
        public string Tur { get; set; }
        public string Sure { get; set; }

        public Film()
        {
            Ozet = "";
            Tarih = DateTime.Today;
            Aktif = true;
            Tur = "";
            Sure = "";
        }

        public Film(int id, string baslik, string ozet, string icerikMetni, DateTime tarih, string resimYolu, bool aktif, string tur, string sure)
            : base(id, baslik, icerikMetni, resimYolu)
        {
            Ozet = ozet;
            Tarih = tarih;
            Aktif = aktif;
            Tur = tur;
            Sure = sure;
        }
    }
}
