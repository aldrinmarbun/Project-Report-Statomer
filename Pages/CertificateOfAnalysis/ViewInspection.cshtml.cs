using DocumentFormat.OpenXml.Drawing.Charts;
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

        public ViewInspectionModel(ReportContext context)
        {
            _context = context;

        }

        public ActionResult OnPostSyncData()
        {
            // DateOnly tanggalDari2 = !string.IsNullOrEmpty(Request.Form["dariTanggal2"]) ? DateOnly.Parse(Request.Form["dariTanggal2"]) : DateOnly.MinValue;
            // DateOnly tanggalSampai2 = !string.IsNullOrEmpty(Request.Form["sampaiTanggal2"]) ? DateOnly.Parse(Request.Form["sampaiTanggal2"]) : DateOnly.MaxValue;

            ByDSync byDSync = new ByDSync(_context);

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
            //endmonth = endmonth.Value.AddDays(1);
            int p = 1;
            int s = 10;
            if (_context.InspectionContext != null)
            {
                //filter for material
                if (material != null)
                {
                    inspectionFull = _context.InspectionContext
                                            .Where(f => f.CreationDateTime >= month && f.CreationDateTime < endmonth && f.MaterialID.Contains(material))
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
                                                    CreationDateTime = f.f.CreationDateTime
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
                        .Where(f => f.CreationDateTime >= month && f.CreationDateTime < endmonth)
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
                                CreationDateTime = f.f.CreationDateTime
                            }
                        )
                        .AsEnumerable()                          // Convert to in-memory processing
                        .DistinctBy(a => a.InspectionID)         // Apply DISTINCT equivalent
                        .OrderBy(a => a.InspectionID)            // Apply ORDER BY
                        .ToList();
                }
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
    }
}
