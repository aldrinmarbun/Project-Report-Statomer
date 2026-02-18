using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Report.Data;
using System.Collections;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.SSRS;

namespace TaxIdnProject.Pages.PreviewSales
{
    public class IndexModel : PageModel
    {
		public string Base64Str = "";
		public string Title = "";

		private readonly ReportContext _context;

		public IndexModel(ReportContext context) {
			this._context = context;
		}

		public void OnGet(string Curr, DateTime FromDate, DateTime ToDate) {
			


			if (FromDate != null && ToDate != null) {
				// Here check
				DataSyncValidator.ValidateInvoiceData(this._context, FromDate, ToDate);

                this.Base64Str = Convert.ToBase64String(this.GetPDFSales(Curr,FromDate,ToDate));
				this.Title = FromDate.Month == ToDate.Month 
					? "Sales Report " + FromDate.ToString("MMM") 
					: "Sales Report " + FromDate.ToString("MMM") + " - " + ToDate.ToString("MMM");
			}
			//string fName = FromDate.Year == ToDate.Year
			//             ? String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM�yyyy"))
			//             : String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM�yyyy"));

		}


		public byte[] GetPDFSales(string Curr, DateTime FromDate, DateTime ToDate)
		{	
			string url = "";
			if (Curr == "USD")
			{
				url = ReportURI.ReportUriDictionary["SalesSummaryUSD"];
			}else if (Curr == "IDR"){
				url = ReportURI.ReportUriDictionary["SalesSummaryIDR"];
			}
			Dictionary<string, object> param2 = new Dictionary<string, object>() {
				{"FromDate",FromDate},
				{"ToDate",ToDate}
			};

			Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param2);
			pdfBytesTask.Wait();
			byte[] pdfBytes = pdfBytesTask.Result;

			return pdfBytes;
		}
	}
}
