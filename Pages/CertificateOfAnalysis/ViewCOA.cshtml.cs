using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Newtonsoft.Json.Bson;
using Report.Data;
using Report.Models;

namespace TaxIdnProject.Pages.CertificateOfAnalysis
{
    public class ViewCOAModel : PageModel
    {
        public List<Report.Models.CertificateOfAnalysisArchive> COAdata { get; set; }

        public List<Report.Models.CertificateOfAnalysisArchive> Material { get; set; }

        private readonly ReportContext _context;

        public ReportContext _GetContext { get { return _context; } }

        public ViewCOAModel(ReportContext context)
        {
            _context = context;

        }
        public void OnPostViewData(DateTime startDateInput, DateTime endDateInput, string? material) {
            if(material != null && material != "")
            {
                COAdata = _context.COAArchieveContext.Where(a => a.generationTimestamp > startDateInput && a.generationTimestamp < endDateInput.AddDays(1) && a.materialIdentity.Contains(material)).ToList();
            }
            else
            {
                COAdata = _context.COAArchieveContext.Where(a => a.generationTimestamp > startDateInput && a.generationTimestamp < endDateInput.AddDays(1)).ToList();
            }
        }
        public List<Report.Models.CertificateOfAnalysisArchive> GetInspectMaterial()
        {
            if (_context.COAArchieveContext != null && _context.COAArchieveContext.Count() > 0)
            {
                Material = _context.COAArchieveContext.AsEnumerable().DistinctBy(a => a.materialIdentity).ToList();
            }
            else
            {
                Material = _context.COAArchieveContext.ToList();
            }

            return Material;
        }
    }
}
