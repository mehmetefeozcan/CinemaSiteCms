using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CinemaSiteCms.Model;

namespace CinemaSiteCms.Veri
{
    public class FilmIslemleri
    {
        public List<Film> AktifleriGetir()
        {
            return ListeGetir("SELECT Id, Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure FROM Filmler WHERE Aktif=1 ORDER BY Tarih DESC");
        }

        public List<Film> SonUcuGetir()
        {
            return ListeGetir("SELECT TOP 3 Id, Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure FROM Filmler WHERE Aktif=1 ORDER BY Tarih DESC");
        }

        public List<Film> TumunuGetir()
        {
            return ListeGetir("SELECT Id, Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure FROM Filmler ORDER BY Tarih DESC");
        }

        private List<Film> ListeGetir(string sql)
        {
            List<Film> filmler = new List<Film>();

            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(sql, baglanti))
            {
                baglanti.Open();

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        filmler.Add(OkuyucudanFilmOlustur(dr));
                    }
                }
            }

            return filmler;
        }

        public Film IdIleGetir(int id)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand("SELECT Id, Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure FROM Filmler WHERE Id=@Id", baglanti))
            {
                komut.Parameters.AddWithValue("@Id", id);
                baglanti.Open();

                using (SqlDataReader dr = komut.ExecuteReader())
                {
                    if (!dr.Read())
                        return null;

                    return OkuyucudanFilmOlustur(dr);
                }
            }
        }

        public int Ekle(Film film)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(@"INSERT INTO Filmler
                                                      (Baslik, Ozet, Icerik, Tarih, ResimYolu, Aktif, Tur, Sure)
                                                      VALUES
                                                      (@Baslik, @Ozet, @Icerik, @Tarih, @ResimYolu, @Aktif, @Tur, @Sure);
                                                      SELECT SCOPE_IDENTITY();", baglanti))
            {
                ParametreleriEkle(komut, film);
                baglanti.Open();
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }

        public void Guncelle(Film film)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand(@"UPDATE Filmler
                                                      SET Baslik=@Baslik,
                                                          Ozet=@Ozet,
                                                          Icerik=@Icerik,
                                                          Tarih=@Tarih,
                                                          ResimYolu=@ResimYolu,
                                                          Aktif=@Aktif,
                                                          Tur=@Tur,
                                                          Sure=@Sure
                                                      WHERE Id=@Id", baglanti))
            {
                ParametreleriEkle(komut, film);
                komut.Parameters.AddWithValue("@Id", film.Id);

                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        public void Sil(int id)
        {
            using (SqlConnection baglanti = new SqlConnection(Db.BaglantiCumlesi))
            using (SqlCommand komut = new SqlCommand("DELETE FROM Filmler WHERE Id=@Id", baglanti))
            {
                komut.Parameters.AddWithValue("@Id", id);
                baglanti.Open();
                komut.ExecuteNonQuery();
            }
        }

        private void ParametreleriEkle(SqlCommand komut, Film film)
        {
            komut.Parameters.AddWithValue("@Baslik", film.Baslik);
            komut.Parameters.AddWithValue("@Ozet", film.Ozet);
            komut.Parameters.AddWithValue("@Icerik", film.IcerikMetni);
            komut.Parameters.AddWithValue("@Tarih", film.Tarih);
            komut.Parameters.AddWithValue("@ResimYolu", film.ResimYolu ?? "");
            komut.Parameters.AddWithValue("@Aktif", film.Aktif);
            komut.Parameters.AddWithValue("@Tur", film.Tur ?? "");
            komut.Parameters.AddWithValue("@Sure", film.Sure ?? "");
        }

        private Film OkuyucudanFilmOlustur(SqlDataReader dr)
        {
            return new Film(
                (int)dr["Id"],
                dr["Baslik"].ToString(),
                dr["Ozet"].ToString(),
                dr["Icerik"].ToString(),
                (DateTime)dr["Tarih"],
                dr["ResimYolu"].ToString(),
                (bool)dr["Aktif"],
                dr["Tur"].ToString(),
                dr["Sure"].ToString());
        }
    }
}
