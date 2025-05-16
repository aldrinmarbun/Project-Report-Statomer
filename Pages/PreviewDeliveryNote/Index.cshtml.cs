using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewDeliveryNote
{
    public class IndexModel : PageModel
    {
        public string Base64Str = "";
        public string Title = "";
        private readonly ReportContext _context;
		public IndexModel(ReportContext context){
			_context = context;
		}
        public void OnGet(string DeliveryNoteID)
        {
            if (DeliveryNoteID != null)
            {
                int result = DataProcessing.incrementDeliveryNoteFgPrint(this._context,DeliveryNoteID);
                this.Base64Str = Convert.ToBase64String(this.GetPDF(DeliveryNoteID));
                this.Title = "Customer Delivery Note - " + DeliveryNoteID;
            }
        }


        public byte[] GetPDF(string DeliveryNoteID)
        {
            // string url = "/Report_Production/" + "DeliveryNote";
            string url = ReportURI.ReportUriDictionary["DeliveryNote"];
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
