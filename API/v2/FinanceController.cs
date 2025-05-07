using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Models;
using System.Linq;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;

namespace TaxIdnProject.API.v2
{
    [Route("api/v2/[controller]")]
    [ApiController]
    public class FinanceController : ControllerBase
    {
        // PATCH Delivery Note CLASS
        //  A Data Transfer Object
        public class PatchDeliveryNoteDTO
        {
            public string DeliveryNoteID { get; set; }
            public DateTime? ReceivedDate { get; set; }
            public string? Remark { get; set; }

        }

        public class PatchInvoiceDTO { 
        
            public string? InvoiceNumber { get; set; }
            public DateTime? InvoiceFPPrintDate { get; set; }

            public DateTime? InvoiceSentEmailDate { get; set; }
            public DateTime? InvoiceConfirmedSentEmailDate { get; set; }
            public DateTime? InvoiceSentLetterDate { get; set; }
            public string? Remark { get; set; }
        }

        public class PostReportFinanceDTO
        {
            
            public bool? IsSyncSap { get; set; }
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public string? PaymentStatus { get; set; }
            public DateTime? PartialDate { get; set; }

            public bool IsValid { get {
                    bool result = true;
                    result &= this.IsSyncSap.HasValue;
                    result &= this.StartDate.HasValue;
                    result &= this.EndDate.HasValue;
                    result &= !string.IsNullOrEmpty(this.PaymentStatus);
                    if (string.Equals(this.PaymentStatus, "Partial")) {
                        result &= this.PartialDate.HasValue;
                    }
                    return result;
                } }
            //class 
            //{
            //    constructor(isSyncSap, startDate, endDate, paymentStatus, partialDate)
            //    {
            //        this.isSyncSap = isSyncSap;
            //        this.startDate = startDate;
            //        this.endDate = endDate;
            //        this.paymentStatus = paymentStatus;
            //        this.partialDate = partialDate;
            //    }
            //}

        }

        // Set DB Context
        private readonly ReportContext _context;
        private readonly FinanceLockService _lockService;

        private readonly Dictionary<int, string> _statusCodesMap = new Dictionary<int, string>()
            {
                { 207, "Multi-Status" },
                { 204, "No Content" },
                { 200, "OK" },
                { 400, "Bad  Request"},                 // Invalid input, model validation fails, or malformed request.
                { 404, "Not Found"},                    // Spesified deliveryNoteID is not found in DB
                { 409, "Conflict"},                     // More than one in sequence --> .Single
                { 410, "Gone"},                         // Table is Empty
                { 422, "Unprocessable Entity"}          // ConcurencyLock

            };
        public FinanceController(ReportContext context, FinanceLockService lockService)
        {
            this._context = context;
            this._lockService = lockService;
        }

        [HttpGet("deliverynotes")]
        public IActionResult GetDeliveryNotesByInterval(
                            [FromQuery] string startDate = "0000-01-01",
                            [FromQuery] string endDate = "9999-12-31") {

            DateTime startDateTime = DateTime.MinValue;
            DateTime endDateTime = DateTime.MaxValue;

            try
            {
                startDateTime = DateTime.ParseExact(startDate, "yyyy'-'MM'-'dd", null);
                endDateTime = DateTime.ParseExact(endDate, "yyyy'-'MM'-'dd", null);
            }
            catch (Exception ex)
            {
                startDateTime = DateTime.MinValue;
                endDateTime = DateTime.MaxValue;

            }


            if (endDateTime != DateTime.MaxValue)
            {
                endDateTime = endDateTime.AddDays(1);
            }

            // Calling Sync
            //SyncDeliveryNotesToFinanceDeliveryNotes
            string syncResult = LocalSyncFinance.SyncDeliveryNotesToFinanceDeliveryNotes(this._context, this._lockService, startDateTime, endDateTime);


            List<F_DeliveryNote> lFDeliveryNotes = this._context.F_DeliveryNoteContext
                                    .Where<F_DeliveryNote>(fdn => fdn.DeliveryDate >= startDateTime  
                                                               && fdn.DeliveryDate < endDateTime)
                                    .ToList()
                                    .Where<F_DeliveryNote>(fdn => string.Equals(fdn.CancellationStatusText, "Not Canceled") 
                                                               && string.Equals(fdn.ReleaseStatusText, "Released"))
                                    .ToList();

            List<GetFDeliveryNoteViewDTO> lViewFDeliveryNote = lFDeliveryNotes.Select<F_DeliveryNote, GetFDeliveryNoteViewDTO>(fdn => { return new GetFDeliveryNoteViewDTO(fdn); }).ToList();

            return Ok(lViewFDeliveryNote);
        }



