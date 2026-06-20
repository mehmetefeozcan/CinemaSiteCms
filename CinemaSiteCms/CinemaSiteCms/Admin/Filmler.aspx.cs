using System;
using System.Web.UI.WebControls;
using CinemaSiteCms.Veri;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class Filmler : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptFilmler;

        private FilmIslemleri filmIslemleri = new FilmIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuvenlik.GirisGerekli();

            if (!IsPostBack)
            {
                FilmleriBagla();
            }
        }

        private void FilmleriBagla()
        {
            rptFilmler.DataSource = filmIslemleri.TumunuGetir();
            rptFilmler.DataBind();
        }

        protected void rptFilmler_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Sil")
            {
                int id = int.Parse(e.CommandArgument.ToString());
                filmIslemleri.Sil(id);
                FilmleriBagla();
            }
        }
    }
}
