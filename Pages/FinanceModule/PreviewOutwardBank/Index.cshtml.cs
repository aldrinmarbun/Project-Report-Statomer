using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using Report.Models;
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
        public void OnGet(string id, DateTime date)
        {
            OutwardBank data = _context.OutwardBankContext.FirstOrDefault(a => a.OutwardTransferID == id && a.PostingDate == date) ?? null;
            if(data != null)
            {
                data.PrintDate = DateTime.Now;
                _context.Update(data);
                _context.SaveChanges();
            }
            if (id != null)
            {
                this.Base64Str = Convert.ToBase64String(this.GetPDF(id, date));
                this.Title = "Outward Bank - " + id;
            }
        }

        public byte[] GetPDF(string outwardID,DateTime PostingDate)
        {
            //string url = "/Reports_Testing/" + "Outward Bank Transfer_ V1";
            string url = ReportURI.ReportUriDictionary["OutwardBank"];
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["OutwardTransferID"] = outwardID;
            param["PostingDate"] = PostingDate;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
