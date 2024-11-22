using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewDeliveryNote
{
    public class IndexModel : PageModel
    {
        public string Base64Str = "";
        public string Title = "";
        public void OnGet(string DeliveryNoteID)
        {
            if (DeliveryNoteID != null)
            {
                this.Base64Str = Convert.ToBase64String(this.GetPDF(DeliveryNoteID));
                this.Title = "Customer Delivery Note - " + DeliveryNoteID;
            }
        }


        public byte[] GetPDF(string DeliveryNoteID)
        {
            string url = "/Reports_Testing/" + "DeliveryNote";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["DeliveryNoteID"] = DeliveryNoteID;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return pdfBytes;
        }
    }
}
