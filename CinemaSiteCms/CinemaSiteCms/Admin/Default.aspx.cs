using System;
using CinemaSiteCms.Yardimci;

namespace CinemaSiteCms.Admin
{
    public partial class Default : System.Web.UI.Page
    {
        protected global::System.Web.UI.WebControls.Label lblKullanici;
        protected global::System.Web.UI.WebControls.LinkButton lnkCikis;

        protected void Page_Load(object sender, EventArgs e)
        {
            AdminGuvenlik.GirisGerekli();

            if (!IsPostBack)
            {
                lblKullanici.Text = Session["AdminKullanici"].ToString();
            }
        }

        protected void lnkCikis_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Response.Redirect("Login.aspx");
        }
    }
}
