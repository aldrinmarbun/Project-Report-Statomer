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
using System.Security.Policy;
using TaxIdnProject.SSRS;
using System.Configuration;

namespace Report.Pages.ReportSalesDetail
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

        private readonly IConfiguration _configuration;

        public IndexModel(ReportContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public IList<SalesContainer> Items { get; set; }
        public IList<IGrouping<string, SalesContainer>> GroupedItems { get; set; }

        public async Task OnGetAsync()
        {
            var items = await _context.SalesContainer.ToListAsync();
            //GroupedItems = items.GroupBy(i => i.Item_Description).ToList();
        }

        //public async Task OnGetAsync()
        //{
        //    if (HttpContext.Session.GetString(SessionTglDari) != null)
        //    { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
        //    if (HttpContext.Session.GetString(SessionTglSampai) != null)
        //    { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }

        //    if (_context.SalesContainer != null)
        //    {
        //        if (tanggalDariString != null || tanggalDariString != null)
        //        {
        //            //var groupedData = await _context.SalesContainer
        //            //.Where(a => a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString)
        //            //.OrderBy(a => a.PostingDate == tanggalDariString)
        //            //.ToListAsync();
        //            //SalesContainer = groupedData;
        //            SalesContainer = await _context.SalesContainer.Where(a =>a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString).ToListAsync();
        //            //var Items65 = await _context.SalesContainer.Where(a => a.ItemGroup == "K65" && a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString).ToListAsync();
        //            //K65Data = Items65;
        //            //var Item57 = await _context.SalesContainer.Where(a => a.ItemGroup == "K57" && a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString).ToListAsync();
        //            //K57Data = Item57;
        //            //var Item70 = await _context.SalesContainer.Where(a => a.ItemGroup == "K70" && a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString).ToListAsync();
        //            //K70Data = Item70;
        //            //var OtherItems = await _context.SalesContainer.Where(a => a.ItemGroup != "K65" && a.PostingDate >= tanggalDariString && a.PostingDate <= tanggalSampaiString).ToListAsync();
        //            //OtherData = OtherItems;
        //        }
        //        else
        //        {
        //            //var groupedData = await _context.SalesContainer
        //            //.OrderBy(a => a.PostingDate == tanggalDariString)
        //            //.ToListAsync();
        //            //SalesContainer = groupedData;
        //            SalesContainer = await _context.SalesContainer.ToListAsync();
        //            //var Items65 = await _context.SalesContainer.Where(a => a.ItemGroup == "K65").ToListAsync();
        //            //K65Data = Items65;
        //            //var Item57 = await _context.SalesContainer.Where(a => a.ItemGroup == "K57").ToListAsync();
        //            //K57Data = Item57;
        //            //var Item70 = await _context.SalesContainer.Where(a => a.ItemGroup == "K70").ToListAsync();
        //            //K70Data = Item70;
        //            //var OtherItems = await _context.SalesContainer.Where(a => a.ItemGroup != "K65").ToListAsync();
        //            //OtherData = OtherItems;
        //        }
                
        //    }
        //}


        //public ActionResult OnGetData(int? ID)
        //{
        //    if (ID == null || _context.SalesContainer == null)
        //    {
        //        return null;
        //    }
        //    ByDSync byDSync = new ByDSync(_context);

        //    return LocalRedirect("/Index");
        //}

        public ActionResult OnPostGenerateReport(DateTime FromDate, DateTime ToDate)
        {
            string connectionString = _configuration.GetConnectionString("ReportContext");
            Task<byte[]> excelByteTask = DataProcessing.generateSalesDetailReportV2(connectionString,FromDate,ToDate);
            excelByteTask.Wait();
            byte[] excelBytes = excelByteTask.Result;
            string fName = FromDate.Year == ToDate.Year
                         ? String.Format("SalesReportDetail-{0}_{1}.xlsx", FromDate.ToString("MMM"), ToDate.ToString("MMM yyyy"))
                         : String.Format("SalesReportDetail-{0}_{1}.xlsx", FromDate.ToString("MMM yyyy"), ToDate.ToString("MMM yyyy"));
            return File(excelBytes, "application/vnd.ms-excel", fileDownloadName: fName);
        }

        public ActionResult OnPostData()
        {
            ByDSync byDSync = new ByDSync(_context);

            //tanggalDari1 = Request.Form["dariTanggal"] != "" ? DateOnly.Parse(Request.Form["dariTanggal"]) : DateOnly.MinValue;
            //tanggalSampai1 = Request.Form["sampaiTanggal"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal"]) : DateOnly.MaxValue;
            //kodeCustomer1 = Request.Form["kodeCustomer"];

            tanggalDari2 = Request.Form["dariTanggal2"] != "" ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            tanggalSampai2 = Request.Form["sampaiTanggal2"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            //kodeCustomer2 = Request.Form["kodeCustomer2"];

            //tanggalDari3 = Request.Form["dariTanggal3"] != "" ? DateOnly.Parse(Request.Form["dariTanggal3"]) : DateOnly.MinValue;
            //tanggalSampai3 = Request.Form["sampaiTanggal3"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal3"]) : DateOnly.MaxValue;
            //kodeCustomer3 = Request.Form["kodeCustomer3"];


            if (tanggalDari2.ToString() != "1/1/0001" || tanggalSampai2.ToString() != "12/31/9999")
            {
                if (tanggalDari2 == DateOnly.MaxValue)
                {
                    ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
                    return null;
                }
                if (tanggalSampai2 == DateOnly.MaxValue)
                {
                    ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
                    return null;
                }
                HttpContext.Session.SetString(SessionTglDari, tanggalDari2.ToString());
                HttpContext.Session.SetString(SessionTglSampai, tanggalSampai2.ToString());

                if (HttpContext.Session.GetString(SessionTglDari) != null)
                { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
                if (HttpContext.Session.GetString(SessionTglSampai) != null)
                { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }


                DateTime fromDt = tanggalDari2.ToDateTime(new TimeOnly(0, 0, 0));
                DateTime toDt = tanggalSampai2.ToDateTime(new TimeOnly(23, 59, 59));
                Task<String> taskPopulate = byDSync.populateReportSales2(fromDt, toDt);
                taskPopulate.Wait();

                string cntData = taskPopulate.Result;


                
                HttpContext.Session.SetString(SessionNotif, cntData);

                //if (cntData != "empty")
                //{
                //    ViewData["WarningMessage"] = cntData;
                //    return null;
                //}
            }
            return LocalRedirect("/ReportSales");
        }

        //public IActionResult OnGetCSV()
        //{
        //    ByDSync byDSync = new ByDSync(_context);

        //    MemoryStream stream = new MemoryStream();

        //    byDSync.generateCSV(stream, tanggalDariString, tanggalSampaiString, kodeCustomerString);
        //    stream.Position = 0;

        //    return File(stream, "application/octet-stream", "EFakturOut.csv");
        //    stream.Close();
        //    stream.Dispose();
        //    //PLContainer.Clear();
        //}

    }
}
