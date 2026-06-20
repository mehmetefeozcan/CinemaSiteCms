using System;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;

namespace CinemaSiteCms
{
    public partial class Hakkimizda : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblBaslik;
        protected global::System.Web.UI.WebControls.Literal ltrIcerik;
        protected global::System.Web.UI.WebControls.Image imgSayfa;

        private SayfaIslemleri sayfaIslemleri = new SayfaIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                SayfaYukle();
            }
        }

        private void SayfaYukle()
        {
            Sayfa sayfa = sayfaIslemleri.IdIleGetir(2);

            if (sayfa == null)
            {
                lblBaslik.Text = "Hakkımızda";
                ltrIcerik.Text = "Hakkımızda içeriği henüz girilmemiştir.";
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
    }
}
