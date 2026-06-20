using System;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class Login : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.TextBox txtKullaniciAdi;
        protected global::System.Web.UI.WebControls.TextBox txtSifre;
        protected global::System.Web.UI.WebControls.Button btnGiris;
        protected global::System.Web.UI.WebControls.Panel pnlMesaj;
        protected global::System.Web.UI.WebControls.Literal ltrMesaj;

        private KullaniciIslemleri kullaniciIslemleri = new KullaniciIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && AdminGuvenlik.GirisYapildiMi())
            {
                Response.Redirect("Default.aspx");
            }
        }

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            Kullanici kullanici = kullaniciIslemleri.GirisKontrol(txtKullaniciAdi.Text.Trim(), txtSifre.Text);

            if (kullanici == null)
            {
                pnlMesaj.Visible = true;
                ltrMesaj.Text = "Kullanıcı adı veya şifre hatalı.";
                return;
            }

            Session["AdminKullanici"] = kullanici.KullaniciAdi;
            Response.Redirect("Default.aspx");
        }
    }
}
