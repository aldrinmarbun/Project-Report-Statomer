namespace TaxIdnProject.App_Data
{
    public class ReportURI
    {

        public static IReadOnlyDictionary<string, string> ReportUriDictionary { get; } = new Dictionary<string, string>() 
        {
            /*!!ENSURE EXIST!!*/ 
            {"FinancialReport", "/Reports_Testing/UNDER CONSTRUCTION/Report_Finance"}           // Finance Report from Finance Module
        };


    }
}
