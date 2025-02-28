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

        public async void OnPostViewData(DateTime? month, DateTime? endmonth, string? material)
        {
            endmonth = endmonth.Value.AddDays(1);
            int p = 1;
            int s = 10;
            if (_context.InspectionContext != null)
            {

                //filter for material
                if (material != null)
                {
                    inspectionFull = _context.
                    InspectionContext.
                    Where(a => a.CreationDateTime >= month && a.CreationDateTime < endmonth && a.MaterialID.Contains(material)).
                    Join(_context.InspectionFindingContext, f => f.InspectionID, i => i.InspectionID, (f, i) =>
                    new InspectionFull()
                    {
                        InspectionID = f.InspectionID,
                        MaterialID = f.MaterialID,
                        Description = f.Description,
                        UnitCode = f.UnitCode,
                        IdentifiedStockID = i.IdentifiedStockID
                    })
                    .AsEnumerable()
                    .DistinctBy(a => a.InspectionID)
                    .OrderBy(a => a.InspectionID)
                    .ToList();
                }
                else{
                    //filter for no material
                    inspectionFull = _context.
                    InspectionContext.
                    Where(a => a.CreationDateTime >= month && a.CreationDateTime < endmonth).
                    Join(_context.InspectionFindingContext, f => f.InspectionID, i => i.InspectionID, (f, i) =>
                    new InspectionFull()
                    {
                        InspectionID = f.InspectionID,
                        MaterialID = f.MaterialID,
                        Description = f.Description,
                        UnitCode = f.UnitCode,
                        IdentifiedStockID = i.IdentifiedStockID
                    })
                    .AsEnumerable()
                    .DistinctBy(a => a.InspectionID)
                    .OrderBy(a => a.InspectionID)
                    .ToList();
                }

                //check if the filter get data
                if (inspectionFull.Count() == 0) {
                    Message = "No Data Matches!";
                }
                else
                {
                    Message = "Filter Data Sucessfull!";
                }
                
            }
            else{
                Message = "No Data in Database!";
            }

            //return RedirectToPage("/CertificateOfAnalysis/ViewInspection");
            //            .Skip((p - 1) * s)
            //.Take(s)
        }

    }
}
