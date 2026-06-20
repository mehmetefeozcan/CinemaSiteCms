using System.Collections.Generic;
using System.Data.SqlClient;
using CinemaSiteCms.Model;

namespace CinemaSiteCms.Veri
{
    public class SayfaIslemleri
    {
        public Sayfa IdIleGetir(int id)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand("SELECT Id, Baslik, Icerik, ResimYolu FROM Sayfalar WHERE Id=@Id", baglanti))
            {
                komut.Parameters.AddWithValue("@Id", id);
                baglanti.Open();

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return new Sayfa((int)dr["Id"], dr["Baslik"].ToString(), dr["Icerik"].ToString(), dr["ResimYolu"].ToString());
                }
            }
        }

        public List<Sayfa> TumunuGetir()
        {
            List<Sayfa> sayfalar = new List<Sayfa>();

            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand("SELECT Id, Baslik, Icerik, ResimYolu FROM Sayfalar ORDER BY Id", baglanti))
            {
                baglanti.Open();

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        sayfalar.Add(new Sayfa((int)dr["Id"], dr["Baslik"].ToString(), dr["Icerik"].ToString(), dr["ResimYolu"].ToString()));
                    }
                }
            }

            return sayfalar;
        }

        public void Guncelle(Sayfa sayfa)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(@"UPDATE Sayfalar
                                                      SET Baslik=@Baslik,
                                                          Icerik=@Icerik,
                                                          ResimYolu=@ResimYolu
                                                      WHERE Id=@Id", baglanti))
            {
                komut.Parameters.AddWithValue("@Baslik", sayfa.Baslik);
                komut.Parameters.AddWithValue("@Icerik", sayfa.IcerikMetni);
                komut.Parameters.AddWithValue("@ResimYolu", sayfa.ResimYolu ?? "");
                komut.Parameters.AddWithValue("@Id", sayfa.Id);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }
    }
}
