using System;
using System.IO;
using System.Web;
using System.Web.UI.WebControls;

namespace CinemaSiteCms.Yardimci
{
    public static class DosyaYukleme
    {
        public static string ResimYukle(FileUpload fileUpload, string mevcutYol)
        {
            if (fileUpload == null || !fileUpload.HasFile)
                return mevcutYol;

            string uzanti = Path.GetExtension(fileUpload.FileName).ToLowerInvariant();

            if (uzanti != ".jpg" && uzanti != ".jpeg" && uzanti != ".png" && uzanti != ".gif")
                throw new InvalidOperationException("Sadece jpg, jpeg, png veya gif dosyası yüklenebilir.");

            string dosyaAdi = Guid.NewGuid().ToString("N") + uzanti;
            string sanalKlasor = "~/images/uploads/";
            string fizikselKlasor = HttpContext.Current.Server.MapPath(sanalKlasor);

            if (!Directory.Exists(fizikselKlasor))
                Directory.CreateDirectory(fizikselKlasor);

            fileUpload.SaveAs(Path.Combine(fizikselKlasor, dosyaAdi));

            return "images/uploads/" + dosyaAdi;
        }
    }
}
