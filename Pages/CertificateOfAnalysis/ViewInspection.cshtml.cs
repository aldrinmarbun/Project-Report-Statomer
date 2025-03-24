using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Report.Data;
using Report.Models;
using System.ComponentModel.DataAnnotations;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class ViewInspectionModel : PageModel
    {
        [TempData]
        public string? Message { get; set; }

        [TempData]
        public string Warning { get; set; }

        public int CurrentPage { get; set; } = 1;
        public int Count { get; set; }
        public int PageSize { get; set; } = 10;

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateFrom { get; set; } //= DateOnly.FromDateTime(DateTime.Now);

        [BindProperty, DataType(DataType.Date), DisplayFormat(DataFormatString = "{0:dd-MM-yyyy}", ApplyFormatInEditMode = true)]
        public DateTime DateTo { get; set; } //= DateOnly.FromDateTime(DateTime.Now).AddDays(-7);

        public int TotalPages => (int)Math.Ceiling(decimal.Divide(Count, PageSize));

        public List<Report.Models.Inspection> inspectdata { get; set; }

        public List<Report.Models.InspectionFinding> findings { get; set; }

        public IList<Report.Models.InspectionFull> inspectionFull { get; set; }

        public IEnumerable<InspectionFull>? fullinspect;

        private readonly ReportContext _context;
        public List<tbInspectionMaster> findingmaster { get; set; }
        public List<string> materialSuggestion { get; set; }

        public string getIdentifiedStockbyDate { get; set; }
        public List<(string findingCode, string findingName)> findingCodeName { get; set; }

        public ViewInspectionModel(ReportContext context)
        {
            findingCodeName = new List<(string findingCode, string findingName)>();
            _context = context;

            //this.getIdentifiedStockbyDate = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionIDByDate`";
            findingmaster = _context.InspectionMasterContext.AsEnumerable<tbInspectionMaster>().DistinctBy(a => a.FindingName).ToList();
            foreach (tbInspectionMaster a in findingmaster)
            {
                Console.WriteLine($"{a}, {a.FindingName}, {a.FindingName}");
                findingCodeName.Add((findingCode: a.FindingCode, findingName: a.FindingName));

            }
            Console.WriteLine("A");

        }

        public void OnGet()
        {
            //findingCodeName = new List<(string findingCode, string findingName)>();
            //this.getIdentifiedStockbyMatURL = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetIDbyMaterial/v2/`";
            this.getIdentifiedStockbyDate = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionIDByDate`";
            this.materialSuggestion = this._context.InspectionContext.Select(ii => ii.MaterialID).Distinct().OrderBy(x => x).ToList();
            //findingCodeName = new List<(string findingCode, string findingName)>();
            findingmaster = _context.InspectionMasterContext.AsEnumerable<tbInspectionMaster>().DistinctBy(a => a.FindingName).ToList();
            //foreach (tbInspectionMaster a in findingmaster)
            //{
            //    Console.WriteLine("A");
            //    findingCodeName.Append<(string findingCode, string findingName)>((findingCode: a.FindingCode, findingName: a.FindingName));

            //}
            //Console.WriteLine("A");

        }

        public ActionResult OnPostSyncData()
        {

            ByDSync byDSync = new ByDSync(_context);
            this.getIdentifiedStockbyDate = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionIDByDate`";
            Task a = byDSync.getInspectionData(DateOnly.FromDateTime(this.DateFrom), DateOnly.FromDateTime(this.DateTo));
            a.Wait();

            Warning = "Loading Complete!";

            return LocalRedirect("/CertificateOfAnalysis/ViewInspection");
        }

        //public async Task OnGet()
        //{
        //    if (inspectionFull != null)
        //    {
        //        inspectionFull = inspectionFull.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
        //    }

        //}

        public void OnPostViewData(DateTime? month, DateTime? endmonth, string? material)
        {
            //findingCodeName = new List<(string findingCode, string findingName)>();
            //findingmaster = _context.InspectionMasterContext.AsEnumerable<tbInspectionMaster>().DistinctBy(a => a.FindingName).ToList();
            //foreach (tbInspectionMaster a in findingmaster)
            //{
            //    findingCodeName.Append<(string findingCode, string findingName)>((findingCode: a.FindingCode, findingName: a.FindingName));

            //}
            //endmonth = endmonth.Value.AddDays(1);
            this.getIdentifiedStockbyDate = $"`{this.HttpContext.Request.Scheme}://{this.HttpContext.Request.Host}/api/InspectionData/GetInspectionIDByDate`";
            int p = 1;
            int s = 10;
            if (_context.InspectionContext != null)
            {
                //filter for material
                if (material != null)
                {
                    inspectionFull = _context.InspectionContext
                                            .Where(f => f.ProductionDateTime >= month 
                                                     && f.ProductionDateTime < endmonth.Value.AddDays(1) 
                                                     && f.MaterialGroup.Contains(material))
                                            .GroupJoin(
                                                _context.InspectionFindingContext,   // Joining table
                                                f => f.InspectionID,                 // Primary key
                                                i => i.InspectionID,                 // Foreign key
                                                (f, i) => new { f, i }               // Creating an anonymous object
                                            )
                                            .SelectMany(
                                                f => f.i.DefaultIfEmpty(),           // Ensuring LEFT JOIN
                                                (f, i) => new InspectionFull         // Selecting required fields
                                                {
                                                    InspectionID = f.f.InspectionID,
                                                    MaterialID = f.f.MaterialID,
                                                    Description = f.f.Description,
                                                    UnitCode = f.f.UnitCode,
                                                    IdentifiedStockID = f.f.IdentifiedStockID ?? "Stock Empty",  // Handle NULL values
                                                    isFindingExist = (i.InspectionID != null) ? "Finding Exist" : "Finding Not Exist",
                                                    CreationDateTime = f.f.CreationDateTime,
                                                    ProductionDateTime = f.f.ProductionDateTime
                                                }
                                            )
                                            .AsEnumerable()                          // Convert to in-memory processing
                                            .DistinctBy(a => a.InspectionID)         // Apply DISTINCT equivalent
                                            .OrderBy(a => a.InspectionID)            // Apply ORDER BY
                                            .ToList();
                }
                else
                {
                    inspectionFull = _context.InspectionContext
                        .Where(f => f.ProductionDateTime >= month && f.ProductionDateTime < endmonth.Value.AddDays(1))
                        .GroupJoin(
                            _context.InspectionFindingContext,   // Joining table
                            f => f.InspectionID,                 // Primary key
                            i => i.InspectionID,                 // Foreign key
                            (f, i) => new { f, i }               // Creating an anonymous object
                        )
                        .SelectMany(
                            f => f.i.DefaultIfEmpty(),           // Ensuring LEFT JOIN
                            (f, i) => new InspectionFull         // Selecting required fields
                            {
                                InspectionID = f.f.InspectionID,
                                MaterialID = f.f.MaterialID,
                                Description = f.f.Description,
                                UnitCode = f.f.UnitCode,
                                IdentifiedStockID = f.f.IdentifiedStockID ?? "Stock Empty",   // Handle NULL values
                                isFindingExist = (i.InspectionID != null) ? "Finding Exist" : "Finding Not Exist",
                                CreationDateTime = f.f.CreationDateTime,
                                ProductionDateTime = f.f.ProductionDateTime
                            }
                        )
                        .AsEnumerable()                          // Convert to in-memory processing
                        .DistinctBy(a => a.InspectionID)         // Apply DISTINCT equivalent
                        .OrderBy(a => a.InspectionID)            // Apply ORDER BY
                        .ToList();
                }

                inspectionFull = inspectionFull.Where<InspectionFull>(ii => !string.IsNullOrEmpty(ii.IdentifiedStockID)).ToList();
                //check if the filter get data
                if (inspectionFull.Count() == 0)
                {
                    //Message = "No Data Matches!";
                    ViewData["Message"] = "No Data Matches!";
                }
                else
                {
                    ViewData["Message"] = "Filter Data Successful";
                }

            }
            else
            {
                ViewData["Message"] = "No Data in Database";
            }

            //return RedirectToPage("/CertificateOfAnalysis/ViewInspection");
            //            .Skip((p - 1) * s)
            //.Take(s)
        }

        public List<Report.Models.Inspection> GetInspectMaterial()
        {
            if (_context.InspectionContext != null && _context.InspectionContext.Count() > 0)
            {
                inspectdata = _context.InspectionContext.AsEnumerable().DistinctBy(a => a.MaterialID).ToList();
            }
            else
            {
                inspectdata = _context.InspectionContext.ToList();
            }
            return inspectdata;
        }

        public List<Report.Models.Inspection> GetInspectMaterialGroup()
        {
            if (_context.InspectionContext != null && _context.InspectionContext.Count() > 0)
            {
                inspectdata = _context.InspectionContext.AsEnumerable().DistinctBy(a => a.MaterialGroup).ToList();
            }
            else
            {
                inspectdata = _context.InspectionContext.ToList();
            }
            return inspectdata;
        }
    }
}
