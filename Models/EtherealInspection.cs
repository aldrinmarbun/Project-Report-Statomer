

namespace TaxIdnProject.Models
{
    public class EtherealInspection
    {
        public string IdentifiedStockID { get; set; }
        public string InspectionID { get; set; }
        public string MaterialGroup { get; set; }
        public string MaterialID { get; set; }
        public List<FindingInspection> FindingData { get; set; }



        public string getInspectionIdentity()
        {
            // 246D241(1194)
            return $"{this.IdentifiedStockID}({this.InspectionID})";
        }
        public string getMaterialIdentity()
        {
            //(STM - 65S)S65S - JMB
            return $"({this.MaterialGroup}){this.MaterialID}";
        }

        public string getFindingValue(string findingName)
        {

            return this.FindingData.Where<FindingInspection>(ff => ff.FindingName.Equals(findingName)).FirstOrDefault()?.FindingValue ?? "";

        }
        public void complementFinding(EtherealInspection other)
        {

            // From this to Other
            foreach (FindingInspection finding in other.FindingData)
            {
                if (!this.FindingData.Any(ff => ff.FindingName.Equals(finding.FindingName)))
                {

                    this.FindingData.Add(new FindingInspection()
                    {
                        FindingName = finding.FindingName,
                        FindingUOM = finding.FindingUOM,
                        FindingValue = "-",
                        FindingSpesification = finding.FindingSpesification
                    });

                }

            }

            this.distinctFindings();

        }

        public void distinctFindings()
        {
            this.FindingData = this.FindingData.DistinctBy(ff => ff.FindingName).ToList();
        }
    }
}
