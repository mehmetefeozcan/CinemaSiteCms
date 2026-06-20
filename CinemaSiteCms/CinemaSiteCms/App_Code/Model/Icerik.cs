namespace CinemaSiteCms.Model
{
    public class Icerik
    {
        private string baslik;

        public int Id { get; set; }

        public string Baslik
        {
            get { return baslik; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    baslik = "Başlıksız İçerik";
                else
                    baslik = value.Trim();
            }
        }

        public string IcerikMetni { get; set; }
        public string ResimYolu { get; set; }

        public Icerik()
        {
            IcerikMetni = "";
            ResimYolu = "";
        }

        public Icerik(int id, string baslik, string icerikMetni, string resimYolu)
        {
            Id = id;
            Baslik = baslik;
            IcerikMetni = icerikMetni;
            ResimYolu = resimYolu;
        }

        public bool ResimVarMi()
        {
            return !string.IsNullOrEmpty(ResimYolu);
        }
    }
}
