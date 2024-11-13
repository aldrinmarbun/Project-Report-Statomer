using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;
using Microsoft.AspNetCore.Session;
using TaxIdnProject.SSRS;

namespace Report.Pages.ReportSales
{
    public class IndexModel : PageModel
    {
        DateOnly tanggalDari1;
        DateOnly tanggalSampai1;
        string kodeCustomer1;
        
        DateOnly tanggalDari2;
        DateOnly tanggalSampai2;
        string kodeCustomer2;

        DateOnly tanggalDari3;
        DateOnly tanggalSampai3;
        string kodeCustomer3;

        string GLAccString;

        DateTime? tanggalDariString;
        DateTime? tanggalSampaiString;
        string? kodeCustomerString;
        

        string? FilterGLAcc;

        private const string SessionGLAcc = "_GLNumber";
        private const string SessionTglDari = "_TglDari";
        private const string SessionTglSampai = "_TglSampai";
        private const string SessionKdeCustomer = "_KodeCustomer";
        private const string SessionNotif = "_cntData";

        private readonly ReportContext _context;

        public IndexModel(ReportContext context)
        {
            _context = context;
        }

        public IList<SalesContainer> SalesContainer { get;set; } = default!;
        public IList<SalesContainer> K65Data { get; set; } = default!;
        public float TotalAmountUSD { get; set; }
        public IList<SalesContainer> K57Data { get; set; } = default!;
        public IList<SalesContainer> K70Data { get; set; } = default!;
        public IList<SalesContainer> OtherData { get; set; } = default!;

        //public ActionResult GetPDF(string invID, string filename)
        //{
        //    string url = "/Reports_Testing/" + "CustomerInvoiceTemplate";
        //    Dictionary<string, string> param = new Dictionary<string, string>();

        //    // Test param
        //    param["InvIDParameter"] = invID;
        //    Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
        //    pdfBytesTask.Wait();
        //    byte[] pdfBytes = pdfBytesTask.Result;

        //    //System.IO.FileStream _FileStream =
        //    //new System.IO.FileStream("2150_FileName.pdf", System.IO.FileMode.Create,
        //    //                        System.IO.FileAccess.Write);
        //    //_FileStream.Write(pdfBytes, 0, pdfBytes.Length);
        //    //_FileStream.Close();

        //    //return File
        //    //Response.Headers.Add("Content-Disposition", "inline; filename="+filename);

        //    return File(pdfBytes, "application/pdf", fileDownloadName: filename);

            public ActionResult OnPostGenerateReportSales(DateTime FromDate, DateTime ToDate)
            {
            //string url = "/Reports_Testing/" + "SalesReportV3";
            //Dictionary<string, string> param = new Dictionary<string, string>();

            //Dictionary<string, object>  param2 = new Dictionary<string, object>() {
            //    {"FromDate",FromDate},
            //    {"ToDate",ToDate}
            //};

            //// Test param
            //Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param2);
            //pdfBytesTask.Wait();
            //byte[] pdfBytes = pdfBytesTask.Result;

            //string fName = FromDate.Year == ToDate.Year
            //             ? String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM yyyy"))
            //             : String.Format("SalesReport-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM yyyy"));

            //return File(pdfBytes, "application/pdf", fileDownloadName: fName);
            return LocalRedirect("/ReportSales");
        }

    }
}
