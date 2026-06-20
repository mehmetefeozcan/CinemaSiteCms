namespace CinemaSiteCms.Model
{
    public class Sayfa : Icerik
    {
        public Sayfa()
        {
        }

        public Sayfa(int id, string baslik, string icerikMetni, string resimYolu)
            : base(id, baslik, icerikMetni, resimYolu)
        {
        }
    }
}
