namespace TaxIdnProject.Models
{
    public class InspectionCOA
    {
        public string COADate { get; set; }
        public string? COANumber { get; set; }
        public string? COARemark { get; set; }
        public List<EtherealInspection> InspectionData { get; set; }
    }
}
