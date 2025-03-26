namespace TaxIdnProject.Models
{
    public class InspectionCOA
    {
        public string COADate { get; set; }
        public string? COANumber { get; set; }
        public List<EtherealInspection> InspectionData { get; set; }

    }
}
