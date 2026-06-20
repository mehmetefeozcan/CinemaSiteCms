using System;
using System.Collections.Generic;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;

namespace CinemaSiteCms
{
    public partial class _Default : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblBaslik;
        protected global::System.Web.UI.WebControls.Literal ltrIcerik;
        protected global::System.Web.UI.WebControls.Image imgSayfa;
        protected global::System.Web.UI.WebControls.Repeater rptFilmler;

        private SayfaIslemleri sayfaIslemleri = new SayfaIslemleri();
        private FilmIslemleri filmIslemleri = new FilmIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                AnasayfaGetir();
                FilmleriGetir();
            }
        }

        private void AnasayfaGetir()
        {
            Sayfa sayfa = sayfaIslemleri.IdIleGetir(1);

            if (sayfa == null)
            {
                lblBaslik.Text = "CinemaSite Sinemaları";
                ltrIcerik.Text = "Ana sayfa içeriği bulunamadı.";
                imgSayfa.Visible = false;
                return;
            }

            lblBaslik.Text = sayfa.Baslik;
            ltrIcerik.Text = sayfa.IcerikMetni;
            if (sayfa.ResimVarMi())
            {
                imgSayfa.ImageUrl = ResolveUrl("~/" + sayfa.ResimYolu);
                imgSayfa.Visible = true;
            }
            else
            {
                imgSayfa.Visible = false;
            }
        }

        private void FilmleriGetir()
        {
            List<Film> filmler = filmIslemleri.SonUcuGetir();
            rptFilmler.DataSource = filmler;
            rptFilmler.DataBind();
        }
    }
}