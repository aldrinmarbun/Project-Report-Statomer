using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.App_Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewInvoiceB
{

    public class IndexModel : PageModel
    {
		private readonly ReportContext _context;
		public IndexModel(ReportContext context){
			_context = context;
		}
		public string Base64Str = "";
		public string Title = "";
		public void OnGet(string InvoiceId) {
			if (InvoiceId != null) {
				if (DataProcessing.updateInvoiceMetadata(this._context, InvoiceId) == 200) {
					this.Base64Str = Convert.ToBase64String(this.GetPDF(InvoiceId));
					this.Title = "Customer Invoice - " + InvoiceId;
				}

			}
		}


		public byte[] GetPDF(string InvoiceId)
		{
			// string url = "/Report_Production/" + "CustomerInvoiceTemplate";
			string url = ReportURI.ReportUriDictionary["Invoice"];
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
