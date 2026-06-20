using System.Data.SqlClient;
using CinemaSiteCms.Model;

namespace CinemaSiteCms.Veri
{
    public class KullaniciIslemleri
    {
        public Kullanici GirisKontrol(string kullaniciAdi, string sifre)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(@"SELECT Id, KullaniciAdi, Sifre
                                                      FROM Kullanicilar
                                                      WHERE KullaniciAdi=@KullaniciAdi AND Sifre=@Sifre", baglanti))
            {
                komut.Parameters.AddWithValue("@KullaniciAdi", kullaniciAdi);
                komut.Parameters.AddWithValue("@Sifre", sifre);

                baglanti.Open();

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new Kullanici
                    {
                        Id = (int)dr["Id"],
                        KullaniciAdi = dr["KullaniciAdi"].ToString(),
                        Sifre = dr["Sifre"].ToString()
                    };
                }
            }
        }
    }
}
