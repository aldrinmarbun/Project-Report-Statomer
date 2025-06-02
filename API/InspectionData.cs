using System.Collections;
using System.Text;
using MaintainCustInvoiceRequest;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Models;
using TaxIdnProject.App_Data;
using TaxIdnProject.Data;
using TaxIdnProject.Models;
using TaxIdnProject.SSRS;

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
        private readonly COANumberService _coaNum;
        public InspectionData(ReportContext context, COANumberService coaNum)
        {
            _context = context;
            _coaNum = coaNum;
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
        public async Task<ActionResult<IEnumerable<string>>> GetInspectionSuggestion([FromQuery] string? inp, [FromQuery] string? parentInspID) {

                        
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
                (string? code, string? name, string? value)> 
                packFinding = findingObject => {
                return (findingObject.FindingCode ,findingObject.FindingName, findingObject.FindingValue);
            };

            List<(string? code, string? name, string? value)> temp = this._context.InspectionFindingContext
                .Where<InspectionFinding>(insFin => insFin.InspectionID.Equals(inspID))
                .Select(insFin => packFinding(insFin)).ToList();

            foreach ((string? code, string? name, string? value) entry in temp) {
                if (!string.IsNullOrEmpty(entry.name)) {
                    string findingNameFormatted = this._context.InspectionMasterContext.Where(d => d.FindingCode.Equals(entry.code)).SingleOrDefault()?.FindingName ?? entry.name;
                    returnResult[findingNameFormatted] = entry.value;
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

        // POST api/<InspectionData>/GenerateNewCOAReport
        // @Deprecated
        [HttpPost("GenerateNewCOAReport")]
        public async Task<ActionResult<string>> PostNewCOAReport([FromBody] string? b64Json)
        {
            //Console.WriteLine($"b64Json : {b64Json}");


            if (string.IsNullOrEmpty(b64Json))
            {
                return BadRequest();
            }
            else {
                // This deconstruction of JObject
                DateTime COADate;
                JArray InspectionData;
                List<EtherealInspection> EthInspList = new List<EtherealInspection>();



                string b64JsonObject = b64Json;
                string b64Str = b64JsonObject;


                // Convert B64URL to B64
                b64Str = B64Manipulation.DecodeB64URLToB64Base(b64Str);
                JObject jObj;
                try
                {
                    // Try to parse the intpu @b64Str
                    jObj = JObject.Parse(Encoding.ASCII.GetString(Convert.FromBase64String(b64Str)));
                }
                catch {
                    return BadRequest();
                }



                string tempSingle = "{{\"num\" : \"{0}\"," +
                                        " \"analysisInspection\" : \"{1}\"," +
                                        " \"unit\" : \"{2}\"," +
                                        " \"result\" : \"{3}\"," +
                                        " \"specProd\" : \"{4}\"," +
                                        " \"testMethod\" : \"{5}\"" +
                                        "}}";


                string tempDouble = "{{\"num\" : \"{0}\"," +
                                        " \"analysisInspection\" : \"{1}\"," +
                                        " \"unit\" : \"{2}\"," +
                                        " \"result\" : \"{3}\"," +
                                        " \"result2\" : \"{4}\"," +
                                        " \"specProd\" : \"{5}\"," +
                                        " \"testMethod\" : \"{6}\"" +
                                        "}}";

                bool isSingle = true;
                JArray finalResult = new JArray();

                List<string> tempContainer = new List<string>();
                //COADate = jObj.GetValue<DateTime>("COADate");
                InspectionData = (JArray) jObj.GetValue("InspectionData");
                COADate = (DateTime) jObj.GetValue("COADate");

                foreach (JObject inspectionDataObject in InspectionData)
                {
                    EthInspList.Add(JsonConvert.DeserializeObject<EtherealInspection>(inspectionDataObject.ToString()));
                }

                if (EthInspList.Count == 2)
                {
                    EthInspList[0].distinctFindings();
                    EthInspList[1].distinctFindings();

                    EthInspList[0].complementFinding(EthInspList[1]);
                    EthInspList[1].complementFinding(EthInspList[0]);
                    isSingle = false;
                }
                else if (EthInspList.Count > 2 || EthInspList.Count < 1)
                {
                    throw new Exception("Invalid Identified Stock Input");
                }

                EthInspList = EthInspList.OrderByDescending(eInsp => eInsp.IdentifiedStockID).ToList();
                EtherealInspection insp1 = EthInspList[0];
                EtherealInspection insp2 = null;

                if (!isSingle)
                {
                    insp2 = EthInspList[1];
                }

                // FORMAT ---> IdentifiedStock
                //      242D078(364) --> 242D078(364);242D078(374)
                string IdentfiedPacked = isSingle
                        ? $"{insp1.IdentifiedStockID}({insp1.InspectionID})"
                        : $"{insp1.IdentifiedStockID}({insp1.InspectionID});"
                        + $"{insp2.IdentifiedStockID}({insp2.InspectionID})";

                // materialIdentity
                // (STM-65S)S65S-WVN[1234];(STM-65S)S65S-JMB[8746]
                string materialPacked = isSingle
                        ? $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}]"
                        : $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}];"
                        + $"({insp2.MaterialGroup}){insp2.MaterialID}[{insp2.InspectionID}]";



                string LotNo = isSingle
                        ? string.Format(tempSingle, "1", "Lot No", "-", insp1.IdentifiedStockID, "-", "-")
                        : string.Format(tempDouble, "1", "Lot No", "-", insp1.IdentifiedStockID, insp2.IdentifiedStockID, "-", "-");

                string Grade = isSingle
                        ? string.Format(tempSingle, "2", "Grade", "-", insp1.MaterialGroup, "-", "-")
                        : string.Format(tempDouble, "2", "Grade", "-", insp1.MaterialGroup, insp2.MaterialGroup, "-", "-");

                tempContainer.Add(LotNo);
                tempContainer.Add(Grade);


                List<string> FindingString = new List<string>();
                foreach (string findingName in insp1.FindingData.Select(fd => fd.FindingName).ToList())
                {
                    string res = "";
                    if (isSingle)
                    {
                        FindingInspection currFinding = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        res = string.Format(tempSingle, "3", currFinding.FindingName.Replace("\"", "\\\""),
                                            currFinding.FindingUOM, currFinding.FindingValue,
                                            currFinding.FindingSpesification, "-");

                        tempContainer.Add(res);
                    }
                    else
                    {
                        FindingInspection currFindingIns1 = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        FindingInspection currFindingIns2 = insp2.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();

                        res = string.Format(tempDouble, "3", currFindingIns1.FindingName.Replace("\"", "\\\""),
                                            currFindingIns1.FindingUOM, currFindingIns1.FindingValue,
                                            currFindingIns2.FindingValue,
                                            currFindingIns1.FindingSpesification, "-");
                        tempContainer.Add(res);
                    }

                }

                tempContainer.ForEach((insString) => {
                    //Console.WriteLine(insString);
                    finalResult.Add(JsonConvert.DeserializeObject(insString));
                });


                //Console.WriteLine(finalResult.ToString());
                //COADate

                CertificateOfAnalysisArchive a = GenerateCOA(
                    isSingle: isSingle,
                    rawInput: jObj,
                    jsonInspectionData: finalResult,
                    coaDate: COADate,
                    coaRemark: "",
                    packedIdentifiedStock: IdentfiedPacked,
                    packedMaterialInfo: materialPacked);

                if (a == null)
                {
                    // Not Supposed to happen
                    return BadRequest();
                }
                else
                {
                    if (!_context.COAArchieveContext
                            .Any(ca => ca.COAnum.Equals(a.COAnum)))
                    {
                        _context.COAArchieveContext.Add(a);
                        _context.SaveChanges();
                        string safeCoa = B64Manipulation.EncodeB64BaseToB64URL(System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(a.COAnum)));
                        return Created($"~/PreviewCOA/{safeCoa}", a.COAnum);
                    }

                }






            }


            // Unreachable Code 
            return BadRequest();
        }

        // POST api/<InspectionData>/v2/GenerateNewCOAReport
        [HttpPost("v2/GenerateNewCOAReport")]
        public async Task<ActionResult<string>> PostNewCOAReportV2([FromBody] InspectionCOA coaData)
        {
            //Console.WriteLine($"b64Json : {b64Json}");
            string b64Json = JsonConvert.SerializeObject(coaData);
            b64Json = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(b64Json));


            if (string.IsNullOrEmpty(b64Json))
            {
                return BadRequest();
            }
            else
            {
                // This deconstruction of JObject
                DateTime COADate;
                JArray InspectionData;
                string COARemark = "";
                List<EtherealInspection> EthInspList = new List<EtherealInspection>();



                string b64JsonObject = b64Json;
                string b64Str = b64JsonObject;


                // Convert B64URL to B64
                b64Str = B64Manipulation.DecodeB64URLToB64Base(b64Str);
                JObject jObj;
                try
                {
                    // Try to parse the intpu @b64Str
                    jObj = JObject.Parse(Encoding.ASCII.GetString(Convert.FromBase64String(b64Str)));

                    // If jObj have no 
                }
                catch
                {
                    return BadRequest();
                }



                string tempSingle = "{{\"num\" : \"{0}\"," +
                                        " \"analysisInspection\" : \"{1}\"," +
                                        " \"unit\" : \"{2}\"," +
                                        " \"result\" : \"{3}\"," +
                                        " \"specProd\" : \"{4}\"," +
                                        " \"testMethod\" : \"{5}\"" +
                                        "}}";


                string tempDouble = "{{\"num\" : \"{0}\"," +
                                        " \"analysisInspection\" : \"{1}\"," +
                                        " \"unit\" : \"{2}\"," +
                                        " \"result\" : \"{3}\"," +
                                        " \"result2\" : \"{4}\"," +
                                        " \"specProd\" : \"{5}\"," +
                                        " \"testMethod\" : \"{6}\"" +
                                        "}}";

                bool isSingle = true;
                JArray finalResult = new JArray();

                List<string> tempContainer = new List<string>();
                //COADate = jObj.GetValue<DateTime>("COADate");
                InspectionData = (JArray)jObj.GetValue("InspectionData");
                COADate = (DateTime)jObj.GetValue("COADate");
                COARemark = jObj.GetValue("COARemark")?.ToString() ?? "";


                foreach (JObject inspectionDataObject in InspectionData)
                {
                    EthInspList.Add(JsonConvert.DeserializeObject<EtherealInspection>(inspectionDataObject.ToString()));
                }

                if (EthInspList.Count == 2)
                {
                    EthInspList[0].distinctFindings();
                    EthInspList[1].distinctFindings();

                    EthInspList[0].complementFinding(EthInspList[1]);
                    EthInspList[1].complementFinding(EthInspList[0]);
                    isSingle = false;
                }
                else if (EthInspList.Count > 2 || EthInspList.Count < 1)
                {
                    throw new Exception("Invalid Identified Stock Input");
                }

                EthInspList = EthInspList.OrderByDescending(eInsp => eInsp.IdentifiedStockID).ToList();
                EtherealInspection insp1 = EthInspList[0];
                EtherealInspection insp2 = null;

                if (!isSingle)
                {
                    insp2 = EthInspList[1];
                }

                // FORMAT ---> IdentifiedStock
                //      242D078(364) --> 242D078(364);242D078(374)
                string IdentfiedPacked = isSingle
                        ? $"{insp1.IdentifiedStockID}({insp1.InspectionID})"
                        : $"{insp1.IdentifiedStockID}({insp1.InspectionID});"
                        + $"{insp2.IdentifiedStockID}({insp2.InspectionID})";

                // materialIdentity
                // (STM-65S)S65S-WVN[1234];(STM-65S)S65S-JMB[8746]
                string materialPacked = isSingle
                        ? $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}]"
                        : $"({insp1.MaterialGroup}){insp1.MaterialID}[{insp1.InspectionID}];"
                        + $"({insp2.MaterialGroup}){insp2.MaterialID}[{insp2.InspectionID}]";



                string LotNo = isSingle
                        ? string.Format(tempSingle, "1", "Lot No", "-", insp1.IdentifiedStockID, "-", "-")
                        : string.Format(tempDouble, "1", "Lot No", "-", insp1.IdentifiedStockID, insp2.IdentifiedStockID, "-", "-");

                string Grade = isSingle
                        ? string.Format(tempSingle, "2", "Grade", "-", insp1.MaterialGroup, "-", "-")
                        : string.Format(tempDouble, "2", "Grade", "-", insp1.MaterialGroup, insp2.MaterialGroup, "-", "-");

                tempContainer.Add(LotNo);
                tempContainer.Add(Grade);


                List<string> FindingString = new List<string>();
                foreach (string findingName in insp1.FindingData.Select(fd => fd.FindingName).ToList())
                {
                    string res = "";
                    if (isSingle)
                    {
                        FindingInspection currFinding = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        res = string.Format(tempSingle, "3", currFinding.FindingName.Replace("\"", "\\\""),
                                            currFinding.FindingUOM, currFinding.FindingValue,
                                            currFinding.FindingSpesification, "-");

                        tempContainer.Add(res);
                    }
                    else
                    {
                        FindingInspection currFindingIns1 = insp1.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();
                        FindingInspection currFindingIns2 = insp2.FindingData.Where(fd => fd.FindingName.Equals(findingName)).Single();

                        res = string.Format(tempDouble, "3", currFindingIns1.FindingName.Replace("\"", "\\\""),
                                            currFindingIns1.FindingUOM, currFindingIns1.FindingValue,
                                            currFindingIns2.FindingValue,
                                            currFindingIns1.FindingSpesification, "-");
                        tempContainer.Add(res);
                    }

                }

                tempContainer.ForEach((insString) => {
                    //Console.WriteLine(insString);
                    finalResult.Add(JsonConvert.DeserializeObject(insString));
                });


                //Console.WriteLine(finalResult.ToString());
                //COADate

                CertificateOfAnalysisArchive currentCOA = GenerateCOA(
                    isSingle: isSingle,
                    rawInput: jObj,
                    jsonInspectionData: finalResult,
                    coaDate: COADate,
                    // Add coaRemark: COARemark,
                    coaRemark: COARemark,
                    packedIdentifiedStock: IdentfiedPacked,
                    packedMaterialInfo: materialPacked);

                if (currentCOA == null)
                {
                    // Not Supposed to happen
                    return BadRequest();
                }
                else
                {
                    if (!_context.COAArchieveContext
                            .Any(ca => ca.COAnum.Equals(currentCOA.COAnum)))
                    {
                        _context.COAArchieveContext.Add(currentCOA);
                        _context.SaveChanges();
                        string safeCoa = B64Manipulation.EncodeB64BaseToB64URL(System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(currentCOA.COAnum)));
                        return Created($"~/PreviewCOA/{safeCoa}", currentCOA.COAnum);
                    }

                }






            }


            // Unreachable Code 
            return BadRequest();
        }


        // Need to return the same format as in DB EFCore
        // Add note too incase generation failed, SSRS unreachable etc.
        // Will return a null in PDFData and Note saying ecountered problem with SSRS
        // Error in parsing before _prvision new COA Number is irrelevant to Archive
        //      Since the rolling number is not affected
        private CertificateOfAnalysisArchive GenerateCOA(
            bool isSingle,
            string packedMaterialInfo,
            string packedIdentifiedStock,
            JObject rawInput,
            string coaRemark,
            JArray jsonInspectionData,
            DateTime coaDate)
        {

            /// isSingle                : noting that its a single 
            /// packedMaterialInfo      : packed materialInfo for the db
            /// packedIdentifiedStock   : packed IdentifiedStockID and InspectionID
            ///                           IdentifiedStockID(InspectionID);IdentifiedStockID(InspectionID) 
            ///                           last ; ommited on purpose
            /// rawInput                : JsonObject received from FrontEnd, un-altered for db too
            /// jsonInspectionData      : input for  SP contains JArray in 
            ///                           [{num, analysis, instpection, etc}] a Array that can be easly 
            ///                           have converted to string using ToString()
            /// coaDate                 : COA Date, input date_ for backdateing COA       
            /// coaRemark               : Remark for COA                   


            // For SSRS Paramter
            Dictionary<string, object> reportParameter = new Dictionary<string, object>();

            // Contains Info
            CertificateOfAnalysisArchive result = new CertificateOfAnalysisArchive();

            result.inspectionIdentity = packedIdentifiedStock;
            result.materialIdentity = packedMaterialInfo;
            result.COAdate = coaDate;
            result.jsonObject = rawInput.ToString();
            result.fgActive = "y";
            result.COAnum = "SSRS ERROR";

            // Here for hoisting
            string coaNum = "";

            if (jsonInspectionData == null)
            {
                throw new ArgumentNullException(nameof(jsonInspectionData));
            }
            else
            {

                if (jsonInspectionData.Count < 2)
                {
                    //throw new Exception("Failure to parse, maybe remove \", \' or ecape character from input.");
                    throw new Exception("Minimum data have not reached.");
                }
                // FOR COANUM
                // OnlyTake Last 4 char
                DateTime _generationTimeStamp = DateTime.Now;
                int _provisionCOANumber = this._coaNum.getNewCOANumber(_generationTimeStamp);
                //int _provisionCOANumber = 21;

                string formatedCoaNumber = $"0000000000000{_provisionCOANumber.ToString()}";
                formatedCoaNumber = formatedCoaNumber.Substring(formatedCoaNumber.Length - 4);
                coaNum = $"{formatedCoaNumber}/STM/IC/{_generationTimeStamp.ToString("MMM/yyyy").ToUpper()}";



                reportParameter["IdentifiedStocks"] = packedIdentifiedStock;
                reportParameter["COADate"] = coaDate;
                reportParameter["COANum"] = coaNum;
                reportParameter["jsonInput"] = jsonInspectionData.ToString();
                reportParameter["COARemark"] = coaRemark;

                int numberOfCOANumber = isSingle ? 1 : 2;
                byte[] pdfBytes = this.GenerateCOAPDF(numberOfCOANumber, reportParameter);
                rawInput["COANumber"] =  coaNum;
                result.generationTimestamp = _generationTimeStamp;


                // If bytes is Empty
                //  --> then Note an SSRS Error
                if (pdfBytes.Length == 0)
                {
                    result.Note = "SSRS Encountered an Error";
                    result.fgActive = "n";
                }
                else
                {
                    try
                    {
                        result.pdfData = Convert.ToBase64String(pdfBytes);
                        result.COAnum = coaNum;
                        result.jsonObject = rawInput.ToString();
                    }
                    catch
                    {
                        result.Note = "[x] Failed to Prepare PDF Files";
                        result.fgActive = "n";
                    }
                }


                return result;



                //this.COANumber = formatedCoaNumber;

            }

            //if (reportParameter.Keys.Count == 0)
            //{
            //    result.COAnum = coaNum;
            //    result.Note = "Missing Paramter, and COA Number already RolledUp";
            //    result.fgActive = "n";
            //    result.generationTimestamp = DateTime.Now;
            //    return result;
            //}
            //else {


            //   //Actual
            //    return result;
            //}
            //Here is null terminator
            return null;


        }
        //new Dictionary<string, object>()
        //Change on Prod
        private byte[] GenerateCOAPDF(int coaAmount, Dictionary<string, object> param)
        {
            // Hardcoded Harus ada format baru
            // Dan SP baru
            //string url_Single = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_SingleID_V5";
            //string url_Double = "/Reports_Testing/UNDER CONSTRUCTION/" + "Report_CertificateOfAnalysis_TwoID_V6";

            string url_Single = ReportURI.ReportUriDictionary["COASingle"];
            string url_Double = ReportURI.ReportUriDictionary["COADouble"];

            string currUrl = coaAmount == 1 ? url_Single : url_Double;

            byte[] resultArray;
            Task<byte[]> a;

            try
            {
                if (coaAmount == 1)
                {
                    a = SSRSDownloader.GenerateSSRSReportV2(reportPath: url_Single, parameters: param);
                    a.Wait();
                    resultArray = a.Result;

                }
                else if (coaAmount == 2)
                {
                    a = SSRSDownloader.GenerateSSRSReportV2(reportPath: url_Double, parameters: param);
                    a.Wait();
                    resultArray = a.Result;
                }
                else
                {
                    resultArray = new byte[] { };
                }


            }
            catch
            {
                // Failure state
                return new byte[] { };
            }



            return resultArray;
        }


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
