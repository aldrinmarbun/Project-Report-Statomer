using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;
using TaxIdnProject.SSRS;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using TaxIdnProject.App_Data;


namespace TaxIdnProject.Pages.PreviewSalesDetail
{
    public class IndexModel : PageModel
    {
        public string Base64Str = "";
        public string Title = "";

        public void OnGet(string Group, string Curr, DateTime FromDate, DateTime ToDate)
        {
            if (FromDate != null && ToDate != null)
            {
                this.Base64Str = Convert.ToBase64String(this.GetPDFSales(Group, Curr, FromDate, ToDate));
                this.Title = FromDate.Month == ToDate.Month && FromDate.Year == ToDate.Year
                    ? "Sales Report Detail " + FromDate.ToString("MMM yyyy")
                    : "Sales Report Detail " + FromDate.ToString("MMM yyyy") + " - " + ToDate.ToString("MMM yyyy");
            }
            //string fName = FromDate.Year == ToDate.Year
            //             ? String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM yyyy"))
            //             : String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM yyyy"));

        }

        public static byte[] MergePdf(List<byte[]> pdfs)
        {
            List<PdfSharp.Pdf.PdfDocument> lstDocuments = new List<PdfSharp.Pdf.PdfDocument>();
            foreach (var pdf in pdfs)
            {
                lstDocuments.Add(PdfReader.Open(new MemoryStream(pdf), PdfDocumentOpenMode.Import));
            }

            using (PdfSharp.Pdf.PdfDocument outPdf = new PdfSharp.Pdf.PdfDocument())
            {
                for (int i = 1; i <= lstDocuments.Count; i++)
                {
                    foreach (PdfSharp.Pdf.PdfPage page in lstDocuments[i - 1].Pages)
                    {
                        outPdf.AddPage(page);
                    }
                }

                MemoryStream stream = new MemoryStream();
                outPdf.Save(stream, false);
                byte[] bytes = stream.ToArray();

                return bytes;
            }
        }


        public byte[] GetPDFSales(string Group, string Curr, DateTime FromDate, DateTime ToDate)
        {
            string url = "";
            string url_offgrade = "";
            if (Curr == "USD")
            {
                if (Group.Equals("Cust"))
                {
                    //url = "/Report_Production/" + "Sales Report Detail - Customer USD";
                    url = ReportURI.ReportUriDictionary["SalesDetailCustomerUSD"];
                    //url_offgrade = "/Report_Production/" + "Sales Report Detail Offgrade - Customer USD";
                    url_offgrade = ReportURI.ReportUriDictionary["SalesOffGradeCustomerUSD"];
                }
                else if (Group.Equals("InvID"))
                {
                    //url = "/Report_Production/" + "Sales Report Detail - Invoice USD";
                    url = ReportURI.ReportUriDictionary["SalesDetailInvoiceUSD"];
                    //url_offgrade = "/Report_Production/" + "Sales Report Detail OffGrade - Invoice USD";
                    url_offgrade = ReportURI.ReportUriDictionary["SalesOffGradeInvoiceUSD"];
                }
            }
            else if (Curr == "IDR")
            {
                if (Group.Equals("Cust")) 
                {
                    //url = "/Report_Production/" + "Sales Report Detail - Customer IDR";
                    url = ReportURI.ReportUriDictionary["SalesDetailCustomerIDR"];
                    //url_offgrade = "/Report_Production/" + "Sales Report Detail Offgrade - Customer IDR";
                    url_offgrade = ReportURI.ReportUriDictionary["SalesOffGradeCustomerIDR"];
                }
                else if (Group.Equals("InvID"))
                {
                    //url = "/Report_Production/" + "Sales Report Detail - Invoice IDR";
                    url = ReportURI.ReportUriDictionary["SalesDetailInvoiceIDR"];
                    //url_offgrade = "/Report_Production/" + "Sales Report Detail OffGrade - Invoice IDR";
                    url_offgrade = ReportURI.ReportUriDictionary["SalesOffGradeInvoiceIDR"];
                }
            }
            Dictionary<string, object> param2 = new Dictionary<string, object>() {
                {"FromDate",FromDate},
                {"ToDate",ToDate}
            };

            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param2);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            Task<byte[]> pdfBytesTask2;
            byte[] pdfBytes2;
            List<byte[]> byteArrayList;
            if (!url_offgrade.Equals("") || url_offgrade == null)
            {
                //If Offgrade Report Link Exist
                pdfBytesTask2 = SSRSDownloader.GenerateSSRSReportV2(url_offgrade, param2);
                pdfBytesTask2.Wait();
                pdfBytes2 = pdfBytesTask2.Result;
                byteArrayList = new List<byte[]>()
                {
                    pdfBytes, pdfBytes2
                };
                return MergePdf(byteArrayList);
            }
            else
            {
                //If Offgrade Report Link Doesn't Exist
                return pdfBytes;
            }
        }
    }
}
