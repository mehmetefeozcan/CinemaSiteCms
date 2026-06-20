using System;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;

namespace CinemaSiteCms
{
    public partial class FilmDetay : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblBaslik;
        protected global::System.Web.UI.WebControls.Label lblTarih;
        protected global::System.Web.UI.WebControls.Label lblTur;
        protected global::System.Web.UI.WebControls.Label lblSure;
        protected global::System.Web.UI.WebControls.Literal ltrIcerik;
        protected global::System.Web.UI.WebControls.Image imgFilm;

        private FilmIslemleri filmIslemleri = new FilmIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FilmGetir();
            }
        }

        private void FilmGetir()
        {
            int id;

            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("Filmler.aspx");
                return;
            }

            Film film = filmIslemleri.IdIleGetir(id);

            if (film == null || !film.Aktif)
            {
                lblBaslik.Text = "Film Bulunamadı";
                lblTarih.Text = "";
                ltrIcerik.Text = "Aradığınız film bulunamadı veya vizyondan kaldırıldı.";
                imgFilm.Visible = false;
                lblTur.Text = "";
                lblSure.Text = "";
                return;
            }

            lblBaslik.Text = film.Baslik;
            lblTarih.Text = film.Tarih.ToString("dd.MM.yyyy");
            ltrIcerik.Text = film.IcerikMetni;
            lblTur.Text = film.Tur;
            lblSure.Text = film.Sure;

            if (film.ResimVarMi())
            {
                imgFilm.ImageUrl = ResolveUrl("~/" + film.ResimYolu);
                imgFilm.Visible = true;
            }
            else
            {
                imgFilm.Visible = false;
            }
        }
    }
}
