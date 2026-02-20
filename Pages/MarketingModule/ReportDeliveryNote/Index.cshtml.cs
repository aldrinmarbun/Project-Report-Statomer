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
using TaxIdnProject.InternalService;
using Microsoft.AspNetCore.Session;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Report.Pages.ReportDeliveryNote
{
    public class IndexModel : PageModel
    {
        [TempData]
        public string WarningMessage { get; set; }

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
        private readonly UniversalLockSevice _uls;

        public IndexModel(ReportContext context, UniversalLockSevice uls)
        {
            _context = context;
            _uls = uls;
        }

        public IList<DeliveryNote> DeliveryNote{ get;set; } = default!;

        public IList<P_DeliveryNote> P_DeliveryNote { get; set; } = default!;

        public ReportContext _GetContext { get { return _context; } }

        public async Task OnGetAsync(DateTime? FromDate, DateTime? ToDate, string? namaCustomer)
        {
            if (HttpContext.Session.GetString(SessionTglDari) != null)
            { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
            if (HttpContext.Session.GetString(SessionTglSampai) != null)
            { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
            if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
            { kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }
            if (_context.DeliveryNote != null)
            {
                //DeliveryNote = await _context.DeliveryNote.ToListAsync();
                if (FromDate != null && ToDate != null && (namaCustomer == "" || namaCustomer == null) )
                {
                    DeliveryNote = await _context.DeliveryNote
                        .Where(a => a.SP_StartDateTime >= FromDate && a.SP_StartDateTime < ToDate.Value.AddDays(1))
                        .OrderBy(a => a.ID)
                        .ToListAsync();
                }
                else if (namaCustomer != null)
                {
                    DeliveryNote = await _context.DeliveryNote
                        .Where(a => a.SP_StartDateTime >= FromDate && a.SP_StartDateTime <= ToDate && a.PRPName_FormattedName.Contains(namaCustomer))
                        .OrderBy(a => a.ID)
                        .ToListAsync();
                }
            }
        }

        //public async Task OnGetViewData(DateTime? FromDate, DateTime? ToDate, string? namaCustomer)
        //{
        //    if (_context.DeliveryNote != null)
        //    {
        //        //DeliveryNote = await _context.DeliveryNote.ToListAsync();
        //        if (FromDate != null && ToDate != null)
        //        {
        //            DeliveryNote = await _context.DeliveryNote
        //                .Where(a => a.SP_StartDateTime >= FromDate && a.SP_StartDateTime <= ToDate)
        //                .OrderBy(a => a.ID)
        //                .ToListAsync();
        //        }
        //        else if (namaCustomer != null)
        //        {
        //            DeliveryNote = await _context.DeliveryNote
        //                .Where(a => a.SP_StartDateTime >= FromDate && a.SP_StartDateTime <= ToDate && a.PRPName_FormattedName.Contains(namaCustomer))
        //                .OrderBy(a => a.ID)
        //                .ToListAsync();
        //        }
        //    }
        //}

        public IActionResult OnPostDeleteData(string DeliveryNoteID)
        {
            WarningMessage = DataProcessing.deleteDeliveryNote(_context, DeliveryNoteID);
            return LocalRedirect("/MarketingModule/ReportDeliveryNote");
        }

        public IActionResult OnPostClearSession()
        {
            HttpContext.Session.Clear();
            return RedirectToPage();
        }

        public JsonResult OnGetDeliveryNoteItem(string id)
        {
            var header = _context.P_DeliveryNoteContext.Where(a => a.DeliverNoteID == id).ToList();
            var item = _context.P_DeliveryNoteItemContext.Where(x => x.DeliveryNoteID == id).ToList();
            return new JsonResult(new { header,item });
        }

        public ActionResult OnPostData(DateTime FromDate,DateTime ToDate, string namaCustomer)
        {
            ByDSync byDSync = new ByDSync(_context);

            tanggalDari2 = Request.Form["dariTanggal2"] != "" ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            tanggalSampai2 = Request.Form["sampaiTanggal2"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            //kodeCustomer2 = Request.Form["kodeCustomer2"];


            if (tanggalDari2 != DateOnly.MinValue || tanggalSampai2 != DateOnly.MaxValue )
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
                if (namaCustomer != null)
                {
                    HttpContext.Session.SetString(SessionKdeCustomer, namaCustomer.ToString());
                }

                if (HttpContext.Session.GetString(SessionTglDari) != null)
                { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
                if (HttpContext.Session.GetString(SessionTglSampai) != null)
                { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }
                if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
                { kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }

                string cntData = byDSync.UpdateDeliveryNote(tanggalDari2, tanggalSampai2,_uls);

                HttpContext.Session.SetString(SessionNotif, cntData);
            }
            return LocalRedirect("/MarketingModule/ReportDeliveryNote");
        }
    }

}
