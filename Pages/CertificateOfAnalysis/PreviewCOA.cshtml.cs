using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Buffers.Text;
using System.Text;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class PreviewCOAModel : PageModel
    {
        public string Base64Str = "";
        public string Title = "";
        private readonly ReportContext _context;
        public PreviewCOAModel(ReportContext context)
        {
            _context = context;
        }
        public void OnGet(string COAnum)
        {
            string COAnum_exp = B64Manipulation.DecodeB64URLToB64Base(COAnum);
            string COA_fixed = DecodeFromBase64(COAnum_exp);
            string active = _context.COAArchieveContext.Where(a => a.COAnum == COA_fixed).FirstOrDefault()?.fgActive ?? "n";
            if (COA_fixed != null && active == "y")
            {
                string base64 = _context.COAArchieveContext.Where(a => a.COAnum == COA_fixed).FirstOrDefault()?.pdfData ?? "";
                this.Base64Str = base64;
                //this.Base64Str = Convert.ToBase64String(base64);
                this.Title = "Certificate Of Analysis - " + COA_fixed;
            }
            else
            {
                this.Base64Str = "";
                this.Title = " COA Cannot be shown ";
            }
        }

        public static string DecodeFromBase64(string base64EncodedData)
        {
            // Convert the Base64 encoded input string to a byte array
            byte[] base64EncodedBytes = Convert.FromBase64String(base64EncodedData);

            // Convert the byte array to a regular string
            string decodedString = Encoding.UTF8.GetString(base64EncodedBytes);

            return decodedString;
        }
    }
}
