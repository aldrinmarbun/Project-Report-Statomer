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
using System.Data;
using System.IO;
using Microsoft.Data.SqlClient;
using TaxIdnProject.SSRS;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Policy;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.CodeAnalysis.Differencing;
using TaxIdnProject.InternalService;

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

        public const string SessionGLAcc = "_GLNumber";
        public const string SessionTglDari = "_TglDari";
        public const string SessionTglSampai = "_TglSampai";
        public const string SessionKdeCustomer = "_KodeCustomer";
        public const string SessionNotif = "_cntData";
        public const string Preview = "_view";

        private const string InvoiceReportRender = "http://localhost:14000/ReportServer?%2ftest%2fCustomerInvoiceTemplate&rs:Command=Render&rc:Toolbar=False";
        //private const string InvoiceReportExport = "http://localhost:14000/ReportServer?%2ftest%2fCustomerInvoiceTemplate&rs:Format=PDF&rc:Toolbar=False";
        private const string InvoiceReportExport = "http://localhost:4400/ReportStatomer/Pages/ReportViewer.aspx?%2fReports_Testing%2fCustomerInvoiceTemplate&rs:Format=PDF&rc:Toolbar=False";
        private const string InvIDParameter = "&InvIDParameter=";


		private readonly ReportContext _context;
        private readonly UniversalLockSevice _uls;
        public ReportContext _GetContext { get { return _context; } }

        public IndexModel(ReportContext context, IConfiguration configuration, UniversalLockSevice uls)
        {
            _context = context;
            _configuration = configuration;
            _uls = uls;
        }

        public IList<CustInvoice> CustInvoice { get; set; } = default!;

        public IList<P_CustInvoice> P_CustInvoice { get; set; } = default!;

        public IList<TermHd> TermList { get; set; } = default!;

        public IList<PayType> BankType { get; set; } = default!;

        public DataTable QueryResult { get; private set; }

        public class Link
        {
            public string Message { get; set; }
        }


        private readonly IConfiguration _configuration;

        public async Task OnGetAsync()
        {
            if (_context.CustInvoice != null)
            {
                CustInvoice = await _context.CustInvoice.ToListAsync();
            } 
            if (_context.P_InvoiceContext != null)
            {
                P_CustInvoice = await _context.P_InvoiceContext.ToListAsync();
            }
            if (_context.TermHdContext != null)
            {
                TermList = await _context.TermHdContext.ToListAsync();
            }

            if (_context.PayTypeContext != null)
            {
                BankType = await _context.PayTypeContext.ToListAsync();
                this.BankType = this.BankType.DistinctBy(p => p.BankBranch).ToList();
            }

            if (HttpContext.Session.GetString(SessionTglDari) != null)
            { tanggalDariString = DateTime.Parse(HttpContext.Session.GetString(SessionTglDari));}
            //if (ViewData.Count() != 0 || ViewData["TanggalDari"] != null)
            //{
            //    tanggalDariString = DateTime.Parse(ViewData["TanggalDari"].ToString());
            //}
            if (HttpContext.Session.GetString(SessionTglSampai) != null)
            { tanggalSampaiString = DateTime.Parse(HttpContext.Session.GetString(SessionTglSampai));}
            //if (ViewData.Count() != 0 || ViewData["TanggalSampai"] != null)
            //{
            //    tanggalDariString = DateTime.Parse(ViewData["TanggalSampai"].ToString());
            //}
            if (HttpContext.Session.GetString(SessionKdeCustomer) != null)
            { kodeCustomerString = HttpContext.Session.GetString(SessionKdeCustomer); }
            //if (ViewData.Count() != 0 || ViewData["KodeCustomer"] != null)
            //{
            //    kodeCustomerString = ViewData["KodeCustomer"].ToString();
            //}

            if (_context.P_InvoiceContext != null)
            {
                if (kodeCustomerString != "empty")
                {
                    P_CustInvoice = await _context.P_InvoiceContext
                    .Where(a => a.InvoiceDate >= tanggalDariString && a.InvoiceDate <= tanggalSampaiString && a.CustomerName.Contains(kodeCustomerString))
                    .OrderBy(a => a.InvoiceID)
                    .ToListAsync();
                }
                else
                {
                    P_CustInvoice = await _context.P_InvoiceContext
                    .Where(a => a.InvoiceDate >= tanggalDariString && a.InvoiceDate <= tanggalSampaiString)
                    .OrderBy(a => a.InvoiceID)
                    .ToListAsync();
                }
                
            }
            //string connectionString = _configuration.GetConnectionString("ReportContext");
            //using (SqlConnection conn = new SqlConnection(connectionString))
            //{
            //    conn.Open();
            //    string sqlQuery = @"SELECT i.InvID as InvoiceID,
            //                       i.Date as InvoiceDate,
            //                       i.ip2_FormattedName as custName,
            //                       i.ip2_FormattedPostalAddressDescription as custAddress,
            //                       m.tn_TaxNumberID as NPWP,
            //                       i.cdt_PaymentTermsCode as paymentTermCode,
            //                       i.cdt_PaymentTermsCodeText as paymentTerm,
            //                       i.ip_FormattedName as PLTKINGName,
            //                       i.ip3_FormattedPostalAddressDescription as PLTKINGAddress,
            //                       i.ip_FormattedName as PLFinalDestName,
            //                       i.ip_FormattedPostalAddressDescription as PLFinalDestAddress
            //                FROM CustInvoice as i
            //                LEFT JOIN CustMaster as m
            //                ON i.ip_PartyID = m.InternalID";
            //    SqlDataAdapter dataAdapter = new SqlDataAdapter(sqlQuery, conn);
            //    DataSet ds = new DataSet();
            //    dataAdapter.Fill(ds);
            //    if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            //    {
            //        QueryResult = ds.Tables[0];
            //        conn.Close();
            //    }
            //    else
            //    {
            //        conn.Close();
            //    }
            //}
        }

        public List<PayType> getBank()
        {
            return _context.PayTypeContext.ToList();
        }

        public List<TermHd> getTerm()
        {
            return _context.TermHdContext.ToList();
        }

        public ActionResult GetPDF(string invID,string filename) {
            string url = "/Report_Production/" + "CustomerInvoiceTemplate";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["InvIDParameter"] = invID;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            //System.IO.FileStream _FileStream =
            //new System.IO.FileStream("2150_FileName.pdf", System.IO.FileMode.Create,
            //                        System.IO.FileAccess.Write);
            //_FileStream.Write(pdfBytes, 0, pdfBytes.Length);
            //_FileStream.Close();

            //return File
            //Response.Headers.Add("Content-Disposition", "inline; filename="+filename);

            return File(pdfBytes, "application/pdf", fileDownloadName:filename);
        }

        public ActionResult GetPreview(string invID, string filename)
        {
            string url = "/Report_Production/" + "CustomerInvoiceTemplate";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["InvIDParameter"] = invID;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            return new FileContentResult(pdfBytes, "application/pdf");
        }

        public ActionResult GetPDFV2(string invID)
        {
            string filename = invID + "_CustomerInvoice.pdf";
            string url = "/Report_Production/" + "CustomerInvoiceTemplate";
            Dictionary<string, object> param = new Dictionary<string, object>();

            // Test param
            param["InvIDParameter"] = invID;
            Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
            pdfBytesTask.Wait();
            byte[] pdfBytes = pdfBytesTask.Result;

            //System.IO.FileStream _FileStream =
            //new System.IO.FileStream("2150_FileName.pdf", System.IO.FileMode.Create,
            //                        System.IO.FileAccess.Write);
            //_FileStream.Write(pdfBytes, 0, pdfBytes.Length);
            //_FileStream.Close();

            //return File
            //Response.Headers.Add("Content-Disposition", "inline; filename="+filename);

            return File(pdfBytes, "application/pdf", fileDownloadName: filename);
        }
        protected void btnRedirect_Click(object sender, EventArgs e) {
            string invID = Request.Form["IDInvoiceEdit"];
            string URI = InvoiceReportExport + InvIDParameter + invID;
           
            Response.Redirect(URI);
        }

        public ActionResult OnPostEdit()
        {
            //object sender, EventArgs e
            ByDSync byDSync = new ByDSync(_context, _uls);
            string edit = Request.Form["edit"];

            if (edit == "print")
            {
                // Printing logic
                string invID = Request.Form["IDInvoiceEdit"];
                string URI = InvoiceReportExport + InvIDParameter + invID;

                string fName = invID + "_CustomerInvoice.pdf";
                //this.GetPDF();


                ActionResult f = this.GetPDFV2(invID: invID);
                // Update tally
                byDSync.UpdateInvoicePrint(Request.Form["IDInvoiceEdit"]);

                return f;
            }
            else
            {
                string note = Request.Form["TextContent"];
                string itemnote = Request.Form["ItemTextContent"];
                string idinvoice = Request.Form["IDInvoiceEdit"];
                string signature = Request.Form["Signature"];
                string bank = Request.Form["Bank"];
                string payment_term = Request.Form["PaymentTerm"];
                string bankcode = _context.PayTypeContext.FirstOrDefault(p => p.BankBranch == bank).PayCode;
                string cntdata = byDSync.EditInvoice(note, itemnote, idinvoice, signature, bankcode, payment_term);

                var test = HttpContext.Session.GetString(SessionTglDari);
                HttpContext.Session.SetString(SessionNotif, cntdata);

                return RedirectToPage();
            }
        }

        public IActionResult OnPostView()
        {
            // Parse form/query parameters
            string dariTanggal = Request.Query["dariTanggal3"];
            string sampaiTanggal = Request.Query["sampaiTanggal3"];
            string namaCustomer = Request.Query["namaCustomer"];

            // Parse date range with defaults
            var tanggalDari3 = !string.IsNullOrEmpty(dariTanggal) ? DateOnly.Parse(dariTanggal) : DateOnly.MinValue;
            var tanggalSampai3 = !string.IsNullOrEmpty(sampaiTanggal) ? DateOnly.Parse(sampaiTanggal) : DateOnly.MaxValue;

            // Assign customer code
            var kodeCustomer3 = !string.IsNullOrEmpty(namaCustomer) ? namaCustomer : string.Empty;

            // Warning messages for missing date range
            if (tanggalDari3 == DateOnly.MinValue)
            {
                ViewData["WarningMessage"] = "Tanggal Dari Harap Diisi untuk menghindari overload data!";
            }
            if (tanggalSampai3 == DateOnly.MaxValue)
            {
                ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
            }

            // Save to session
            HttpContext.Session.SetString("SessionTglDari", tanggalDari3.ToString());
            HttpContext.Session.SetString("SessionTglSampai", tanggalSampai3.ToString());
            HttpContext.Session.SetString("SessionKdeCustomer", kodeCustomer3);

            // Convert DateOnly to DateTime for Entity Framework queries
            DateTime tanggalDariDateTime = tanggalDari3.ToDateTime(TimeOnly.MinValue);
            DateTime tanggalSampaiDateTime = tanggalSampai3.ToDateTime(TimeOnly.MaxValue);

            // Retrieve invoice data
            if (_context.P_InvoiceContext != null)
            {
                if (!string.IsNullOrEmpty(kodeCustomer3))
                {
                    P_CustInvoice = _context.P_InvoiceContext
                        .Where(a => a.InvoiceDate >= tanggalDariDateTime &&
                                    a.InvoiceDate <= tanggalSampaiDateTime &&
                                    a.CustomerName.Contains(kodeCustomer3))
                        .OrderBy(a => a.InvoiceID)
                        .ToList(); // Synchronous call
                }
                else
                {
                    P_CustInvoice = _context.P_InvoiceContext
                        .Where(a => a.InvoiceDate >= tanggalDariDateTime &&
                                    a.InvoiceDate <= tanggalSampaiDateTime)
                        .OrderBy(a => a.InvoiceID)
                        .ToList(); // Synchronous call
                }
            }

            // Return appropriate result or page
            return Page();
        }

        public IActionResult OnPostClearSession()
        {
            HttpContext.Session.Clear();
            return RedirectToPage();
        }

        public ActionResult OnPostData(string PaymentTerm, string Bank)
        {
            ByDSync byDSync = new ByDSync(_context, _uls);

            tanggalDari2 = !string.IsNullOrEmpty(Request.Form["dariTanggal2"]) ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            tanggalSampai2 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal2"]) ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue; 
            tanggalDari3 = !string.IsNullOrEmpty(Request.Form["dariTanggal3"]) ? DateOnly.Parse(Request.Form["dariTanggal3"]) : DateOnly.MinValue;
            tanggalSampai3 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal3"]) ? DateOnly.Parse(Request.Form["sampaiTanggal3"]) : DateOnly.MaxValue;
            kodeCustomer3 = !string.IsNullOrEmpty(Request.Form["namaCustomer"]) ? Request.Form["namaCustomer"] : " ";

            string action = Request.Form["action"];
            string edit = Request.Form["edit"];

            string test = PaymentTerm;

            if (action == "UpdateData")
            {
                Task tUom = byDSync.getUOMfromSAP();
                tUom.Wait();
            }
            else if (edit == "change")
            {
                string note = Request.Form["TextContent"];
                string itemnote = Request.Form["ItemTextContent"];
                string idinvoice = Request.Form["IDInvoiceEdit"];
                string signature = Request.Form["Signature"];
                string bank = Request.Form["Bank"];
                string payment_term = Request.Form["PaymentTerm"];
                string bankcode = _context.PayTypeContext.FirstOrDefault(p => p.BankBranch == bank).PayCode;
                string cntdata = byDSync.EditInvoice(note, itemnote, idinvoice, signature, bankcode, payment_term);

                HttpContext.Session.SetString(SessionNotif, cntdata);
                return RedirectToPage();
                //TempData["SuccessMessage"] = "Record Inserted Successfully";return RedirectToPage
            }
            else if (edit == "print") { 
                // Printing logic
				string invID = Request.Form["IDInvoiceEdit"];
				string URI = InvoiceReportExport + InvIDParameter + invID;

                string fName = invID + "_CustomerInvoice.pdf";
                //this.GetPDF();


                ActionResult f = this.GetPDF(invID: invID, filename: fName);
                // Update tally
                byDSync.UpdateInvoicePrint(Request.Form["IDInvoiceEdit"]);

                return f;
                //return Redirect(URI);
            }
            else if (tanggalDari2 != DateOnly.MinValue || tanggalSampai2 != DateOnly.MaxValue)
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

                string cntData = byDSync.UpdateCustomerInvoiceV2_Safe(tanggalDari2, tanggalSampai2);

                HttpContext.Session.SetString(SessionNotif, cntData);
            }
            else if (tanggalDari3 != DateOnly.MinValue || tanggalSampai3 != DateOnly.MaxValue)
            {
                if (tanggalDari3 == DateOnly.MaxValue)
                {
                    ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
                    return null;
                }
                if (tanggalSampai3 == DateOnly.MaxValue)
                {
                    ViewData["WarningMessage"] = "Tanggal Sampai Harap Diisi untuk menghindari overload data!";
                    return null;
                }
                HttpContext.Session.SetString(SessionTglDari, tanggalDari3.ToString());
                HttpContext.Session.SetString(SessionTglSampai, tanggalSampai3.ToString());
                HttpContext.Session.SetString(SessionKdeCustomer, kodeCustomer3);
                //ViewData["TanggalDari"] = tanggalDari3.ToString();
                //ViewData["TanggalSampai"] = tanggalSampai3.ToString();
                //ViewData["KodeCustomer"] = kodeCustomer3;
            }

            return RedirectToPage();
            
        }
    }

}