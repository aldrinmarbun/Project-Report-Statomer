using DocumentFormat.OpenXml.Vml.Office;
using Newtonsoft.Json.Linq;
using NuGet.Packaging;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;

namespace TaxIdnProject.Data
{
    public class DataSyncValidator
    {


        public static int ValidateInvoiceData(ReportContext context, DateTime startDate, DateTime endDate, int retry = 3) {

            // Zeroing Time
            startDate = startDate.Date + new TimeSpan(0, 0, 0);
            endDate = endDate.Date + new TimeSpan(0, 0, 0);


            //tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss")
            string DateFrom = startDate.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
            string DateTo = endDate.AddDays(1).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");


            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes(
                                param.securityWorkcenter["Username"] + ":" +
                                param.securityWorkcenter["Password"]));

            bool changeExist = false;

            using (HttpClient client = new HttpClient()) {
                // Authorization
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                        .AuthenticationHeaderValue
                                        ("Basic", auth);

                // Note 
                // Change le to lt
                // less than or equal -> less than
                string uriAPI =param.uriAPI["InvoiceValidator"];

                int skipEntry = 0;
                int entryAmount = 1968;

                while (entryAmount >= 100) {
                    // Current API
                    string currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry);
                    Console.WriteLine(currApiTarget);


                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    entryAmount = jsonEnumerableData.Count;
                    
                    foreach (JObject entryData in jsonEnumerableData)
                    {

                        // Coallesce to ERROR should never Occur
                        string? InvoiceID = entryData.Value<string?>("ID") ?? "ERROR";
                        //string? CancelIdicator = entryData.Value<string?>("CancellationDocumentIndicator") ?? "ERROR";


                        bool isInvoiceExist = context.CustInvoice.Any<CustInvoice>(ci => ci.InvID.Equals(InvoiceID) && ci.CancellationDocumentIndicator.Equals("false"));
                        if (isInvoiceExist) {
                            CustInvoice oldInvoice = context.CustInvoice.SingleOrDefault<CustInvoice>(ci => ci.InvID.Equals(InvoiceID)) ?? null;
                            oldInvoice.CancellationDocumentIndicator = "true";

                            context.CustInvoice.Update(oldInvoice);
                            changeExist = true;
                        }


                    }



                    // Increase it SkipEntry
                    skipEntry += 100;
                }



                if (changeExist) {

                    context.SaveChanges();
                }
            }

