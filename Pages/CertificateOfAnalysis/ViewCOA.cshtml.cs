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
                COAdata = _context.COAArchieveContext.Where(a => a.CreationDateTime > startDateInput && a.CreationDateTime < endDateInput.AddDays(1) && a.MaterialID.Contains(material)).ToList();
            }
            else
            {
                COAdata = _context.COAcontext.Where(a => a.CreationDateTime > startDateInput && a.CreationDateTime < endDateInput.AddDays(1)).ToList();
            }
        }
        public List<Report.Models.CertificateOfAnalysis> GetInspectMaterial()
        {
            if (_context.COAcontext != null && _context.COAcontext.Count() > 0)
            {
                Material = _context.COAcontext.AsEnumerable().DistinctBy(a => a.MaterialID).ToList();
            }
            else
            {
                Material = _context.COAcontext.ToList();
            }

            return Material;
        }
    }
}
