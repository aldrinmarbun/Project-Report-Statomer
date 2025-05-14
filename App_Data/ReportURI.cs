namespace TaxIdnProject.App_Data
{
    public class ReportURI
    {

        public static IReadOnlyDictionary<string, string> ReportUriDictionary { get; } = new Dictionary<string, string>() 
        {
            /*!!ENSURE EXIST!!*/ 
            {"FinancialReport", "/v2/FinanceModule/ReportFinance"}           // Finance Report from Finance Module
        };


    }
}
