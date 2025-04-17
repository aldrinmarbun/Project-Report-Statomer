using DocumentFormat.OpenXml.Drawing.Wordprocessing;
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


        // PNL Report Data
        public static (bool validationResult, string validationDesc) ValidatePNLReportData(ReportContext context, int fiscalPeriod, int fiscalYear, int retry = 3) {

            //List<(string closingStep, string GLCode)> curr = new List<(string closingStep, string GLCode)>();
            //List<(string closingStep, string GLCode)> OutCurr = new List<(string closingStep, string GLCode)>();

            // Fiscal Period, fiscal year, GLCode, GLText
            string textResult = "";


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
                                                         pnl => pnl.FiscalPeriod == fiscalPeriod
                                                             && pnl.FiscalYear == jsonFiscalYear
                                                             && pnl.GLCode.Equals(jsonGLCode)
                                                             && pnl.closingStep.Equals(jsonClosingStep)
                                                         );

                                oldEntry.currencyAmount += jsonCurrencyAmount;

                            }
                            else 
                            {
                                PNLReportData newEntry = new PNLReportData() { 
                                        FiscalPeriod = fiscalPeriod, 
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

                        decimal jsonCurrencyAmount = entryData.Value<decimal?>("KCBALANCE_CURRCOMP") ?? default;
                        string jsonCurrencyCode = entryData.Value<string?>("UCBALANCE_CURRCOMP") ?? default;

                        // POSSIBLE BUG
                        string profitCenter = entryData.Value<string?>("C1COST_CTR_UUIDsPROFITCTR") ?? default;
                        string CostCenter = profitCenter.Equals("JKT") ? "JKT" : "MRK";

                        if (!CostCenter.Equals("JKT"))
                        {
                            actualFOH.currencyAmount += jsonCurrencyAmount;

                        }
                        else {
                            bool isGLInList = pnlReportDataList.Any(pnl => pnl.GLCode.Equals(jsonGLCode) && pnl.closingStep.Equals(jsonClosingStep));
                            if (isGLInList)
                            {
                                PNLReportData oldEntry = pnlReportDataList.Single<PNLReportData>(
                                                         pnl => pnl.FiscalPeriod == fiscalPeriod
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
                                    FiscalPeriod = fiscalPeriod,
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


            List<PNLReportData> inDBData = context.PNLReportContext
                            .Where<PNLReportData>(pnl => pnl.FiscalPeriod == fiscalPeriod 
                                                      && pnl.FiscalYear == fiscalYear)
                            .ToList<PNLReportData>();
            foreach (PNLReportData entry in pnlReportDataList)
            {


                bool isExistInDB = inDBData.Any<PNLReportData>(pnl => pnl.FiscalPeriod == entry.FiscalPeriod
                                                                   && pnl.FiscalYear == entry.FiscalYear
                                                                   && pnl.GLCode.Equals(entry.GLCode)
                                                                   && pnl.closingStep.ToLower().Equals(entry.closingStep.ToLower()));



                if (isExistInDB)
                {



                    //curr.Add((closingStep: entry.closingStep, GLCode: entry.GLCode));
                    decimal delta = entry.currencyAmount - inDBData.Single<PNLReportData>(pnl => pnl.FiscalPeriod == entry.FiscalPeriod
                                                                                              && pnl.FiscalYear == entry.FiscalYear
                                                                                              && pnl.GLCode.Equals(entry.GLCode)
                                                                                              && pnl.closingStep.ToLower().Equals(entry.closingStep.ToLower())).currencyAmount;

                    bool isEqual = (delta * 1978m == 0m);

                    if (!isEqual)
                    {
                        isValidPNLPeriod = false;
                        if (string.IsNullOrEmpty(textResult)) {
                            textResult = string.Format("Data Mismatch On {0} {1}, within {2} - {3}",
                                                    fiscalPeriod, fiscalYear, entry.GLCode, entry.GLText);
                        }
                    }


                }
                else {
                    //OutCurr.Add((closingStep: entry.closingStep, GLCode: entry.GLCode));
                
                }
            
            }



            //int i = 1;
            //Console.WriteLine("Current -- in DB");
            //Console.WriteLine("Current -- in DB");
            //Console.WriteLine("Current -- in DB");
            //foreach ((string closingStep, string GLCode) gg in curr) {
            //    Console.WriteLine("{2}.{0} -+- {1}", gg.GLCode, gg.closingStep,i);
            //    i++;
            //}

            //i = 1;
            //Console.WriteLine("Current -- NOT in DB");
            //foreach ((string closingStep, string GLCode) gg in OutCurr)
            //{
            //    Console.WriteLine("{2}.{0} -+- {1}", gg.GLCode, gg.closingStep, i);
            //    i++;
            //}

            //Console.WriteLine(pnlReportDataList.Count);
            //Console.WriteLine(inDBData.Count);

            if (isValidPNLPeriod)
            {
                return (validationResult: isValidPNLPeriod, validationDesc: "success");
            }
            else {
                return (validationResult: isValidPNLPeriod, validationDesc: textResult);

            }
            
        }

        public static (bool validationResult, string validationDesc) ValidatePNLReportData_V2
            (ReportContext context, int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYear, int retry = 3)
        {

            int startPointer = fiscalPeriodStart;
            (bool validationResult, string validationDesc) result = (validationResult: true, validationDesc: "success");

            while (result.validationResult && startPointer <= fiscalPeriodEnd) {
                bool isPeriodOpen = !context.PeriodLockContext
                                            .Any<PeriodLock>(pl => pl.FiscalPeriod == startPointer
                                                                && pl.FiscalYear == fiscalYear
                                                                && pl.isLock.Equals("y"));

                if (isPeriodOpen) {
                    result = DataSyncValidator.ValidatePNLReportData(context, startPointer,fiscalYear);
                }


                startPointer++;
            }




            return result;
        }


        

        // Finished Goods Report Data
        public static (bool validationResult, string validationDesc) ValidateFinishedGoodReportData
            (ReportContext context, int fiscalPeriod, int fiscalYear, int retry = 3) {


            // Returning Value
            (bool validationResult, string validationDesc) returnValue = (true, "success");


            // Get param
            // Create BasicAuth
            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  param.securityWorkcenter["Username"] + ":" +
                                  param.securityWorkcenter["Password"]));

            // FROM Database the Period
            List<GoodsReportData> arrayFinishedGoodsInDB = context.FinishedGoodsContext
                                        .Where<GoodsReportData>(fgr => fgr.FiscalPeriod == fiscalPeriod
                                                                    && fgr.FiscalYear == fiscalYear
                                                                    && !fgr.GLCode.Equals("Manual_Adjustment"))
                                        .ToList<GoodsReportData>();

            // FOR SAP Data
            List<GoodsReportData> arrayFinishedGoodsFromSAP = new List<GoodsReportData>();


            string GoodsReportURI = param.uriAPI["FinishedGoodsReportURI"];

            using (HttpClient client = new HttpClient()) {
                client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                bool more2Fetch = true;

                int skipAmount = 0;
                int skipStep = 50;

                DateTime syncTime = DateTime.Now;

                while (more2Fetch) {
                    string formatedFiscalACCPeriod = fiscalPeriod < 10 ? "0" + fiscalPeriod.ToString()
                                                                        : fiscalPeriod.ToString();

                    formatedFiscalACCPeriod += fiscalYear.ToString();
                    string currApiTarget = String.Format(GoodsReportURI, formatedFiscalACCPeriod, skipAmount);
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
                        // Data 
                        int jsonFiscalPeriod = fiscalPeriod;
                        int jsonFiscalYear = fiscalYear;

                        string transactionTypeCode = entryData.Value<string?>("CACCBTT") ?? default;
                        string transactionTypeText = entryData.Value<string?>("TACCBTT") ?? default;


                        string GLCode = entryData.Value<string?>("CGLACCT") ?? default;
                        string GLText = entryData.Value<string?>("TGLACCT") ?? default;

                        string MaterialCode = entryData.Value<string?>("CMATERIAL") ?? default;
                        string MaterialText = entryData.Value<string?>("TMATERIAL") ?? default;

                        decimal Opening_QTY = entryData.Value<decimal?>("KCOPEN_QTY") ?? default;
                        decimal Opening_AMT = entryData.Value<decimal?>("KCOPEN_AMT") ?? default;

                        decimal InBalance_QTY = entryData.Value<decimal?>("KCIN_QTY") ?? default;
                        decimal InBalance_AMT = entryData.Value<decimal?>("KCIN_AMT") ?? default;

                        decimal OutBalance_QTY = entryData.Value<decimal?>("KCOUT_QTY") ?? default;
                        decimal OutBalance_AMT = entryData.Value<decimal?>("KCOUT_AMT") ?? default;

                        decimal End_QTY = entryData.Value<decimal?>("KCEND_QTY") ?? default;
                        decimal End_AMT = entryData.Value<decimal?>("KCEND_AMT") ?? default;

                        string currencyCode = entryData.Value<string?>("UCOPEN_AMT") ?? default;
                        string materialUOM = entryData.Value<string?>("UCOPEN_QTY") ?? default;

                        // Tahun akhir == sama
                        // start == fiscalperiodEnd

                        // 2026, 7
                        // 2026 -> 12

                        bool isInSAPArray = arrayFinishedGoodsFromSAP.Any<GoodsReportData>(
                                            fgr => fgr.FiscalPeriod == jsonFiscalPeriod
                                                && fgr.FiscalYear == jsonFiscalYear
                                                && fgr.transactionTypeCode.Equals(transactionTypeCode)
                                                && fgr.materialCode.Equals(MaterialCode)
                                                && fgr.GLCode.Equals(GLCode)
                            );

                        if (isInSAPArray)
                        {
                            GoodsReportData oldEntry = arrayFinishedGoodsFromSAP.Single<GoodsReportData>(
                                            fgr => fgr.FiscalPeriod == jsonFiscalPeriod
                                                && fgr.FiscalYear == jsonFiscalYear
                                                && fgr.transactionTypeCode.Equals(transactionTypeCode)
                                                && fgr.materialCode.Equals(MaterialCode)
                                                && fgr.GLCode.Equals(GLCode)
                            );

                            oldEntry.OpeningBalance_Amount += Opening_AMT;
                            oldEntry.OpeningBalance_QTY += Opening_QTY;
                            oldEntry.InBalance_Amount += InBalance_AMT;
                            oldEntry.InBalance_QTY += InBalance_QTY;
                            oldEntry.OutBalance_Amount += OutBalance_AMT;
                            oldEntry.OutBalance_QTY += OutBalance_QTY;
                        }
                        else 
                        {
                            GoodsReportData newEntry = new GoodsReportData()
                                            {
                                                FiscalPeriod = jsonFiscalPeriod,
                                                FiscalYear  =  jsonFiscalYear,
                                                transactionTypeCode = transactionTypeCode,
                                                transactionTypeText = transactionTypeText,
                                                materialCode  = MaterialCode,
                                                materialText = MaterialText,
                                                OpeningBalance_Amount = Opening_AMT,
                                                OpeningBalance_QTY = Opening_QTY,
                                                InBalance_Amount = InBalance_AMT,
                                                InBalance_QTY = InBalance_QTY,
                                                OutBalance_Amount = OutBalance_AMT,
                                                OutBalance_QTY = OutBalance_QTY,
                                                EndingBalance_Amount = End_AMT,
                                                EndingBalance_QTY = End_QTY,
                                                currencyCode = currencyCode,
                                                UOM = materialUOM,
                                                GLCode = GLCode,
                                                GLText = GLText

                            };
                            arrayFinishedGoodsFromSAP.Add(newEntry);


                        }


                    }

                    skipAmount = skipAmount + skipStep;
                }

            }

            int iterator = 0;
            while (iterator < arrayFinishedGoodsFromSAP.Count && returnValue.validationResult) {
                GoodsReportData entry = arrayFinishedGoodsFromSAP[iterator];
                bool isExistInDB = arrayFinishedGoodsInDB.Any<GoodsReportData>(
                    fgr => fgr.FiscalPeriod == entry.FiscalPeriod
                        && fgr.FiscalYear == entry.FiscalYear
                        && fgr.transactionTypeCode == entry.transactionTypeCode
                        && fgr.materialCode.Equals(entry.materialCode)
                        && fgr.GLCode.Equals(entry.GLCode)
                );

                if (isExistInDB) 
                {
                    bool isEqualEntry = arrayFinishedGoodsInDB.Any<GoodsReportData>(
                            fgr => fgr.FiscalPeriod == entry.FiscalPeriod
                                && fgr.FiscalYear == entry.FiscalYear
                                && fgr.transactionTypeCode == entry.transactionTypeCode
                                && fgr.materialCode.Equals(entry.materialCode)
                                && fgr.GLCode.Equals(entry.GLCode)
                                && fgr.OpeningBalance_Amount == entry.OpeningBalance_Amount
                                && fgr.OpeningBalance_QTY == entry.OpeningBalance_QTY
                                && fgr.InBalance_Amount == entry.InBalance_Amount
                                && fgr.InBalance_QTY == entry.InBalance_QTY
                                && fgr.OutBalance_Amount == entry.OutBalance_Amount
                                && fgr.OutBalance_QTY == entry.OutBalance_QTY
                    );

                    if (!isEqualEntry) {
                        returnValue = (validationResult: false,
                                       validationDesc: String.Format("Data Mismatch in DB {0}, {1} on {2} {3}",
                                                                     entry.FiscalPeriod,
                                                                     entry.FiscalYear,
                                                                     entry.materialCode,
                                                                     entry.materialText)
                                       );

                    }
                
                } else {
                    returnValue = (validationResult: false, 
                                   validationDesc: String.Format("Data Not Exist in DB {0}, {1} on {2} {3}",
                                                                 entry.FiscalPeriod,
                                                                 entry.FiscalYear,
                                                                 entry.materialCode,
                                                                 entry.materialText)
                                   );
                }
                iterator++;
            }
            
            return returnValue;
        }

        public static (bool validationResult, string validationDesc) ValidateFinishedGoodReportData_V2
            (ReportContext context, int fiscalPeriodStart, int fiscalPeriodEnd, int fiscalYearStart,int fiscalYearEnd, int retry = 3)
        {
            // Returning Value
            (bool validationResult, string validationDesc) returnValue = (true, "success");

            List<(int period, int year)> legalValue = new List<(int preriod, int year)>();

            DateTime startingTime = new DateTime(fiscalYearStart, fiscalPeriodStart,1);
            DateTime endTime = new DateTime(fiscalYearEnd, fiscalPeriodEnd, 1);

            while (startingTime <= endTime) {
                (int period, int year) currValue = (period: startingTime.Month, year: startingTime.Year);
                bool isPeriodOpen = !context.PeriodLockContext
                                            .Any<PeriodLock>(pl => pl.FiscalPeriod == currValue.period
                                                                && pl.FiscalYear == currValue.year
                                                                && pl.isLock.Equals("y"));

                if (isPeriodOpen) { legalValue.Add(currValue); }
                startingTime = startingTime.AddMonths(1);
            }

            int iterator = 0;
            while (iterator < legalValue.Count && returnValue.validationResult) {
                (int period, int year) currValue = legalValue[iterator];
                returnValue = DataSyncValidator.ValidateFinishedGoodReportData(context, currValue.period, currValue.year, retry);
                iterator++;
            }

            return returnValue;

        }
    }
}
