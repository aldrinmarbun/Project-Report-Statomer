using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewInvoiceB
{
    public class IndexModel : PageModel
    {
		public string Base64Str = "";
		public string Title = "";

		public void OnGet(string InvoiceId) {
			if (InvoiceId != null) {
				this.Base64Str = Convert.ToBase64String(this.GetPDF(InvoiceId));
				this.Title = "Customer Invoice - " + InvoiceId;
			}
		}


		public byte[] GetPDF(string InvoiceId)
		{
			string url = "/Reports_Testing/" + "CustomerInvoiceTemplate";
			Dictionary<string, object> param = new Dictionary<string, object>();

			// Test param
			param["InvIDParameter"] = InvoiceId;
			Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
			pdfBytesTask.Wait();
			byte[] pdfBytes = pdfBytesTask.Result;

			return pdfBytes;
		}
	}
}
