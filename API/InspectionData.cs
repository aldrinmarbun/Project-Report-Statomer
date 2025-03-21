using System.Collections;
using MaintainCustInvoiceRequest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Report.Data;
using Report.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TaxIdnProject.API
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class InspectionData : ControllerBase
    {

        // Set DB Context
        private readonly ReportContext _context;
        public InspectionData(ReportContext context)
        {
            _context = context;
        }

        // GET: api/<InspectionData>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Inspection>>> Get()
        {
            return await _context.InspectionContext.ToListAsync<Inspection>();
        }

        // GET api/<InspectionData>/GetInspectionIDByDate/?q=FromQuery
        [HttpGet("GetInspectionIDByDate")]
        public async Task<ActionResult<IEnumerable<string>>> GetInspectionIDByDate([FromQuery] DateTime? date){



            Func<Inspection, string> transformInspectionToString = ins =>
            {

                return JsonConvert.SerializeObject(new
                {
                    InspectionID = ins.InspectionID,
                    IdentifiedStockID = ins.IdentifiedStockID,
                    ProductionDateTime = ins.ProductionDateTime,
                    Quantity = ins.InspectionQuantity,
                    MaterialID = ins.MaterialID,
                    MaterialGroup = ins.MaterialGroup
                }, Formatting.Indented); ;
            };

            // Check if ProductionDate
            // is the same as input
            Func<Inspection, DateTime, bool> checkProductionDate = (ins, dd) =>
            {
                DateTime temp = ins.ProductionDateTime ?? DateTime.MinValue;

                return DateOnly.FromDateTime(temp) == DateOnly.FromDateTime(dd);

            };

            // If date is null

            DateTime usedDate = date ?? DateTime.Now;



            List<string> returnResult = (_context.InspectionContext
                                            .Where<Inspection>(ii => !string.IsNullOrEmpty(ii.IdentifiedStockID) 
                                                                  && ii.ProductionDateTime >= usedDate
                                                                  && ii.ProductionDateTime < usedDate.AddDays(1)
                                        ))
                                          // Exhibit B
                                          .AsQueryable()
                                          .OrderBy(x => x.ProductionDateTime)
                                          .Select(ii => transformInspectionToString(ii)).ToList<string>(); ;


            return returnResult;
        }

        // GET api/<InspectionData>/GetInspectionSuggestion/?inp=FromQuery
        [HttpGet("GetInspectionSuggestion")]
        public async Task<ActionResult<IEnumerable<string>>> 
            GetInspectionSuggestion([FromQuery] string? inp, [FromQuery] string? parentInspID) {

                        
            if (string.IsNullOrEmpty(inp)) {
                return new List<string>();
            }

            if (inp?.Length < 3) { 
                return new List<string>();
            }
            // Safety Ensured by IF above
            inp = inp?.Length > 7 ? inp.Substring(0, 7) : inp;

            List<string> returnResult;
            if (string.IsNullOrEmpty(parentInspID))
            {
                returnResult = _context.InspectionContext
                                .Where<Inspection>(ii => ii.IdentifiedStockID.ToUpper().Contains(inp.ToUpper()))
                                .AsQueryable().OrderByDescending(x => x.ProductionDateTime)
                                .Select(ii => $"{ii.IdentifiedStockID}({ii.InspectionID})").ToList<string>();

            }
            else 
            {
                string parMaterialGroup = _context.InspectionContext
                                            .Where<Inspection>(ii => ii.InspectionID.Equals(parentInspID))
                                            .FirstOrDefault<Inspection>()?.MaterialGroup ?? "";

                returnResult = _context.InspectionContext
                                    .Where<Inspection>(ii => ii.IdentifiedStockID.ToUpper().Contains(inp.ToUpper()) 
                                                          && ii.MaterialGroup.Contains(parMaterialGroup)
                                                          && !ii.InspectionID.Equals(parentInspID))
                                    .AsQueryable().OrderByDescending(x => x.ProductionDateTime)
                                    .Select(ii => $"{ii.IdentifiedStockID}({ii.InspectionID})").ToList<string>();

            }


            return returnResult;

        }


        [HttpGet("GetInspectionFindingsByInsID")]
        public async Task<ActionResult<Dictionary<string, string>>> GetInspectionFindingsByInsID([FromQuery] string? inspID) {

            Dictionary<string, string> returnResult = new Dictionary<string, string>();

            Func<InspectionFinding, 
                (string? name, string? value)> 
                packFinding = findingObject => {
                return (findingObject.FindingName, findingObject.FindingValue);
            };

            List<(string? name, string? value)> temp = this._context.InspectionFindingContext
                .Where<InspectionFinding>(insFin => insFin.InspectionID.Equals(inspID))
                .Select(insFin => packFinding(insFin)).ToList();

            foreach ((string? name, string? value) entry in temp) {
                if (!string.IsNullOrEmpty(entry.name)) {
                    returnResult[entry.name] = entry.value;
                }
            }

            return returnResult;
        }
        // GET api/<InspectionData>/GetMatertialGroupByInspection/?inp=FromQuery
        [HttpGet("GetMaterialGroupByInspection")]
        public async Task<ActionResult<string>> GetMaterialGroupByInspID([FromQuery] string? inp) {

            bool isFound = !string.IsNullOrEmpty(inp) 
                         ? this._context.InspectionContext
                               .Any<Inspection>(_ins => _ins.InspectionID.Equals(inp)) 
                         : false  ;
            if (isFound) {
                Inspection _cont = this._context.InspectionContext
                                   .Where<Inspection>(_ins => _ins.InspectionID.Equals(inp))
                                   .FirstOrDefault();
                if  (_cont == null) {
                    return NotFound();
                } else {
                    return $"({_cont.MaterialGroup}){_cont.MaterialID}";
                }
            }
            // Not Found
            return NotFound();
        }

        // GET api/<InspectionData>/5
        [HttpGet("GetInspectionDatabyID/{id}")]
        public async Task<ActionResult<Inspection>> Get(string id)
        {

            Inspection hu = await _context.InspectionContext.Where<Inspection>(a => a.IdentifiedStockID == id).SingleOrDefaultAsync<Inspection>();
            if (hu == null)
            {
                return NotFound();
            }
            else {

                return hu;
            }
            
        }

        [HttpGet("GetMaterialID/{matId}")]
        public async Task<ActionResult<IEnumerable<string>>> GetIdentifiedStock(string matId) {

            List<string> Identifieds_StockId_List = await _context.InspectionContext.Where<Inspection>(a => a.MaterialID.ToUpper().Contains(matId.ToUpper()))
                                                                  .Select(ii => ii.MaterialID).Distinct().OrderBy(x =>  x).ToListAsync();

            if (Identifieds_StockId_List?.Count == 0 || Identifieds_StockId_List == null)
            {
                return new List<string>() ;
            }
            else {
                return Identifieds_StockId_List;
            }
        }

        /*
         Date I mean Production Date
         */
        [HttpGet("GetIDbyMaterial/{matId}")]
        public async Task<ActionResult<IEnumerable<string>>> 
            GetIDbyMaterial(string matId,
                            [FromQuery] string startDate = "0000-01-01",
                            [FromQuery] string endDate = "9999-12-31") {


      
            DateTime? startDateTime = null;
            DateTime? endDateTime = null;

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

            if (endDateTime != DateTime.MaxValue) { 
                endDateTime = endDateTime.Value.AddDays(1);
            }

            List<string> Identifieds_StockId_List = 
                await _context.InspectionContext
                               .Where<Inspection>(a => (a.MaterialID.ToUpper().Contains(matId.ToUpper()) && (a.ProductionDateTime >= startDateTime && a.ProductionDateTime < endDateTime)))
                               .Select(ii => ii.IdentifiedStockID)
                               .Distinct()
                               .OrderBy(x => x)
                               .ToListAsync();


            if (Identifieds_StockId_List?.Count == 0 || Identifieds_StockId_List == null)
            {
                return new List<string>();
            }
            else
            {
                return Identifieds_StockId_List;
            }
        }

        // v2
        [HttpGet("GetIDbyMaterial/v2/{matId}")]
        public async Task<ActionResult<IEnumerable<string>>>
            GetIDbyMaterialv2(string matId,
                            [FromQuery] string startDate = "0000-01-01",
                            [FromQuery] string endDate = "9999-12-32")
        {


            DateTime? startDateTime = null;
            DateTime? endDateTime = null;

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
                endDateTime = endDateTime.Value.AddDays(1);
            }


            // Pack it to make a more enjoyable 
            //List<string> Identifieds_StockId_List =
            //    await _context.InspectionContext
            //                   .Where<Inspection>(a => a.MaterialID.ToUpper().Contains(matId.ToUpper())
            //                                        && (a.ProductionDateTime >= startDateTime && a.ProductionDateTime < endDateTime))
            //                   .Select(ii => ii.IdentifiedStockID)
            //                   .Distinct()
            //                   .OrderBy(x => x)
            //                   .ToListAsync();

            // Takes Inspection return string
            // A Func<T in, T out>
            // Is a variable that actually a function
            Func<Inspection, string> transformInspectionToString = ins =>
            {

                return JsonConvert.SerializeObject(new
                {
                    InspectionID = ins.InspectionID,
                    IdentifiedStockID = ins.IdentifiedStockID,
                    ProductionDateTime = ins.ProductionDateTime,
                    Quantity = ins.InspectionQuantity,
                    MaterialGroup = ins.MaterialGroup
                }, Formatting.Indented); ;
            };

            // Step by Step BreakDown on LINQ
            // I'm So sorry
            // Exhibit A
            // (await ...) => Query using Context getting Inspection Between the Date Range
            //                and Contain matID in its MaterialID properties
            // Since it enclosed in () it will act as it own variable in this case is a List<Inspection>
            // Lets call it InsList for simplicity
            //
            // Exhibit B
            // InsList.AsQueryable() => convert List<string> to QueryAble<string>
            // .DistinctBy(x => new { x.InspectionID, x.IdentifiedStockID })
            //          ====> will equal to DISTINCT(InspectionID, IdentifiedStockID)  a composite unique
            List<string> Identifieds_StockId_List = 
                // Exibit A
                (await _context.InspectionContext
                       .Where<Inspection>(a =>
                                    a.MaterialID.ToUpper().Contains(matId.ToUpper())
                                && (a.ProductionDateTime >= startDateTime
                                && a.ProductionDateTime < endDateTime)).ToListAsync())
                              // Exhibit B
                              .AsQueryable()                              
                              .DistinctBy(x => new { x.InspectionID, x.IdentifiedStockID })
                              .OrderBy(x => x.ProductionDateTime)
                              .Select(ii => transformInspectionToString(ii)).ToList<string>();
                              


            if (Identifieds_StockId_List?.Count == 0 || Identifieds_StockId_List == null)
            {
                return new List<string>();
            }
            else
            {
                return Identifieds_StockId_List;
            }
        }
        // GET api/<InspectionData>/GetMaterialGroupSpesification?matGrp= 
        [HttpGet("GetMaterialGroupSpesification")]
        public async Task<ActionResult<Dictionary<string, string>>> GetMatGroupFinding([FromQuery] string? matGrp) {
            if (string.IsNullOrEmpty(matGrp))
            {
                return NotFound();

            }
            else {
                bool isValid = this._context.InspectionMasterContext
                                .Any<tbInspectionMaster>(im => im.MaterialGroup.ToUpper()
                                                                 .Equals(matGrp.ToUpper()));
                
                if (!isValid) {
                    return NotFound();
                }

                List<tbInspectionMaster> insMaster = await this._context.InspectionMasterContext
                                        .Where<tbInspectionMaster>(im => im.MaterialGroup.ToUpper()
                                                                 .Equals(matGrp.ToUpper())).ToListAsync();


                Dictionary<string, string> specDict = new Dictionary<string, string>();
                foreach (tbInspectionMaster tim in insMaster) {
                    string formatedSpesification = string.IsNullOrEmpty(tim.FindingSpecification) ? "-" : tim.FindingSpecification;
                    specDict.Add(tim.FindingName, formatedSpesification);
                }

                return specDict;
            }

            // Safety  never run
            return NotFound();
        }

        //// POST api/<InspectionData>
        //[HttpPost]
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/<InspectionData>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/<InspectionData>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //}
    }
}