            return 0;
        }

        public static bool ValidatePNLReportData(ReportContext context, int fiscalPeriod, int fiscalYear, int retry = 3) {
            bool resultValidation = true;

            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string PNLReport_URI = param.uriAPI["PNLReportURI"];
            string PNLAdmin_URI = param.uriAPI["PNLReportAdminURI"];

            List<PNLReportData> pnlReportDataList = new List<PNLReportData>();

            using (HttpClient client = new HttpClient()) {
                
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);


                // 
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;


                DateTime syncTime = DateTime.Now;
                while (more2Fetch)
                {

                    string currApiTarget = String.Format(PNLReport_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count > 0;

                    foreach (JObject entryData in jsonEnumerableData)
                    {
                        //9
                        bool isValidInPNL = true;

                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;


                        isValidInPNL = isValidInPNL && (GLCode.StartsWith("4") || GLCode.StartsWith("3"));
                        isValidInPNL = isValidInPNL && !(GLCode.StartsWith("42"));


                        bool isSkip = GLCode.Equals("0PLRESULT");
                        if (isValidInPNL)
                        {
                            bool isInListPNLData = pnlReportDataList.Any(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                             && pnl.FiscalYear == fiscalYear
                                                                             && pnl.GLCode.Equals(GLCode)
                                                                             && pnl.closingStep.Equals(closingStep));

                            if (isInListPNLData)
                            {
                                PNLReportData existInList = pnlReportDataList
                                        .Single<PNLReportData>(pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                                   && pnl.FiscalYear == fiscalYear
                                                                   && pnl.GLCode.Equals(GLCode)
                                                                   && pnl.closingStep.Equals(closingStep));


                                existInList.currencyAmount += currencyAmount;
                            }
                            else
                            {
                                // Add
                                PNLReportData newReportEntry = new PNLReportData();

                                newReportEntry.FiscalYear = fiscalYear;
                                newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                                newReportEntry.closingStep = closingStep;

                                newReportEntry.currencyAmount = currencyAmount;
                                newReportEntry.currencyCode = currencyCode;

                                newReportEntry.GLText = GLText;
                                newReportEntry.GLCode = GLCode;

                                newReportEntry.SyncTime = syncTime;

                                pnlReportDataList.Add(newReportEntry);
                            }


                        }


                        // Skip amount
                        skipAmount = skipAmount + skipStep;

                    }

                }
                
                // RESET for picking up using G/L Item
                // FOR Administration Expense
                more2Fetch = true;
                skipAmount = 0;

                // Need to Buffer this
                // Contain aggregation from MERAK Administration Expense
                PNLCoaMaster actualCOA = context.PNLCoaContext.SingleOrDefault<PNLCoaMaster>(pcm => pcm.GLCode.Equals("451150"));
                PNLReportData actualFOH = new PNLReportData();

                actualFOH.FiscalPeriod = fiscalPeriod;
                actualFOH.FiscalYear = fiscalYear;

                // SETOFBOOKS -> USD by Default
                actualFOH.currencyCode = "USD";
                actualFOH.currencyAmount = 0;

                actualFOH.closingStep = "Calculated";
                actualFOH.GLCode = actualCOA == null ? "451150" : actualCOA.GLCode ;
                actualFOH.GLText = actualCOA == null ? "Actual Cost FOH" : actualCOA.GLText;


                actualFOH.Note = "Aggreation from Administration COA FiscalPer: " + fiscalPeriod + ", FiscalYear: " + fiscalYear;
                actualFOH.SyncTime = (DateTime?) syncTime;

                pnlReportDataList.Add(actualFOH);

                // List containing PNLReportData
                // FROM JKT (startwith '1' in Cost Center ID)
                //List<PNLReportData> arrayAdminGL = new List<PNLReportData>();

                while (more2Fetch) {
                    string formatedFiscalPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                    : fiscalPeriod.ToString();

                    string currApiTarget = String.Format(PNLAdmin_URI, formatedFiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;
                    

                    // SCRUTINY
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode)) {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries ++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count > 0;

                    foreach (JObject entryData in jsonEnumerableData) {
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;

                        string closingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal currencyAmount = entryData.Value<decimal?>("KCBALANCE_CURRCOMP") ?? default;
                        string currencyCode = entryData.Value<string?>("UCBALANCE_CURRCOMP") ?? default;

                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        // POSSIBLE BUG
                        string costCenterID = entryData.Value<string?>("CCOST_CTR_UUID") ?? default;


                        bool isJKT = costCenterID.StartsWith('1');

                        // Filter More strict only in MRK
                        if (!isJKT)
                        {
                            // Aggregation Operation
                            actualFOH.currencyAmount += currencyAmount;
                        }
                        else { 
                            // If Already in List<> --> then aggregate
                            // Else new Entry
                            bool isInList = pnlReportDataList.Any<PNLReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                && prd.closingStep.Equals(closingStep));

                            if (isInList)
                            {
                                PNLReportData inList = pnlReportDataList.Single<PNLReportData>(prd => prd.GLCode.Equals(GLCode)
                                                                                              && prd.closingStep.Equals(closingStep));

                                inList.currencyAmount += currencyAmount;
                            }
                            else {
                                // Add
                                PNLReportData newReportEntry = new PNLReportData();

                                newReportEntry.FiscalYear = fiscalYear;
                                newReportEntry.FiscalPeriod = jsonFiscalPeriod;

                                newReportEntry.closingStep = closingStep;

                                newReportEntry.currencyAmount = currencyAmount;
                                newReportEntry.currencyCode = currencyCode;

                                newReportEntry.GLText = GLText;
                                newReportEntry.GLCode = GLCode;

                                newReportEntry.SyncTime = syncTime;

                                pnlReportDataList.Add(newReportEntry);
                            }


                        }

                    
                    }


                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                }


                // Concate the PNL List and Admin LIST
                //pnlReportDataList.AddRange(arrayAdminGL); //= pnlReportDataList.Concat<PNLReportData>(arrayAdminGL).ToList<PNLReportData>();
                //Console.WriteLine("AAAAAAAAAAA");
                foreach (PNLReportData pnlRD in pnlReportDataList) {
                    PNLReportData inDBEntry = context.PNLReportContext.Single<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                                                                                                && pnl.FiscalYear == pnlRD.FiscalYear
                                                                                                && pnl.GLCode.Equals(pnlRD.GLCode)
                                                                                                && pnl.closingStep.Equals(pnlRD.closingStep));

                    //bool isEquals = context.PNLReportContext.Any<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                    //                                                                            && pnl.FiscalYear == pnlRD.FiscalYear
                    //                                                                            && pnl.GLCode.Equals(pnlRD.GLCode)
                    //                                                                            && pnl.closingStep.Equals(pnlRD.closingStep)
                    //                                                                            && pnl.currencyAmount == pnlRD.currencyAmount);

                    bool isExistInDB = context.PNLReportContext.Any<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                                                                                       && pnl.FiscalYear == pnlRD.FiscalYear
                                                                                       && pnl.GLCode.Equals(pnlRD.GLCode)
                                                                                       && pnl.closingStep.Equals(pnlRD.closingStep));

                    if (isExistInDB) {
                        decimal delta = pnlRD.currencyAmount - context.PNLReportContext.Single<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                                                                                                && pnl.FiscalYear == pnlRD.FiscalYear
                                                                                                && pnl.GLCode.Equals(pnlRD.GLCode)
                                                                                                && pnl.closingStep.Equals(pnlRD.closingStep)).currencyAmount;

                        bool isEqual = (delta * 1978m == 0m);

                        if (!isEqual) {
                            resultValidation = false;
                        
                        }

                        //Console.WriteLine(String.Format("reuslt is {0}, isEqual {1}, GLCode {2}, ClosingStep {3}, SAP Curr {4}, DB curr {5}", 
                        //    resultValidation, isEqual, pnlRD.GLCode,  pnlRD.closingStep, pnlRD.currencyAmount, context.PNLReportContext.Single<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                        //                                                                        && pnl.FiscalYear == pnlRD.FiscalYear
                        //                                                                        && pnl.GLCode.Equals(pnlRD.GLCode)
                        //                                                                        && pnl.closingStep.Equals(pnlRD.closingStep)).currencyAmount));

                    }
                }

                
            }
            Console.WriteLine(pnlReportDataList.Count);
            return resultValidation;
        }


        public static bool ValidatePNLReportData_V2(ReportContext context, int fiscalPeriod, int fiscalYear, int retry = 3) {
            bool isValidPNLPeriod = true;
            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            string PNLReport_URI = param.uriAPI["PNLReportURI"];
            string PNLAdmin_URI = param.uriAPI["PNLReportAdminURI"];

            List<PNLReportData> pnlReportDataList = new List<PNLReportData>();

            using (HttpClient client = new HttpClient())
            {

                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // bool latch = true;
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;

                DateTime syncTime = DateTime.Now;

                while (more2Fetch) {
                    string currApiTarget = String.Format(PNLReport_URI, fiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;
                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count == 50;


                    foreach (JObject entryData in jsonEnumerableData) { 
                        string jsonGLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string jsonGLText = entryData.Value<string?>("TGLACCT") ?? default;

                        int jsonFiscalYear = fiscalYear;
                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string jsonClosingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal jsonCurrencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string  jsonCurrencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;


                        bool isValidGL = jsonGLCode.StartsWith('3') || jsonGLCode.StartsWith('4') && !(jsonGLCode.StartsWith("42"));

                        if (isValidGL) {
                            bool isGLInList = pnlReportDataList.Any(pnl => pnl.GLCode.Equals(jsonGLCode) && pnl.closingStep.Equals(jsonClosingStep));
                            if (isGLInList)
                            {
                                PNLReportData oldEntry = pnlReportDataList.Single<PNLReportData>(
                                                         pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                             && pnl.FiscalYear == jsonFiscalYear
                                                             && pnl.GLCode.Equals(jsonGLCode)
                                                             && pnl.closingStep.Equals(jsonClosingStep)
                                                         );

                                oldEntry.currencyAmount += jsonCurrencyAmount;

                            }
                            else 
                            {
                                PNLReportData newEntry = new PNLReportData() { 
                                        FiscalPeriod = jsonFiscalPeriod, 
                                        FiscalYear = jsonFiscalYear,
                                        GLCode = jsonGLCode,
                                        GLText = jsonGLText,
                                        closingStep = jsonClosingStep,
                                        currencyAmount = jsonCurrencyAmount,
                                        currencyCode = jsonCurrencyCode,
                                        Note = null,
                                        SyncTime = syncTime
                                };

                                pnlReportDataList.Add(newEntry);
                            }




                        }
                    }

                    // ??
                    skipAmount = skipAmount + skipStep;

                }



                // Here reset it for admin
                // RESET for picking up using G/L Item
                // FOR Administration Expense
                more2Fetch = true;
                skipAmount = 0;

                // Need to Buffer this
                // Contain aggregation from MERAK Administration Expense
                PNLCoaMaster actualCOA = context.PNLCoaContext.SingleOrDefault<PNLCoaMaster>(pcm => pcm.GLCode.Equals("451150"));
                PNLReportData actualFOH = new PNLReportData();

                actualFOH.FiscalPeriod = fiscalPeriod;
                actualFOH.FiscalYear = fiscalYear;

                // SETOFBOOKS -> USD by Default
                actualFOH.currencyCode = "USD";
                actualFOH.currencyAmount = 0;

                actualFOH.closingStep = "Calculated";
                actualFOH.GLCode = actualCOA == null ? "451150" : actualCOA.GLCode;
                actualFOH.GLText = actualCOA == null ? "Actual Cost FOH" : actualCOA.GLText;


                actualFOH.Note = "Aggreation from Administration COA FiscalPer: " + fiscalPeriod + ", FiscalYear: " + fiscalYear;
                actualFOH.SyncTime = (DateTime?)syncTime;

                pnlReportDataList.Add(actualFOH);


                while (more2Fetch) {
                    string formatedFiscalPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                : fiscalPeriod.ToString();

                    string currApiTarget = String.Format(PNLAdmin_URI, formatedFiscalPeriod, fiscalYear, skipAmount);
                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;


                    // SCRUTINY
                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    // Less than 50 mean it the last one
                    more2Fetch = jsonEnumerableData.Count > 0;

                    foreach (JObject entryData in jsonEnumerableData) {
                        string jsonGLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string jsonGLText = entryData.Value<string?>("TGLACCT") ?? default;

                        int jsonFiscalYear = fiscalYear;
                        int jsonFiscalPeriod = entryData.Value<int?>("CFISCPER") ?? default;

                        string jsonClosingStep = entryData.Value<string?>("TCLOSESTEP") ?? default;

                        decimal jsonCurrencyAmount = entryData.Value<decimal?>("KCAMOUNT_CURRCOMP") ?? default;
                        string jsonCurrencyCode = entryData.Value<string?>("RCAMOUNT_CURRCOMP") ?? default;

                        // POSSIBLE BUG
                        string profitCenter = entryData.Value<string?>("C1COST_CTR_UUIDsPROFITCTR") ?? default;
                        string CostCenter = profitCenter.Equals("JKT") ? "JKT" : "MRK";

                        if (CostCenter.Equals("JKT"))
                        {
                            actualFOH.currencyAmount += jsonCurrencyAmount;

                        }
                        else {
                            bool isGLInList = pnlReportDataList.Any(pnl => pnl.GLCode.Equals(jsonGLCode) && pnl.closingStep.Equals(jsonClosingStep));
                            if (isGLInList)
                            {
                                PNLReportData oldEntry = pnlReportDataList.Single<PNLReportData>(
                                                         pnl => pnl.FiscalPeriod == jsonFiscalPeriod
                                                             && pnl.FiscalYear == jsonFiscalYear
                                                             && pnl.GLCode.Equals(jsonGLCode)
                                                             && pnl.closingStep.Equals(jsonClosingStep)
                                                         );

                                oldEntry.currencyAmount += jsonCurrencyAmount;

                            }
                            else
                            {
                                PNLReportData newEntry = new PNLReportData()
                                {
                                    FiscalPeriod = jsonFiscalPeriod,
                                    FiscalYear = jsonFiscalYear,
                                    GLCode = jsonGLCode,
                                    GLText = jsonGLText,
                                    closingStep = jsonClosingStep,
                                    currencyAmount = jsonCurrencyAmount,
                                    currencyCode = jsonCurrencyCode,
                                    Note = null,
                                    SyncTime = syncTime
                                };

                                pnlReportDataList.Add(newEntry);
                            }

                        }





                    }

                    // Skip amount
                    skipAmount = skipAmount + skipStep;
                }

            }



            foreach (PNLReportData entry in pnlReportDataList)
            {


                //bool isEquals = context.PNLReportContext.Any<PNLReportData>(pnl => pnl.FiscalPeriod == pnlRD.FiscalPeriod
                //                                                                            && pnl.FiscalYear == pnlRD.FiscalYear
                //                                                                            && pnl.GLCode.Equals(pnlRD.GLCode)
                //                                                                            && pnl.closingStep.Equals(pnlRD.closingStep)
                //                                                                            && pnl.currencyAmount == pnlRD.currencyAmount);

                bool isExistInDB = context.PNLReportContext.Any<PNLReportData>(pnl => pnl.FiscalPeriod == entry.FiscalPeriod
                                                                                   && pnl.FiscalYear == entry.FiscalYear
                                                                                   && pnl.GLCode.Equals(entry.GLCode)
                                                                                   && pnl.closingStep.Equals(entry.closingStep));

                if (isExistInDB)
                {
                    //PNLReportData inDBEntry = context.PNLReportContext.Single<PNLReportData>(pnl => pnl.FiscalPeriod == entry.FiscalPeriod
                    //                                        && pnl.FiscalYear == entry.FiscalYear
                    //                                        && pnl.GLCode.Equals(entry.GLCode)
                    //                                        && pnl.closingStep.Equals(entry.closingStep));
                    decimal delta = entry.currencyAmount - context.PNLReportContext.Single<PNLReportData>(pnl => pnl.FiscalPeriod == entry.FiscalPeriod
                                                                                            && pnl.FiscalYear == entry.FiscalYear
                                                                                            && pnl.GLCode.Equals(entry.GLCode)
                                                                                            && pnl.closingStep.Equals(entry.closingStep)).currencyAmount;

                    bool isEqual = (delta * 1978m == 0m);

                    if (!isEqual)
                    {
                        isValidPNLPeriod = false;

                    }


                }
            }
            Console.WriteLine(pnlReportDataList.Count);
            return isValidPNLPeriod;
        }
    }
}
