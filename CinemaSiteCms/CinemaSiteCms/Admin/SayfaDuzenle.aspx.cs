using System;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class SayfaDuzenle : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Panel pnlMesaj;
        protected global::System.Web.UI.WebControls.Literal ltrMesaj;
        protected global::System.Web.UI.WebControls.HiddenField hfId;
        protected global::System.Web.UI.WebControls.HiddenField hfResimYolu;
        protected global::System.Web.UI.WebControls.TextBox txtBaslik;
        protected global::System.Web.UI.WebControls.TextBox txtIcerik;
        protected global::System.Web.UI.WebControls.Image imgMevcut;
        protected global::System.Web.UI.WebControls.FileUpload fuResim;
        protected global::System.Web.UI.WebControls.Button btnKaydet;

        private SayfaIslemleri sayfaIslemleri = new SayfaIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuvenlik.GirisGerekli();

            if (!IsPostBack)
            {
                SayfaYukle();
            }
        }

        private void SayfaYukle()
        {
            int id;

            if (!int.TryParse(Request.QueryString["id"], out id))
            {
                Response.Redirect("Sayfalar.aspx");
                return;
            }

            Sayfa sayfa = sayfaIslemleri.IdIleGetir(id);

            if (sayfa == null)
            {
                Response.Redirect("Sayfalar.aspx");
                return;
            }

            hfId.Value = sayfa.Id.ToString();
            hfResimYolu.Value = sayfa.ResimYolu;
            txtBaslik.Text = sayfa.Baslik;
            txtIcerik.Text = sayfa.IcerikMetni;
            if (sayfa.ResimVarMi())
            {
                imgMevcut.ImageUrl = ResolveUrl("~/" + sayfa.ResimYolu);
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
                string resimYolu = DosyaYukleme.ResimYukle(fuResim, hfResimYolu.Value);

                Sayfa sayfa = new Sayfa
                {
                    Id = int.Parse(hfId.Value),
                    Baslik = txtBaslik.Text.Trim(),
                    IcerikMetni = txtIcerik.Text,
                    ResimYolu = resimYolu
                };

                sayfaIslemleri.Guncelle(sayfa);
                hfResimYolu.Value = resimYolu;
                imgMevcut.ImageUrl = ResolveUrl("~/" + resimYolu);
                imgMevcut.Visible = !string.IsNullOrEmpty(resimYolu);

                pnlMesaj.CssClass = "message";
                pnlMesaj.Visible = true;
                ltrMesaj.Text = "Sayfa içeriği başarıyla güncellendi.";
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
