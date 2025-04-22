using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System.Text;
using TaxIdnProject.InternalService;

namespace TaxIdnProject.Data
{
    public class SyncFinance
    {

        /// <summary>
        /// Synchronizes invoices within the specified date range using the resultProcessInvoiceItem logic.
        /// </summary>
        /// <param name="context">The database context used to access reporting data.</param>
        /// <param name="startDate">The start date of the synchronization interval.</param>
        /// <param name="endDate">The end date of the synchronization interval.</param>
        /// <param name="lockService">The locking service used to manage concurrency during synchronization.</param>
        /// <param name="retry">The number of retry attempts in case of failure (default is 3).</param>
        /// <param name="isDebug">Indicates whether debug mode is enabled.</param>
        /// <returns>A string indicating the result or status of the synchronization process.</returns>
        public static string SyncOutwardBank(
            ReportContext context,
            DateTime startDate,
            DateTime endDate,
            FinanceLockService lockSevice,
            int retry = 3,
            bool isDebug = false)
        {

            // Legal Processing TypeCode
            //List<string> allowedProcessingType = new List<string>() { "CI" };

            // Container
            List<OutwardBank> OutwardBankContainer = new List<OutwardBank>();

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlOutwardBank = _param.uriAPI["OutwardBank"];
            string urlFormatted = _param.uriAPI["OutwardBank"] + _param.uriAPI["OutwardBankExpand"];

            string startDateFormated = startDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");
            string endDateFormated = endDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");

            // 2024-12-11T00:00:00 

            // Using max possible
            int skipAmount = 0;
            int skipStep = 1;
            //int skipStep = 100;

            // Loop Condition
            bool moreFetch = true;


            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentInvoiceUrl = String.Format(urlFormatted, skipAmount, startDateFormated, endDateFormated);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentInvoiceUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;
                    skipAmount += skipStep;

                    // Metric
                    //DateTime _startParse = DateTime.Now;

                    //foreach (JObject invoiceEntry in resultsArray)
                    //{
                    //    (CustInvoice custInvoice,
                    //     List<CustInvoiceItem> custInvoiceItems)
                    //     parsedInvoiceData = ParseInvoiceEntry(context, invoiceEntry, _client,
                    //                                           urlSalesOrder, urlRateTarget);
                    //    invoiceContainer.Add(parsedInvoiceData);
                    //}

                    //// DEBUG
                    //TimeSpan _avgParseTime = (DateTime.Now - _startParse).Divide(resultsArray.Count);
                    //string debugAvgParseTime = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Average Parse Time : {_avgParseTime.ToString(@"d\.hh\:mm\.fff")}";
                    //DebugInvoice(debugAvgParseTime, isDebug);


                }
            }


            string result = "";
            //lock (lockSevice)
            //{
            //    result = SyncInvoiceToDatabase(context, ref invoiceContainer);
            //    // Process it and add to DB
            //    List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)> processInvoiceResultArray = SyncAndProcessRawInvoice(context, invoiceContainer);

            //}
            return result;
        }
    }
}

