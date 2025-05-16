using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.FinanceModule.PreviewOutwardBank
{
    public class IndexModel : PageModel
    {

        private readonly ReportContext _context;
        public IndexModel(ReportContext context)
        {
            _context = context;
        }
        public string Base64Str = "";
        public string Title = "";
        public void OnGet(string id)
        {
            if (id != null)
            {
                this.Base64Str = Convert.ToBase64String(this.GetPDF(id));
                this.Title = "Outward Bank - " + id;
            }
        }

        public byte[] GetPDF(string outwardID)
        {
            //string url = "/Reports_Testing/" + "Outward Bank Transfer_ V1";
            string url = ReportURI.ReportUriDictionary["OutwardBank"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["OutwardTransferID"] = outwardID;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