        [HttpPatch("deliverynotes")]
        public IActionResult PatchDeliveryNotes([FromBody] List<PatchDeliveryNoteDTO> updateFDeliveryNotes) {


            Console.WriteLine($"[{updateFDeliveryNotes[0].DeliveryNoteID}] {updateFDeliveryNotes[0].ReceivedDate.ToString()} - {updateFDeliveryNotes[0].Remark.ToString()}");


            List<(int statusCode, string deliveryNoteID)> lUpdateResults = new List<(int statusCode, string deliveryNoteID)>();

            lock (this._lockService) {

                foreach (PatchDeliveryNoteDTO patchDeliveryNoteValue in updateFDeliveryNotes) {
                    (int statusCode, string deliveryNoteID) vResult = 
                        LocalSyncFinance.PatchUpdateFDeliveryNote(this._context, 
                            (deliveryNoteID : patchDeliveryNoteValue.DeliveryNoteID, 
                             receivedDate   : patchDeliveryNoteValue.ReceivedDate,
                             remark         : patchDeliveryNoteValue.Remark));
                    lUpdateResults.Add(vResult);
                }
            
            }

            //Console.WriteLine($"[{lUpdateResults[0].statusCode}] {lUpdateResults[0].deliveryNoteID}");
            //return Ok($"[{lUpdateResults[0].statusCode}] {lUpdateResults[0].deliveryNoteID}");

            List<int> lStatusCodes = lUpdateResults.Select<(int statusCode, string deliveryNoteID), int>(s => s.statusCode)
                .Distinct<int>()
                .ToList();

            if (lStatusCodes.Count == 0)
            {
                // Something is very wrong if this one is returned
                return BadRequest(new
                {
                    statuscode = 400,
                    message = "Empty Input / output"
                });

            }
            else if (lStatusCodes.Count == 1)
            {
                return StatusCode(lStatusCodes[0]);               
            }
            else {
                return StatusCode(207, new { message = "Some value failed to be updated."});
            }
        }


        /// Invoiceess
        
        /// <summary>
        ///  This one for invoice will return a GetFInvoiceViewDTO
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        [HttpGet("invoices")]
        public IActionResult GetInvoicesByInterval(
                            [FromQuery] string startDate = "0000-01-01",
                            [FromQuery] string endDate = "9999-12-31")
        {

            DateTime startDateTime = DateTime.MinValue;
            DateTime endDateTime = DateTime.MaxValue;

            try
            {
                startDateTime = DateTime.ParseExact(startDate, "yyyy'-'MM'-'dd", null);
                endDateTime = DateTime.ParseExact(endDate, "yyyy'-'MM'-'dd", null);
            }
            catch (Exception ex)
            {
                startDateTime = DateTime.MinValue;
                endDateTime = DateTime.MaxValue;

            }


            if (endDateTime != DateTime.MaxValue)
            {
                endDateTime = endDateTime.AddDays(1);
            }

            //  Calling Sync
            //  SyncPInvoiceToFinanceInvoices
            string syncResult = LocalSyncFinance.SyncPInvoiceToFinanceInvoices(this._context, this._lockService, startDateTime, endDateTime);


            List<F_CustInvoice> lFInvoices = this._context.F_CustInvoiceContext
                                    .Where<F_CustInvoice>(fdn => fdn.InvoiceDate >= startDateTime
                                                               && fdn.InvoiceDate < endDateTime)
                                    .ToList()
                                    .Where<F_CustInvoice>(fdn => !string.Equals(fdn.CancellationIndicator.ToUpper(), "true".ToUpper())
                                                               && string.Equals(fdn.ReleaseStatus, "Released"))
                                    .ToList();

            List<GetFInvoiceViewDTO> lViewFInvoices = lFInvoices.Select<F_CustInvoice, GetFInvoiceViewDTO>(fc => { return new GetFInvoiceViewDTO(fc); }).ToList();


            return Ok(lViewFInvoices);
        }

