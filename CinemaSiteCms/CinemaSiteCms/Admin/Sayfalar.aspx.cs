using System;
using CinemaSiteCms.Veri;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class Sayfalar : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptSayfalar;

        private SayfaIslemleri sayfaIslemleri = new SayfaIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuvenlik.GirisGerekli();

            if (!IsPostBack)
            {
                SayfalariBagla();
            }
        }

        private void SayfalariBagla()
        {
            rptSayfalar.DataSource = sayfaIslemleri.TumunuGetir();
            rptSayfalar.DataBind();
        }
    }
}
