using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Models;
using System.Linq;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;
using TaxIdnProject.SSRS;
using PdfSharp.Pdf.IO;
using System.Globalization;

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

        public class PatchInvoiceDTO
        {

            public string? InvoiceNumber { get; set; }

            public DateTime? ReceiptPODate { get; set; }
            public DateTime? InvoiceFPPrintDate { get; set; }

            public DateTime? InvoiceSentEmailDate { get; set; }
            public DateTime? InvoiceConfirmedSentEmailDate { get; set; }
            public DateTime? InvoiceSentLetterDate { get; set; }
            public string? Remark { get; set; }
        }

        public class PatchOutwardDTO
        {
            public int ID { get; set; }
            public string? OutwardBankID { get; set; }

            public string? Description { get; set; }

        }

        public class PostReportFinanceDTO
        {

            public bool? IsSyncSap { get; set; }

            // Start Date 
            public DateTime? StartDate { get; set; }
            public DateTime? EndDate { get; set; }
            public string? PaymentStatus { get; set; }
            public DateTime? PartialDate { get; set; }

            public bool IsValid
            {
                get
                {
                    bool result = true;
                    result &= this.IsSyncSap.HasValue;
                    result &= this.StartDate.HasValue;
                    result &= this.EndDate.HasValue;
                    result &= !string.IsNullOrEmpty(this.PaymentStatus);
                    if (string.Equals(this.PaymentStatus, "Partial"))
                    {
                        result &= this.PartialDate.HasValue;
                    }
                    return result;
                }
            }

            public bool IsDateValid
            {
                get
                {
                    bool result = true;
                    if (this.StartDate.HasValue && this.EndDate.HasValue)
                    {
                        result &= this.StartDate.Value <= this.EndDate.Value;
                    }
                    else
                    {
                        result = false;
                    }
                    return result;
                }
            }

        }


        public class PostMassPrintOutwardDTO
        {
            public string Id {get; set;}
            public string PostingDateString { get; set; }

            public DateTime? PostingDate
            {
                get
                {
                    DateTime dateValue;
                    if (DateTime.TryParseExact(this.PostingDateString, "dd/MMM/yyyy",CultureInfo.InvariantCulture, DateTimeStyles.None, out dateValue))
                    {
                        return dateValue;
                    }  
                    else
                    {
                        return null;
                    }

                }
                
            }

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
        public async Task<IActionResult> GetDeliveryNotesByInterval(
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

            // Random delay
            // ⚠ Blocking delay - use only if you're OK with blocking the thread
            int delay = Random.Shared.Next(1000, 2001); // 1000–2000 ms
            await Task.Delay(delay);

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
        public IActionResult PatchDeliveryNotes([FromBody] List<PatchDeliveryNoteDTO> updateFDeliveryNotes)
        {


            Console.WriteLine($"[{updateFDeliveryNotes[0].DeliveryNoteID}] {updateFDeliveryNotes[0].ReceivedDate.ToString()} - {updateFDeliveryNotes[0].Remark.ToString()}");


            List<(int statusCode, string deliveryNoteID)> lUpdateResults = new List<(int statusCode, string deliveryNoteID)>();

            lock (this._lockService)
            {

                foreach (PatchDeliveryNoteDTO patchDeliveryNoteValue in updateFDeliveryNotes)
                {
                    (int statusCode, string deliveryNoteID) vResult =
                        LocalSyncFinance.PatchUpdateFDeliveryNote(this._context,
                            (deliveryNoteID: patchDeliveryNoteValue.DeliveryNoteID,
                             receivedDate: patchDeliveryNoteValue.ReceivedDate,
                             remark: patchDeliveryNoteValue.Remark));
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
            else
            {
                return StatusCode(207, new { message = "Some value failed to be updated." });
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
                                    .Where<F_CustInvoice>(fdn => !string.Equals(fdn.CancellationIndicator, "true".ToUpper())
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
                                    .Where<F_CustInvoice>(fdn => !string.Equals(fdn.CancellationIndicator, "true".ToUpper())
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
        public IActionResult PostFinanceReportExport([FromBody] PostReportFinanceDTO exportRequest)
        {

            // Safely add One day incase it overflow to year 10000
            Func<DateTime, DateTime> FSafeAddOneDay = (vDate) =>
            {
                return (vDate < DateTime.MaxValue.Date)
                    ? vDate.AddDays(1).Date
                    : vDate.Date;
            };

            Func<Task<byte[]>, byte[]> FWaitingTaskBytes = (vTask) =>
            {
                vTask.Wait();
                return vTask.Result;
            };

            // Setting File name
            byte[] fileReuslt = new byte[] { 1, 2, 3, 4 };
            string fileName = "ErrorIfReturned";
            string fileExt = ".xlsx";


            // In case error
            // Try-catch it for Exception
            try
            {
                // If the Request is Valid
                // No null for the field - required
                if (exportRequest.IsValid && exportRequest.IsDateValid)
                {
                    // Date Safety

                    // The date is valid 
                    // Just making sure now
                    // If Interval not valid just throw error
                    DateTime starDate = exportRequest.StartDate?.Date ?? DateTime.MinValue.Date;
                    DateTime endDate = exportRequest.EndDate?.Date ?? DateTime.MaxValue.Date;

                    // Just in case
                    // I mean if you still use this code in Dec 31, 9999 or A time traveler
                    // Consider making new code
                    if (starDate == DateTime.MinValue.Date || endDate == DateTime.MaxValue.Date)
                    {
                        // So its not valid since it null ?? imposibble
                        throw new Exception(message: "Date Error one or more value is invalid");
                    }
                    else if (starDate > endDate)
                    {
                        // This one if interval invalid
                        throw new Exception(message: $"Interval invalid startDate: {starDate.ToString("dd/MM/yyyy")} > "
                                                   + $"endDate: {endDate.ToString("dd/MM/yyyy")}");

                    }

                    // End of Date Safety



                    // Check if sync needed to be done
                    // And check if its an Online Function
                    if (exportRequest.IsSyncSap ?? false)
                    {
                        // Just run the sync since it requested by user
                        LocalSyncFinance.SyncInvoiceReceiptNumber(context: this._context,
                                lockSevice: this._lockService,
                                startDate: starDate,
                                endDate: FSafeAddOneDay(endDate));
                    }

                    // This one is exporting
                    string financeReportURL = ReportURI.ReportUriDictionary["FinancialReport"];
                    Dictionary<string, object> reportParam = new Dictionary<string, object>()
                    {
                        {"StartDate", starDate.ToString("MM/dd/yyyy")},                                         // StartDate
                        {"EndDate", endDate.ToString("MM/dd/yyyy")},                                            // EndDate
                        {"PaymentStatus", exportRequest?.PaymentStatus ?? "Full"},                              // PaymentStatus
                        {"PartialDate", exportRequest?.PartialDate?.Date.ToString("MM/dd/yyyy")                 // PartialDate
                                               ?? null}
                    };

                    // EXCELOPENXML
                    //byte[] reportBytes = new byte[0];
                    byte[] reportBytes = FWaitingTaskBytes(
                        SSRSDownloader.GenerateSSRSReportV2(
                            reportPath: financeReportURL,
                            parameters: reportParam,
                            exportType: "EXCELOPENXML"));

                    if (reportBytes.Length > 0)
                    {
                        fileName = $"Finance Report{starDate.ToString("MMM_dd_yyyy")} - {endDate.ToString("MMM_dd_yyyy")}";
                    }

                    this.Response.Headers.Add("X-Report-FileName", string.Format("{0}{1}", fileName, fileExt));
                    return File(reportBytes,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                string.Format("{0}{1}", fileName, fileExt)
                    );


                }
                else
                {
                    // It can be either valid or not
                    // for the date and obj in general 
                    // but for shorthand if any of the above false
                    // its a bad request
                    return BadRequest(new
                    {
                        isRequestValid = exportRequest.IsValid,
                        isDateValid = exportRequest.IsDateValid,
                        obj = exportRequest
                    });
                }

            }
            catch (Exception e)
            {
                return BadRequest(new { isRequestValid = false, isDateValid = exportRequest.IsDateValid, obj = exportRequest, err = e.Message });
            }




        }

        [HttpPost("exportfinancereportreceipt")]
        public IActionResult PostFinanceReportExportReceipt([FromBody] PostReportFinanceDTO exportRequest)
        {

            // Safely add One day incase it overflow to year 10000
            Func<DateTime, DateTime> FSafeAddOneDay = (vDate) =>
            {
                return (vDate < DateTime.MaxValue.Date)
                    ? vDate.AddDays(1).Date
                    : vDate.Date;
            };

            Func<Task<byte[]>, byte[]> FWaitingTaskBytes = (vTask) =>
            {
                vTask.Wait();
                return vTask.Result;
            };

            // Setting File name
            byte[] fileReuslt = new byte[] { 1, 2, 3, 4 };
            string fileName = "ErrorIfReturned";
            string fileExt = ".xlsx";


            // In case error
            // Try-catch it for Exception
            try
            {
                // If the Request is Valid
                // No null for the field - required
                if (exportRequest.IsValid && exportRequest.IsDateValid)
                {
                    // Date Safety

                    // The date is valid 
                    // Just making sure now
                    // If Interval not valid just throw error
                    DateTime starDate = exportRequest.StartDate?.Date ?? DateTime.MinValue.Date;
                    DateTime endDate = exportRequest.EndDate?.Date ?? DateTime.MaxValue.Date;

                    // Just in case
                    // I mean if you still use this code in Dec 31, 9999 or A time traveler
                    // Consider making new code
                    if (starDate == DateTime.MinValue.Date || endDate == DateTime.MaxValue.Date)
                    {
                        // So its not valid since it null ?? imposibble
                        throw new Exception(message: "Date Error one or more value is invalid");
                    }
                    else if (starDate > endDate)
                    {
                        // This one if interval invalid
                        throw new Exception(message: $"Interval invalid startDate: {starDate.ToString("dd/MM/yyyy")} > "
                                                   + $"endDate: {endDate.ToString("dd/MM/yyyy")}");

                    }

                    // End of Date Safety



                    // Check if sync needed to be done
                    // And check if its an Online Function
                    if (exportRequest.IsSyncSap ?? false)
                    {
                        // 1. Get Payment order from Expected Date in to a list
                        // Make a 



                        // Just run the sync since it requested by user
                        LocalSyncFinance.SyncInvoiceReceiptNumberByPaymentInterval(context: this._context,
                                lockSevice: this._lockService,
                                startDate: starDate,
                                endDate: FSafeAddOneDay(endDate));
                    }

                    // This one is exporting
                    string financeReportURL = ReportURI.ReportUriDictionary["FinancialReportReceipt"];
                    Dictionary<string, object> reportParam = new Dictionary<string, object>()
                    {
                        {"StartDate", starDate.ToString("MM/dd/yyyy")},                                         // StartDate
                        {"EndDate", endDate.ToString("MM/dd/yyyy")},                                            // EndDate
                        {"PaymentStatus", exportRequest?.PaymentStatus ?? "Full"},                              // PaymentStatus
                        {"PartialDate", exportRequest?.PartialDate?.Date.ToString("MM/dd/yyyy")                 // PartialDate
                                               ?? null}
                    };

                    // EXCELOPENXML
                    //byte[] reportBytes = new byte[0];
                    byte[] reportBytes = FWaitingTaskBytes(
                        SSRSDownloader.GenerateSSRSReportV2(
                            reportPath: financeReportURL,
                            parameters: reportParam,
                            exportType: "EXCELOPENXML"));

                    if (reportBytes.Length > 0)
                    {
                        fileName = $"Finance Report Receipt {starDate.ToString("MMM_dd_yyyy")} - {endDate.ToString("MMM_dd_yyyy")}";
                    }

                    this.Response.Headers.Add("X-Report-FileName", string.Format("{0}{1}", fileName, fileExt));
                    return File(reportBytes,
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                string.Format("{0}{1}", fileName, fileExt)
                    );


                }
                else
                {
                    // It can be either valid or not
                    // for the date and obj in general 
                    // but for shorthand if any of the above false
                    // its a bad request
                    return BadRequest(new
                    {
                        isRequestValid = exportRequest.IsValid,
                        isDateValid = exportRequest.IsDateValid,
                        obj = exportRequest
                    });
                }

            }
            catch (Exception e)
            {
                return BadRequest(new { isRequestValid = false, isDateValid = exportRequest.IsDateValid, obj = exportRequest, err = e.Message });
            }




        }


        [HttpPatch("outwarditem")]
        public IActionResult PatchOutwardItem([FromBody] List<PatchOutwardDTO> updateOutwardItems)
        {


            List<(int statusCode, string outwardItemID)> lUpdateResults = new List<(int statusCode, string outwardItemID)>();

            lock (this._lockService)
            {

                foreach (PatchOutwardDTO item in updateOutwardItems)
                {
                    try
                    {
                        OutwardBankItem exist = _context.OutwardBankItemContext.SingleOrDefault(a => a.ID == item.ID && a.OutwardTransferID == item.OutwardBankID);
                        exist.Description = item.Description;
                        _context.Update(exist);
                        _context.SaveChanges();
                        lUpdateResults.Add((200, item.ID.ToString()));
                    }
                    catch (Exception e)
                    {
                        lUpdateResults.Add((400, item.ID.ToString()));
                    }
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
            else
            { 
                return StatusCode(207, new { message = "Some value failed to be updated." });
            }
        }

        // Outward Bank
        [HttpPost("exportmassoutwardbank")]
        public IActionResult PostMassOutwardExport([FromBody] List<PostMassPrintOutwardDTO> outwardList)
        {

            Func<PostMassPrintOutwardDTO, byte[]> generateOutwardPDF = (outwardDTO) =>
            {
                string url = ReportURI.ReportUriDictionary["OutwardBank"];
                Dictionary<string, object> param = new Dictionary<string, object>();

                // Test param
                param["OutwardTransferID"] = outwardDTO.Id;
                param["PostingDate"] = outwardDTO.PostingDate;
                Task<byte[]> pdfBytesTask = SSRSDownloader.GenerateSSRSReportV2(url, param);
                pdfBytesTask.Wait();
                byte[] pdfBytes = pdfBytesTask.Result;
                if (pdfBytes == null || (pdfBytes == null ? true : pdfBytes.Length == 0))
                {
                    string year = outwardDTO.PostingDate.HasValue ? $"{outwardDTO.PostingDate.Value.Year}" : "UNKW";
                    throw new Exception(message: $"Invalid Outward ID detected: {year}/{outwardDTO.Id}");
                }
                return pdfBytes;
            };
            Func<List<byte[]>, byte[]> mergePdfs = (pdfList) =>
            {

                List<PdfSharp.Pdf.PdfDocument> lstDocuments = new List<PdfSharp.Pdf.PdfDocument>();
                foreach (var pdf in pdfList)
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
                    if (bytes == null || (bytes == null ? true : bytes.Length == 0))
                    {
                        throw new Exception(message: $"Failure in mergeing Pdf(s)");
                    }
                    return bytes;
                }

            };


            try
            {
                List<byte[]> pdfsList = new List<byte[]>();
                // List<OutwardBank> requiredInfo = new List<OutwardBank>();


                // foreach (PostMassPrintOutwardDTO outwardId in outwardList)
                // {  

                //     // Skip if PostingDate is null
                //     if (! outwardId.PostingDate.HasValue)
                //     {
                //         continue;

                //     }
                //     DateTime postingDate = outwardId.PostingDate.HasValue ? outwardId.PostingDate.Value.Date : DateTime.MinValue;
                //     OutwardBank? ne = this._context.OutwardBankContext.FirstOrDefault<OutwardBank>(o => o.OutwardTransferID == outwardId.Id && o.PostingDate == postingDate);
                    
                //     if (ne == null)
                //     {
                //         continue;
                //     } else
                //     {
                //         requiredInfo.Add(ne);
                //     }
                    
                    
                // }

                foreach (PostMassPrintOutwardDTO outwardDTO in outwardList)
                {
                    if (outwardDTO.PostingDate.HasValue)
                    {
                        pdfsList.Add(generateOutwardPDF(outwardDTO));
                    }
                    
                }


                byte[] mergedPdf = mergePdfs(pdfsList);

                string fileName = "BulkOutwardReport";
                string fileExt = ".pdf";

                this.Response.Headers.Add("X-Report-FileName", string.Format("{0}{1}", fileName, fileExt));
                return File(mergedPdf,
                            "application/pdf",
                            string.Format("{0}{1}", fileName, fileExt)
                );
            }
            catch (Exception e)
            {
                string errorId = string.Join(',', outwardList.Select<PostMassPrintOutwardDTO,string>(x => x.Id));

                return BadRequest(new { message=e.Message, OutwardIds=outwardList.Count < 1 ? "No Id Received" : errorId});
            }

        }
    }
}
