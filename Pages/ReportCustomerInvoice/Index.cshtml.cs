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
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Report.Pages.ReportCustomerInvoice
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

        public IList<CustInvoice> CustInvoice{ get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.CustInvoice != null)
            {
                CustInvoice = await _context.CustInvoice.ToListAsync();
            }
        }

        public ActionResult OnPostData()
        {
            ByDSync byDSync = new ByDSync(_context);

            tanggalDari2 = !string.IsNullOrEmpty(Request.Form["dariTanggal2"]) ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            tanggalSampai2 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal2"]) ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            //tanggalDari2 = Request.Form["dariTanggal2"] != "" ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            //tanggalSampai2 = Request.Form["sampaiTanggal2"] != "" ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;
            //kodeCustomer2 = Request.Form["kodeCustomer2"];

            string action = Request.Form["action"];

            if (action == "UpdateData")
            {
                Task tUom = byDSync.getUOMfromSAP();
                tUom.Wait();
            }
            else if (tanggalDari2.ToString() != "1/1/0001" || tanggalSampai2.ToString() != "12/31/9999")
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

                string cntData = byDSync.UpdateCustomerInvoice(tanggalDari2, tanggalSampai2);

                HttpContext.Session.SetString(SessionNotif, cntData);
            }


            //if (tanggalDari2.ToString() != "1/1/0001" || tanggalSampai2.ToString() != "12/31/9999")
            //{
            //    if (tanggalDari2 == DateOnly.MaxValue)
            //    {
            //        ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
            //        return null;
            //    }
            //    if (tanggalSampai2 == DateOnly.MaxValue)
            //    {
            //        ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
            //        return null;
            //    }
            //    HttpContext.Session.SetString(SessionTglDari, tanggalDari2.ToString());
            //    HttpContext.Session.SetString(SessionTglSampai, tanggalSampai2.ToString());

            //    if (HttpContext.Session.GetString(SessionTglDari) != null)
            //    { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari)); }
            //    if (HttpContext.Session.GetString(SessionTglSampai) != null)
            //    { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai)); }

            //    string cntData = byDSync.UpdateCustomerInvoice(tanggalDari2, tanggalSampai2);

            //    HttpContext.Session.SetString(SessionNotif, cntData);

            //    //if (cntData != "empty")
            //    //{
            //    //    ViewData["WarningMessage"] = cntData;
            //    //    return null;
            //    //}
            //}
            return LocalRedirect("/ReportCustomerInvoice");
        }
    }

}
