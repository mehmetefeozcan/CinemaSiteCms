using System;
using System.Collections.Generic;
using CinemaSiteCms.Model;
using CinemaSiteCms.Veri;

namespace CinemaSiteCms
{
    public partial class Filmler : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Repeater rptFilmler;

        private FilmIslemleri filmIslemleri = new FilmIslemleri();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                FilmleriGetir();
            }
        }

        private void FilmleriGetir()
        {
            List<Film> filmler = filmIslemleri.AktifleriGetir();
            rptFilmler.DataSource = filmler;
            rptFilmler.DataBind();
        }
    }
}
