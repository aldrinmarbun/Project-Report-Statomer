using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
                            [FromQuery] string endDate = "9999-12-32") {


      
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
                               .Where<Inspection>(a => a.MaterialID.ToUpper().Contains(matId.ToUpper()) 
                                                    && (a.ProductionDateTime >= startDateTime && a.ProductionDateTime < endDateTime))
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

            List<string> Identifieds_StockId_List =
                await _context.InspectionContext
                               .Where<Inspection>(a => a.MaterialID.ToUpper().Contains(matId.ToUpper())
                                                    && (a.ProductionDateTime >= startDateTime && a.ProductionDateTime < endDateTime))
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
