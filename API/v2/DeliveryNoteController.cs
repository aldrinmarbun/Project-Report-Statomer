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

namespace TaxIdnProject.API.v2
{
    [Route("api/v2/[controller]")]
    [ApiController]
    public class DeliveryNoteController : ControllerBase
    {
        public class DeliveryNoteDTO
        {
            public int ID { get; set; }
            public string? DeliveryNoteID { get; set; }

            public string? Description { get; set; }
        }

        public class DeliveryNoteHeaderDTO
        {
            public string? DeliveryNoteID { get; set; }
            public string? Driver { get; set; }
            public string? ContainerNo { get; set; }
            public string? SealNo { get; set; }
            public string? KendaraanNo { get; set; }
        }

        // Set DB Context
        private readonly ReportContext _context;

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
        public DeliveryNoteController(ReportContext context)
        {
            this._context = context;
        }

        [HttpPatch("DeliveryNoteUpdate")]
        public IActionResult PatchDeliveryNoteItem([FromBody] List<DeliveryNoteDTO> updateDeliveryNoteItems)
        {
            List<(int statusCode, string deliveryNoteID)> lUpdateResults = new List<(int statusCode, string deliveryNoteID)>();
            foreach (DeliveryNoteDTO item in updateDeliveryNoteItems)
            {
                try
                {
                    P_DeliveryNoteItem exist = _context.P_DeliveryNoteItemContext.SingleOrDefault(a => a.ID == item.ID && a.DeliveryNoteID == item.DeliveryNoteID);
                    exist.ItemNote = item.Description;
                    _context.Update(exist);
                    _context.SaveChanges();
                    lUpdateResults.Add((200, item.ID.ToString()));
                }
                catch (Exception e)
                {
                    lUpdateResults.Add((400, item.ID.ToString()));
                }
            }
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

        [HttpPatch("HeaderUpdate")]
        public IActionResult PatchDriver([FromBody] DeliveryNoteHeaderDTO HeaderData)
        {
            List<(int statusCode, string deliveryNoteID)> lUpdateResults = new List<(int statusCode, string deliveryNoteID)>();
            try
            {
                P_DeliveryNote exist = _context.P_DeliveryNoteContext.SingleOrDefault(a => a.DeliverNoteID == HeaderData.DeliveryNoteID);
                exist.PengemudiName = HeaderData.Driver;
                exist.ContainerNo = HeaderData.ContainerNo;
                exist.SealNo = HeaderData.SealNo;
                exist.KendaraanNo = HeaderData.KendaraanNo;
                _context.Update(exist);
                _context.SaveChanges();
                lUpdateResults.Add((200, HeaderData.DeliveryNoteID.ToString() ?? "Not Found"));
            }
            catch (Exception e)
            {
                lUpdateResults.Add((400, HeaderData.DeliveryNoteID.ToString() ?? "Not Found"));
            }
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
    }
}
