using System.Configuration;

namespace CinemaSiteCms.Veri
{
    public static class Db
    {
        public static string BaglantiCumlesi
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["baglanti"].ConnectionString;
            }
        }
    }
}
