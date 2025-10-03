namespace TaxIdnProject.App_Data
{
    public class ReportURI
    {

        public static IReadOnlyDictionary<string, string> ReportUriDictionary { get; } = new Dictionary<string, string>()
        {
            /*!!ENSURE EXIST!!*/
            // Finance Module
            { "FinancialReport", "/v2/FinanceModule/ReportFinance"},           // Finance Report from Finance Module
            { "FinancialReportReceipt", "/v2/FinanceModule/ReportFinance_Receipt"},           // Finance Report from Finance Module
            { "OutwardBank", "/v2/FinanceModule/Outward Bank Transfer_ V1"},

            // Marketing Module
            { "Invoice", "/v2/MarketingModule/CustomerInvoiceTemplate"},
            { "DeliveryNote", "/v2/MarketingModule/DeliveryNote"},
            { "SalesDetailCustomerIDR", "/v2/MarketingModule/Sales Report Detail - Customer IDR"},
            { "SalesDetailCustomerUSD", "/v2/MarketingModule/Sales Report Detail - Customer USD"},
            { "SalesDetailInvoiceIDR", "/v2/MarketingModule/Sales Report Detail - Invoice IDR"},
            { "SalesDetailInvoiceUSD", "/v2/MarketingModule/Sales Report Detail - Invoice USD"},
            { "SalesOffGradeCustomerIDR", "/v2/MarketingModule/Sales Report Detail OffGrade - Customer IDR"},
            { "SalesOffGradeCustomerUSD", "/v2/MarketingModule/Sales Report Detail OffGrade - Customer USD"},
            { "SalesOffGradeInvoiceIDR", "/v2/MarketingModule/Sales Report Detail OffGrade - Invoice IDR"},
            { "SalesOffGradeInvoiceUSD", "/v2/MarketingModule/Sales Report Detail OffGrade - Invoice USD"},
            { "SalesSummaryIDR", "/v2/MarketingModule/SalesReportV4_IDR" },
            { "SalesSummaryUSD", "/v2/MarketingModule/SalesReportV4_USD" },

            // QC Module
            { "COASingle", "/v2/QCModule/Report_CertificateOfAnalysis_SingleID"},
            { "COADouble", "/v2/QCModule/Report_CertificateOfAnalysis_TwoID"},

            // Accounting Module
            { "AdministrationDetailInterval", "/v2/AccountingModule/AdministrationExpenses_Interval_Detail"},
            { "AdministrationSummaryInterval", "/v2/AccountingModule/AdministrationExpenses_Interval_Summary"},
            { "AdministrationDetailMonthly", "/v2/AccountingModule/AdministrationExpenses_Monthly_Detail"},
            { "AdministrationSummaryMonthly", "/v2/AccountingModule/AdministrationExpenses_Monthly_Summary"},
            { "BalanceOfFinishedGoodInterval", "/v2/AccountingModule/BalanceOfGoods_Interval"},
            { "BalanceOfFinishedGoodMonthly", "/v2/AccountingModule/BalanceOfGoods_Monthly"},
            { "BalanceOfRawMatInterval", "/v2/AccountingModule/BalanceOfRawMat_Interval"},
            { "BalanceOfRawMatMonthly", "/v2/AccountingModule/BalanceOfRawMat_Monthly"},
            { "BalanceSheetDetailInterval", "/v2/AccountingModule/BalanceSheet_Detail_Interval"},
            { "BalanceSheetDetailMonthly", "/v2/AccountingModule/BalanceSheet_Detail_Monthly"},
            { "BalanceSheetSummaryInterval", "/v2/AccountingModule/BalanceSheet_Summary_Interval"},
            { "BalanceSheetSummaryMonthly", "/v2/AccountingModule/BalanceSheet_Summary_Monthly"},
            { "ProfitAndLossDetailMonthly", "/v2/AccountingModule/ProfitAndLoss_Detail"},
            { "ProfitAndLossDetailInterval", "/v2/AccountingModule/ProfitAndLoss_Detail_Interval"},
            { "ProfitAndLossSummaryMonthly", "/v2/AccountingModule/ProfitAndLoss_Summary"},
            { "ProfitAndLossSummarynterval", "/v2/AccountingModule/ProfitAndLoss_Summary_Interval"}
        };


    }
}
