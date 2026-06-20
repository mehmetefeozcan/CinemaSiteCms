using System;
using System.Globalization;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class FilmDuzenle : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblSayfaBaslik;
        protected global::System.Web.UI.WebControls.Panel pnlMesaj;
        protected global::System.Web.UI.WebControls.Literal ltrMesaj;
        protected global::System.Web.UI.WebControls.HiddenField hfId;
        protected global::System.Web.UI.WebControls.HiddenField hfResimYolu;
        protected global::System.Web.UI.WebControls.TextBox txtBaslik;
        protected global::System.Web.UI.WebControls.TextBox txtOzet;
        protected global::System.Web.UI.WebControls.TextBox txtTarih;
        protected global::System.Web.UI.WebControls.TextBox txtIcerik;
        protected global::System.Web.UI.WebControls.CheckBox chkAktif;
        protected global::System.Web.UI.WebControls.TextBox txtTur;
        protected global::System.Web.UI.WebControls.TextBox txtSure;
        protected global::System.Web.UI.WebControls.Image imgMevcut;
        protected global::System.Web.UI.WebControls.FileUpload fuResim;
        protected global::System.Web.UI.WebControls.Button btnKaydet;

        private FilmIslemleri filmIslemleri = new FilmIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuvenlik.GirisGerekli();

            if (!IsPostBack)
            {
                FilmYukle();
            }
        }

        private void FilmYukle()
        {
            int id;

            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                lblSayfaBaslik.Text = "Yeni Film Ekle";
                txtTarih.Text = DateTime.Today.ToString("dd.MM.yyyy");
                imgMevcut.Visible = false;
                return;
            }

            Film film = filmIslemleri.IdIleGetir(id);

            if (film == null)
            {
                Response.Redirect("Filmler.aspx");
                return;
            }

            lblSayfaBaslik.Text = "Film Düzenle";
            hfId.Value = film.Id.ToString();
            hfResimYolu.Value = film.ResimYolu;
            txtBaslik.Text = film.Baslik;
            txtOzet.Text = film.Ozet;
            txtIcerik.Text = film.IcerikMetni;
            txtTarih.Text = film.Tarih.ToString("dd.MM.yyyy");
            chkAktif.Checked = film.Aktif;
            txtTur.Text = film.Tur;
            txtSure.Text = film.Sure;

            if (film.ResimVarMi())
            {
                imgMevcut.ImageUrl = ResolveUrl("~/" + film.ResimYolu);
                imgMevcut.Visible = true;
            }
            else
            {
                imgMevcut.Visible = false;
            }
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tarih;

                if (!DateTime.TryParseExact(txtTarih.Text.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out tarih))
                    tarih = DateTime.Today;

                string resimYolu = DosyaYukleme.ResimYukle(fuResim, hfResimYolu.Value);

                Film film = new Film
                {
                    Baslik = txtBaslik.Text.Trim(),
                    Ozet = txtOzet.Text.Trim(),
                    IcerikMetni = txtIcerik.Text,
                    Tarih = tarih,
                    ResimYolu = resimYolu,
                    Aktif = chkAktif.Checked,
                    Tur = txtTur.Text.Trim(),
                    Sure = txtSure.Text.Trim()
                };

                if (string.IsNullOrEmpty(hfId.Value))
                {
                    int yeniId = filmIslemleri.Ekle(film);
                    hfId.Value = yeniId.ToString();
                    lblSayfaBaslik.Text = "Film Düzenle";
                }
                else
                {
                    film.Id = int.Parse(hfId.Value);
                    filmIslemleri.Guncelle(film);
                }

                hfResimYolu.Value = resimYolu;
                imgMevcut.ImageUrl = ResolveUrl("~/" + resimYolu);
                imgMevcut.Visible = !string.IsNullOrEmpty(resimYolu);

                pnlMesaj.CssClass = "message";
                pnlMesaj.Visible = true;
                ltrMesaj.Text = "Film başarıyla kaydedildi.";
            }
            catch (Exception ex)
            {
                pnlMesaj.CssClass = "message error";
                pnlMesaj.Visible = true;
                ltrMesaj.Text = "Hata: " + ex.Message;
            }
        }
    }
}