        [HttpGet("exportinvoicesid")]
        public IActionResult GetInvoicesNumberByInterval(
                    [FromQuery] string startDate = "0000-01-01",
                    [FromQuery] string endDate = "9999-12-31")
        {

            DateTime startDateTime = DateTime.MinValue;
            DateTime endDateTime = DateTime.MaxValue;

            try
            {
                startDateTime = DateTime.ParseExact(startDate, "yyyy'-'MM'-'dd", null);
                endDateTime = DateTime.ParseExact(endDate, "yyyy'-'MM'-'dd", null);
            }
            catch (Exception ex)
            {
                startDateTime = DateTime.MinValue;
                endDateTime = DateTime.MaxValue;

            }


            if (endDateTime != DateTime.MaxValue)
            {
                endDateTime = endDateTime.AddDays(1);
            }

            List<string> lInvoicesID = this._context.F_CustInvoiceContext
                                    .Where<F_CustInvoice>(fdn => fdn.InvoiceDate >= startDateTime
                                                               && fdn.InvoiceDate < endDateTime)
                                    .ToList()
                                    .Where<F_CustInvoice>(fdn => !string.Equals(fdn.CancellationIndicator.ToUpper(), "true".ToUpper())
                                                               && string.Equals(fdn.ReleaseStatus, "Released"))
                                    .ToList()
                                    .Select<F_CustInvoice, string>(f => f.InvoiceNumber)
                                    .ToList();

            return Ok(lInvoicesID); 
        }

        [HttpPatch("invoices")]
        public IActionResult PatchInvoices([FromBody] List<PatchInvoiceDTO> updateInvoices)
        {


            Console.WriteLine($"[{updateInvoices[0].InvoiceNumber}] - {updateInvoices[0].Remark.ToString()}");


            List<(int statusCode, string invoiceNumber)> lUpdateResults = new List<(int statusCode, string invoiceNumber)>();

            lock (this._lockService)
            {

                foreach (PatchInvoiceDTO patchInvoiceValue in updateInvoices)
                {
                    (int statusCode, string invoiceNumber) vResult =
                        LocalSyncFinance.PatchUpdateFInvoice(this._context, patchInvoiceValue);
                    lUpdateResults.Add(vResult);
                }

            }

            //Console.WriteLine($"[{lUpdateResults[0].statusCode}] {lUpdateResults[0].deliveryNoteID}");
            //return Ok($"[{lUpdateResults[0].statusCode}] {lUpdateResults[0].deliveryNoteID}");

            List<int> lStatusCodes = lUpdateResults.Select<(int statusCode, string invoiceNumber), int>(s => s.statusCode)
                .Distinct<int>()
                .ToList();

            if (lStatusCodes.Count == 0)
            {
                // Something is very wrong if this one is returned
                return BadRequest(new
                {
                    statuscode = 400,
                    message = "Empty Input / output"
                });

            }
            else if (lStatusCodes.Count == 1)
            {
                return StatusCode(lStatusCodes[0]);
            }
            else
            {
                return StatusCode(207, new { message = "Some value failed to be updated." });
            }
        }

        [HttpPost("exportfinancereport")]
        public IActionResult PostFinanceReportExport([FromBody] PostReportFinanceDTO exportRequest) {


            try
            {
                byte[] fileReuslt = new byte[] { 1, 2, 3, 4 };
                string fileName = "ErrorIfReturned";
                string fileExt = ".xlsx";

                if (exportRequest.IsValid)
                {
                    if (exportRequest.IsSyncSap ?? false) {
                        
                    }
                    this.Response.Headers.Add("X-Report-FileName", string.Format("{0}{1}", fileName, fileExt));
                    return File(fileReuslt,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                string.Format("{0}{1}", fileName, fileExt)
                        );


                }
                else
                {
                    return BadRequest(new { isRequestValid = false, obj = exportRequest });
                }
                
            }
            catch (Exception e) {
                return BadRequest(new { isRequestValid = false, obj = exportRequest, err = e.Message });
            }




        }
    }
}
