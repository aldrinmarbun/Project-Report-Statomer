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

namespace Report.Pages.ReportJournal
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

        public IList<PLContainer> PLContainer { get;set; } = default!;

        //public async Task OnGetAsync()
        //{
        //    if (HttpContext.Session.GetString(SessionGLAcc) != null)
        //    { GLAccString = HttpContext.Session.GetString(SessionGLAcc); }
        //    //if (HttpContext.Session.GetString(SessionTglDari) != null)
        //    //{ tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
        //    //if (HttpContext.Session.GetString(SessionTglSampai) != null)
        //    //{ tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
        //    //if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
        //    //{ kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }

        //    if (_context.PLContainer != null)
        //    {
        //        //if (tanggalDariString != null && tanggalSampaiString != null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.TANGGAL_FAKTUR >= tanggalDariString && a.TANGGAL_FAKTUR <= tanggalSampaiString).ToListAsync();
        //        //else if (kodeCustomerString != null || kodeCustomerString != "" && tanggalDariString == null && tanggalSampaiString == null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.NAMA.Contains(kodeCustomer)).ToListAsync();
        //        //else if (kodeCustomerString != null || kodeCustomerString != "" && tanggalDariString != null && tanggalSampaiString != null)
        //        //    PLContainer = await _context.PLContainer.Where(a => a.NAMA.Contains(kodeCustomer) && a.TANGGAL_FAKTUR >= tanggalDariString && a.TANGGAL_FAKTUR <= tanggalSampaiString).ToListAsync();
        //        //else
        //        //    PLContainer = await _context.PLContainer.Where(a => a.isMasukan == false).ToListAsync();
        //        PLContainer = await _context.PLContainer
        //            //.Where(a => a.ChartOfAccountsItemCode == GLAccString)
        //            .OrderBy(a => a.ID)
        //            .ToListAsync();
        //    }
        //}

        public async Task OnGetAsync()
        {
            if (HttpContext.Session.GetString(SessionGLAcc) != null)
            {
                GLAccString = HttpContext.Session.GetString(SessionGLAcc);
            }

            if (_context.PLContainer != null)
            {
                var groupedData = await _context.PLContainer
                    //.Where(a => a.ChartOfAccountsItemCode == GLAccString)
                    .GroupBy(a => new { a.ChartOfAccountsItemCode, a.ChartOfAccountsItemCodeText, a.Currency })
                    .Select(g => new PLContainer
                    {
                        ChartOfAccountsItemCode = g.Key.ChartOfAccountsItemCode,
                        ChartOfAccountsItemCodeText = g.Key.ChartOfAccountsItemCodeText,
                        Currency = g.Key.Currency,
                        LocalCurrencyAmount = g.Sum(x => x.LocalCurrencyAmount)
                    })
                    .ToListAsync();

                PLContainer = groupedData;
            }
        }


        public ActionResult OnGetData(int? ID)
        {
            if (ID == null || _context.PLContainer == null)
            {
                return null;
            }
            ByDSync byDSync = new ByDSync(_context);



            return LocalRedirect("/Index");
        }

        public ActionResult OnPostData()
        {
            ByDSync byDSync = new ByDSync(_context);

            //tanggalDari1 = Request.Form["dariTanggal"] != "" ? DateOnly.Parse(Request.Form["dariTanggal"]) : DateOnly.MinValue;
            //tanggalSampai1 = Request.Form["sampaiTanggal"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal"]) : DateOnly.MaxValue;
            //kodeCustomer1 = Request.Form["kodeCustomer"];

            //tanggalDari2 = Request.Form["dariTanggal2"] != "" ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            //tanggalSampai2 = Request.Form["sampaiTanggal2"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            //kodeCustomer2 = Request.Form["kodeCustomer2"];

            //tanggalDari3 = Request.Form["dariTanggal3"] != "" ? DateOnly.Parse(Request.Form["dariTanggal3"]) : DateOnly.MinValue;
            //tanggalSampai3 = Request.Form["sampaiTanggal3"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal3"]) : DateOnly.MaxValue;
            //kodeCustomer3 = Request.Form["kodeCustomer3"];

            FilterGLAcc = Request.Form["GLNumber"] != "" ? Request.Form["GLNumber"] : "0";

            if (FilterGLAcc.ToString() != "0")
            {
                if (FilterGLAcc == "0")
                {
                    ViewData["WarningMessage"] = "Harap isi filter GL untuk menghindari overload data!";
                    return null;
                }

                HttpContext.Session.SetString(SessionGLAcc, FilterGLAcc.ToString());

                if (HttpContext.Session.GetString(SessionGLAcc) != null)
                { GLAccString = HttpContext.Session.GetString(SessionGLAcc); }
                //if (HttpContext.Session.GetString(SessionTglSampai) != null)
                //{ tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
                //if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
                //{ kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }

                string cntData = byDSync.populateReportPL(GLAccString);

                HttpContext.Session.SetString(SessionNotif, cntData);

                //if (cntData != "empty")
                //{
                //    ViewData["WarningMessage"] = cntData;
                //    return null;
                //}
            }
            return LocalRedirect("/ReportJournal");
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
