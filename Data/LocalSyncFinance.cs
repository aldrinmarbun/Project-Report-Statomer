using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Office;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TaxIdnProject.InternalService;
using TaxIdnProject.Models;
using static PdfSharp.Capabilities;
using static TaxIdnProject.API.v2.FinanceController;

namespace TaxIdnProject.Data
{
    /// <summary>
    /// Provides functionality to synchronize local delivery note data with the finance delivery note system.
    /// </summary>
    /// <remarks>
    /// This class is responsible for handling the synchronization process of delivery notes within a specified date range, 
    /// ensuring data consistency through the use of locking mechanisms and database context management.
    /// </remarks>
    public class LocalSyncFinance
    {

        /// <summary>
        /// Synchronizes delivery notes within a specified date range to the finance delivery notes system.
        /// </summary>
        /// <param name="context">The database context used for accessing and updating delivery note data.</param>
        /// <param name="lockSevice">A service responsible for managing locks during the synchronization process to ensure data integrity.</param>
        /// <param name="startDate">The start date of the range for which delivery notes should be synchronized.</param>
        /// <param name="endDate">The end date of the range for which delivery notes should be synchronized.</param>
        /// <returns>
        /// A string message indicating the result of the synchronization process, such as success or a description of any errors encountered.
        /// </returns>
        public static string SyncDeliveryNotesToFinanceDeliveryNotes(ReportContext context, FinanceLockService lockSevice, DateTime startDate, DateTime endDate)
        {
            string result;

            List<DeliveryNote> lDeliveryNotes = new List<DeliveryNote>();
            List<F_DeliveryNote> lFDeliveryNotes = new List<F_DeliveryNote>();

            //List<(List<F_DeliveryNote> additionEntry,
            //      List<F_DeliveryNote> updateEntry)> 

            lock (lockSevice)
            {
                // Get it from db
                lDeliveryNotes = context.DeliveryNote
                    .Where<DeliveryNote>(dn => dn.AP_StartDateTime >= startDate
                                            && dn.AP_StartDateTime < endDate)
                    .ToList();

                lFDeliveryNotes = lDeliveryNotes.Select(dn => {

                    List<P_CustInvoiceItem> tempInvoiceItem = context.P_InvoiceItemContext
                                .Where<P_CustInvoiceItem>(pcii => pcii.DeliveryNoteID == dn.NoteID).ToList();
                    string? InvoiceID = tempInvoiceItem.Count == 0 
                                      ? null 
                                      : tempInvoiceItem.Select<P_CustInvoiceItem, string?>(p => p.InvoiceID).Distinct().Count() > 1
                                            ? tempInvoiceItem.First<P_CustInvoiceItem>().InvoiceID
                                            : tempInvoiceItem.First<P_CustInvoiceItem>().InvoiceID;


                    return ParseDeliveryNote(dn, InvoiceID); 
                    
                    }).ToList();
                result = SyncFDeliveryNoteToDatabase(context, lFDeliveryNotes);
            }

            return result;
        }

        /// <summary>
        /// Parses a <see cref="DeliveryNote"/> object and converts it into an <see cref="F_DeliveryNote"/> object.
        /// </summary>
        /// <param name="deliveryNoteEntry">The <see cref="DeliveryNote"/> object to be parsed.</param>
        /// <param name="InvoiceID">The InvoiceID of the delivery Note object to be parsed.</param>
        /// <returns>
        /// A populated <see cref="F_DeliveryNote"/> object containing the mapped data from the input.
        /// </returns>
        public static F_DeliveryNote ParseDeliveryNote(DeliveryNote deliveryNoteEntry, string? InvoiceID)
        {

            F_DeliveryNote fDeliveryNote = new F_DeliveryNote();

            fDeliveryNote.DeliveryNoteID = deliveryNoteEntry.NoteID;
            fDeliveryNote.InvoiceID = InvoiceID;

            fDeliveryNote.CustomerCode = deliveryNoteEntry.PRP_PartyID;
            fDeliveryNote.CustomerName = deliveryNoteEntry.PRPName_FormattedName;

            // Ask for Further Confirmation
            fDeliveryNote.DeliveryDate = deliveryNoteEntry.AP_StartDateTime;

            fDeliveryNote.TransporterCode = deliveryNoteEntry.FFP_PartyID;
            fDeliveryNote.TransporterName = deliveryNoteEntry.FFPName_FormattedName;

            fDeliveryNote.Remark = "";
            fDeliveryNote.LastChangeDateTime = deliveryNoteEntry.LastChangeDateTime;

            fDeliveryNote.CancellationStatusText = deliveryNoteEntry.CancellationStatusCodeText;
            fDeliveryNote.ReleaseStatusText = deliveryNoteEntry.ReleaseStatusCodeText;

            return fDeliveryNote;
        }



        /// <summary>
        /// Synchronizes a list of F_DeliveryNote objects to the database using the provided report context.
        /// </summary>
        /// <param name="context">The database context used for the operation.</param>
        /// <param name="lFDeliveryNotes">A list of F_DeliveryNote objects to be synced to the database.</param>
        /// <returns>
        /// A string indicating the result of the synchronization process, such as success or error message.
        /// </returns>
        public static string SyncFDeliveryNoteToDatabase(ReportContext context, List<F_DeliveryNote> lFDeliveryNotes)
        {         
            // Counter
            int updateCounter = 0;
            int additionCounter = 0;

            foreach (F_DeliveryNote fDNoteEntry in lFDeliveryNotes)
            {

                bool isUpdate = context.F_DeliveryNoteContext.Any<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));
                bool isUpToDate = isUpdate && context.F_DeliveryNoteContext
                            .Any<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID)
                                                     && (fdn.LastChangeDateTime == fDNoteEntry.LastChangeDateTime));

                // is Needed to be updated
                // is NOT uptodate in Local db
                if (isUpdate && !isUpToDate)
                {
                    F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                                .Single<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));

                    fDNoteEntry.ID = existingEntry.ID;
                    fDNoteEntry.ReceiveDate = existingEntry.ReceiveDate;
                    fDNoteEntry.InvoiceID = existingEntry.InvoiceID;

                    fDNoteEntry.DeliveryInterval = calculateDateInterval(fDNoteEntry.DeliveryDate, fDNoteEntry.ReceiveDate);
                    fDNoteEntry.Remark = existingEntry.Remark;
                    fDNoteEntry._metadata = existingEntry._metadata;

                    context.Entry<F_DeliveryNote>(existingEntry).CurrentValues.SetValues(fDNoteEntry);

                    updateCounter++;
                }
                // is Needed to be updated
                // is uptodate
                else if (isUpdate && isUpToDate)
                {
                    F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                        .Single<F_DeliveryNote>(fdn => string.Equals(fdn.DeliveryNoteID, fDNoteEntry.DeliveryNoteID));

                    fDNoteEntry.ID = existingEntry.ID;
                    fDNoteEntry.InvoiceID = existingEntry.InvoiceID;

                    fDNoteEntry.ReceiveDate = existingEntry.ReceiveDate;
                    fDNoteEntry.Remark = existingEntry.Remark;
                    fDNoteEntry.DeliveryInterval = existingEntry.DeliveryInterval;
                    fDNoteEntry._metadata = existingEntry._metadata;
                }
                // is Needed to be added to db
                else if (!isUpdate) 
                {
                    context.F_DeliveryNoteContext.Add(fDNoteEntry);
                    additionCounter++;
                }


                
            }
            int rowCount = context.SaveChanges();
            string result = additionCounter != 0 ? $"{additionCounter} Financial Delivery Note(s) Data Added.\n" : "No Financial Delivery Note Data Added.\n";
            result = updateCounter != 0 ? $"{result}{updateCounter} Financial Delivery Note(s) Data Updated." : $"{result}No Financial Delivery Note Data Updated.";
            return result;
        }




        public static (int statusCode, string deliveryNoteID) PatchUpdateFDeliveryNote (ReportContext context,
            (string deliveryNoteID, 
             DateTime? receivedDate, 
             string? remark) fDeliveryNotePatchValue            
            ) {
            int statusCode = 200;
            try
            {
                F_DeliveryNote existingEntry = context.F_DeliveryNoteContext
                                .Single<F_DeliveryNote>(fdn => fdn.DeliveryNoteID == fDeliveryNotePatchValue.deliveryNoteID);

                existingEntry.ReceiveDate = fDeliveryNotePatchValue.receivedDate;
                existingEntry.DeliveryInterval = calculateDateInterval(existingEntry.DeliveryDate, existingEntry.ReceiveDate);
                existingEntry.Remark = fDeliveryNotePatchValue.remark;


                context.Entry<F_DeliveryNote>(existingEntry).CurrentValues.SetValues(existingEntry);
            }
            catch (InvalidOperationException)
            {


                int cFDeliveryNote = context.F_DeliveryNoteContext.Where<F_DeliveryNote>(fdn => fdn.DeliveryNoteID == fDeliveryNotePatchValue.deliveryNoteID).Count();
                if (context.F_DeliveryNoteContext.Count() == 0)
                {
                    statusCode = 410;
                }
                else if (cFDeliveryNote > 1)
                {
                    statusCode = 409;
                }
                else
                {
                    statusCode = 400;
                }
            }
            catch (Exception) {
                statusCode = 400;
            }           
            
            int count = statusCode ==  200 ? context.SaveChanges() : -1;


            return (statusCode, fDeliveryNotePatchValue.deliveryNoteID);
        }



        public static void SyncInvoiceReceiptNumberByPaymentInterval(
            ReportContext context,
            FinanceLockService lockSevice,
            DateTime startDate,
            DateTime endDate,
            int retry = 3,
            bool isDebug = false)
        {

            // Sync it from SAP to LOCAL F_CustInvoice 
            // Get it from SAP
            Dictionary<string, JObject> receiptDataFromSAP = GetInvoiceReceiptNumberByPaymentDateInterval(startDate, endDate, retry, isDebug);

            // Data from SAP
            List<string> invoiceIDs = receiptDataFromSAP.Keys.ToList<string>();


            lock (lockSevice)
            {
                
                

                // 1. If receiptDataFromSAP is in F_Invoice Form
                // 2. If Not -> C_Invoice -> P_Invoice -> F_Invoice
                // 3. Than just Query as Normal


                // !! UnOptimized && wrong
                // bool isFInvoiceComplete = (context.F_CustInvoiceContext.ToList<F_CustInvoice>())
                //                 .Any<F_CustInvoice>(f => !invoiceIDs.Contains<string>(f.InvoiceNumber));

                // Invoice ID in DB
                List<string> fInvoiceIds = context.F_CustInvoiceContext
                                    .Where<F_CustInvoice>(f => !string.IsNullOrEmpty(f.InvoiceNumber))
                                    .ToList<F_CustInvoice>()
                                    .Select(f=> {return f.InvoiceNumber ?? "";})
                                    .Where<string>(invID => invID != "")
                                    .ToList<string>();
                bool isFInvoiceComplete = invoiceIDs.All<string>(i => !fInvoiceIds.Contains(i));

                                            


                if (isFInvoiceComplete)
                {
                    List<F_CustInvoice> lFInvoices = context.F_CustInvoiceContext
                        .Where<F_CustInvoice>(f => invoiceIDs.Contains<string>(f.InvoiceNumber))
                        .ToList<F_CustInvoice>();

                    int rowCount = UpdateInvoiceReceiptNumber(context, lFInvoices, receiptDataFromSAP);

                }
                else
                {
                    // Lets Assume its in P_Invoice 
                    // Return string but ehhh
                    _ = LockedSyncPInvoiceToFinanceInvoicesByInvoiceIDList(context: context, invoiceIDList: invoiceIDs);
                    List<F_CustInvoice> lFInvoices = context.F_CustInvoiceContext
                        .Where<F_CustInvoice>(f => invoiceIDs.Contains<string>(f.InvoiceNumber))
                        .ToList<F_CustInvoice>();

                    int rowCount = UpdateInvoiceReceiptNumber(context, lFInvoices, receiptDataFromSAP);
                }



                // List<F_CustInvoice> lFInvoices = context.F_CustInvoiceContext
                //         .Where<F_CustInvoice>(f => f.InvoiceDate >= startDate && f.InvoiceDate <= endDate)
                //         .ToList<F_CustInvoice>();

                // int rowCount = UpdateInvoiceReceiptNumber(context, lFInvoices, receiptDataFromSAP);

            }
        }



        public static void SyncInvoiceReceiptNumber(
            ReportContext context,
            FinanceLockService lockSevice,
            DateTime startDate,
            DateTime endDate,
            int retry = 3,
            bool isDebug = false)
        {

            // Sync it from SAP to LOCAL F_CustInvoice 
            // Get it from SAP
            Dictionary<string, JObject> receiptDataFromSAP = GetInvoiceReceiptNumberByInterval(startDate, endDate, retry, isDebug);

            lock (lockSevice)
            {
                List<F_CustInvoice> lFInvoices = context.F_CustInvoiceContext
                        .Where<F_CustInvoice>(f => f.InvoiceDate >= startDate && f.InvoiceDate <= endDate)
                        .ToList<F_CustInvoice>();

                int rowCount = UpdateInvoiceReceiptNumber(context, lFInvoices, receiptDataFromSAP);

            }
        }


        public static Dictionary<string, JObject> GetInvoiceReceiptNumberByPaymentDateInterval(
            DateTime startDate,
            DateTime endDate,
            int retry = 3,
            bool isDebug = false)
        {
            // Result Container
            Dictionary<string, JObject> result = new Dictionary<string, JObject>();
            Dictionary<string, List<JObject>> tempContainer = new Dictionary<string, List<JObject>>();

            // Get param
            // Create BasicAuth
            Report.Miscs.Parameters _param = new Report.Miscs.Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Parameter
            string urlGetInvoiceReceiptNumber = _param.uriAPI["FinanceReportReceiptByPaymentDateURL"];

            string startDateFormated = startDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");
            string endDateFormated = endDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");

            // Using max possible
            int skipAmount = 0;
            int skipStep = 100;

            // Loop Condition
            bool moreFetch = true;

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentInvoiceReceiptURL = String.Format(urlGetInvoiceReceiptNumber, startDateFormated, endDateFormated, skipAmount);

                    //string debugStringPos = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Current URL Invoice:"
                    //                      + $"{currentInvoiceReceiptURL.Substring(currentInvoiceReceiptURL.IndexOf("&$top=100&$skip="))}";
                    //SyncInvoice.DebugInvoice(debugStringPos, isDebug);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentInvoiceReceiptURL, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;
                    skipAmount += skipStep;

                    // Metric
                    DateTime _startParse = DateTime.Now;

                    foreach (JObject invoiceReceiptEntry in resultsArray)
                    {
                        // is key exist ?

                        (string InvoiceNumber, JObject ReceiptData) parseResult = ParseInvoiceReceiptEntry(invoiceReceiptEntry);
                        if (tempContainer.ContainsKey(parseResult.InvoiceNumber))
                        {
                            tempContainer[parseResult.InvoiceNumber].Add(parseResult.ReceiptData);
                        }
                        else
                        {
                            tempContainer[parseResult.InvoiceNumber] = new List<JObject> { parseResult.ReceiptData };
                        }
                    }

                    // DEBUG
                    // TimeSpan _avgParseTime = (DateTime.Now - _startParse).Divide(resultsArray.Count);
                    // string debugAvgParseTime = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Average Parse Time : {_avgParseTime.ToString(@"d\.hh\:mm\.fff")}";
                    // SyncInvoice.DebugInvoice(debugAvgParseTime, isDebug);


                }
            }


            // Done Fetching data
            // Formating it to json that i wanted
            // {isPaidInFull: false, _r : []}
            // Make the _r here

            foreach (KeyValuePair<string, List<JObject>> kvp in tempContainer)
            {
                if (!string.IsNullOrEmpty(kvp.Key))
                {
                    result[kvp.Key] = new JObject { { "_r", new JArray(kvp.Value) } };
                }
            }



            return result;
        }
        
        public static Dictionary<string, JObject> GetInvoiceReceiptNumberByInterval(
            DateTime startDate,
            DateTime endDate,
            int retry = 3,
            bool isDebug = false)
        {
            // Result Container
            Dictionary<string, JObject> result = new Dictionary<string, JObject>();
            Dictionary<string, List<JObject>> tempContainer = new Dictionary<string, List<JObject>>();

            // Get param
            // Create BasicAuth
            Report.Miscs.Parameters _param = new Report.Miscs.Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Parameter
            string urlGetInvoiceReceiptNumber = _param.uriAPI["FinanceReportReceiptURL"];

            string startDateFormated = startDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");
            string endDateFormated = endDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");

            // Using max possible
            int skipAmount = 0;
            int skipStep = 100;

            // Loop Condition
            bool moreFetch = true;

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentInvoiceReceiptURL = String.Format(urlGetInvoiceReceiptNumber, startDateFormated, endDateFormated, skipAmount);

                    //string debugStringPos = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Current URL Invoice:"
                    //                      + $"{currentInvoiceReceiptURL.Substring(currentInvoiceReceiptURL.IndexOf("&$top=100&$skip="))}";
                    //SyncInvoice.DebugInvoice(debugStringPos, isDebug);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentInvoiceReceiptURL, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;
                    skipAmount += skipStep;

                    // Metric
                    DateTime _startParse = DateTime.Now;

                    foreach (JObject invoiceReceiptEntry in resultsArray)
                    {
                        // is key exist ?

                        (string InvoiceNumber, JObject ReceiptData) parseResult = ParseInvoiceReceiptEntry(invoiceReceiptEntry);
                        if (tempContainer.ContainsKey(parseResult.InvoiceNumber))
                        {
                            tempContainer[parseResult.InvoiceNumber].Add(parseResult.ReceiptData);
                        }
                        else
                        {
                            tempContainer[parseResult.InvoiceNumber] = new List<JObject> { parseResult.ReceiptData };
                        }
                    }

                    // DEBUG
                    // TimeSpan _avgParseTime = (DateTime.Now - _startParse).Divide(resultsArray.Count);
                    // string debugAvgParseTime = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Average Parse Time : {_avgParseTime.ToString(@"d\.hh\:mm\.fff")}";
                    // SyncInvoice.DebugInvoice(debugAvgParseTime, isDebug);


                }
            }


            // Done Fetching data
            // Formating it to json that i wanted
            // {isPaidInFull: false, _r : []}
            // Make the _r here

            foreach (KeyValuePair<string, List<JObject>> kvp in tempContainer)
            {
                if (!string.IsNullOrEmpty(kvp.Key))
                {
                    result[kvp.Key] = new JObject { { "_r", new JArray(kvp.Value) } };
                }
            }



            return result;
        }


        
        public static int UpdateInvoiceReceiptNumber(ReportContext context, List<F_CustInvoice> lFInvoices, Dictionary<string, JObject> receiptDictionary) {

            Func<F_CustInvoice, string, F_CustInvoice> updateReceiptData = (currFInvoice, receiptData) =>
            {
                currFInvoice.ReceiptData = receiptData;
                return currFInvoice;
            };

            foreach (F_CustInvoice currFInvoice in lFInvoices) {

                decimal invoiceAmount = currFInvoice.Amount ?? 0;
                string receiptData = currFInvoice.ReceiptData  ?? new JObject { { "isPaidInFull", false } }.ToString(Newtonsoft.Json.Formatting.None);
                
                JObject receiptDataObject = JObject.Parse(receiptData);
                if (!(receiptDataObject["isPaidInFull"]?.Value<bool>() ?? false)) {
                    //bool isReceiptNumbersExist = receiptDataObject.ContainsKey("_r");

                    // Add More Complex Logic if needed
                    if (receiptDictionary.ContainsKey(currFInvoice.InvoiceNumber))
                    {
                        // Safely 
                        // Check if _r exist 
                        // And Count > 0
                        bool isValid = (receiptDictionary[currFInvoice.InvoiceNumber]["_r"]?.Value<JArray>() ?? new JArray()).Count() > 0;
                        // If the Receipt data from SAP is Valid more than one
                        if (isValid)
                        {
                            receiptDataObject["_r"] = receiptDictionary[currFInvoice.InvoiceNumber]["_r"]?.Value<JArray>() ?? new JArray();
                            decimal sumSAPAmount = (receiptDictionary[currFInvoice.InvoiceNumber]["_r"]?.Value<JArray>() ?? new JArray())
                                    .Sum(recData => recData["receiptAmount"]?.Value<decimal>() ?? 0);

                            // IF sum in SAP and Invoice is all 0   --> Something
                            // and sumSAPAmount == invoiceAmount    --> paid in full
                            if (!(sumSAPAmount == 0 && invoiceAmount == 0) && (sumSAPAmount == invoiceAmount))
                            {
                                receiptDataObject["isPaidInFull"] = true;
                            }
                        }
                    }



                    // Should Update or Not
                    // Update only if receiptData changed
                    // Add more careful update later
                    context.Entry<F_CustInvoice>(currFInvoice).CurrentValues.SetValues(updateReceiptData(currFInvoice, receiptDataObject.ToString(Newtonsoft.Json.Formatting.None)));

                }
            }


            return context.SaveChanges(); 
        }

        public static (string InvoiceNumber, JObject ReceiptData) ParseInvoiceReceiptEntry(JObject invoiceReceiptEntry) {
            // JObject -> with
            //    {receiptNumber: 123435, receiptDate: DateTime,  receiptDescription: text, receiptAmount: decimal, currencyCode: text}

            string invoiceID = invoiceReceiptEntry["ID"]?.Value<string>() ?? null;

            string receiptNumber = invoiceReceiptEntry["PaymentOrder"]?["ID"]?.Value<string>() ?? $"[{invoiceID.ToString()}]ERROR - NoReceiptNumber";
            DateTime? receiptDate = invoiceReceiptEntry["PaymentOrder"]?["AccountingTransactionDate"]?.Value<DateTime?>();

            string currencyCode = invoiceReceiptEntry["currencyCode"]?.Value<string>() ?? "";
            decimal receiptAmount = invoiceReceiptEntry["NetAmount"]?.Value<decimal>() ?? 0;
            
            string receiptDescription = invoiceReceiptEntry["PaymentOrder"]?["PaymentOrderDescription"]?.Value<string>() ?? $"";
            JObject receiptData = new JObject
                                {
                                    { "receiptNumber", receiptNumber},
                                    { "receiptDate", receiptDate},
                                    { "receiptDescription", receiptDescription},
                                    { "receiptAmount", receiptAmount},
                                    { "currencyCode", currencyCode}
                                };
            return (InvoiceNumber: invoiceID, ReceiptData: receiptData);
        }

        /// INVOICE

        public static string SyncPInvoiceToFinanceInvoices
            (ReportContext context, FinanceLockService lockSevice, DateTime startDate, DateTime endDate)
        {
            string result = "";

            List<P_CustInvoice> lInvoices = new List<P_CustInvoice>();
            List<F_CustInvoice> lFInvoices = new List<F_CustInvoice>();

            // FOR Alias 
            List<TermHd> lTerms = context.TermHdContext.ToList();


            lock (lockSevice)
            {
                // Get it from db
                lInvoices = context.P_InvoiceContext
                    .Where<P_CustInvoice>(pci => pci.InvoiceDate >= startDate
                                              && pci.InvoiceDate < endDate)
                    .ToList();

                lFInvoices = lInvoices.Select(inv => { return ParsePInvoice(inv, lTerms); }).ToList();
                result = SyncFInvoiceToDatabase(context, lFInvoices);
            }

            return result;
        }
        

        // Dangerous Unlocked might only used in a Locked
        public static string LockedSyncPInvoiceToFinanceInvoicesByInvoiceIDList
            (ReportContext context, List<string> invoiceIDList) {
            string result = "";

            List<P_CustInvoice> lInvoices = new List<P_CustInvoice>();
            List<F_CustInvoice> lFInvoices = new List<F_CustInvoice>();
            
            // FOR Alias 
            List<TermHd> lTerms = context.TermHdContext.ToList();



            lInvoices = context.P_InvoiceContext
                    .Where<P_CustInvoice>(pci => invoiceIDList.Contains<string>(pci.InvoiceID ?? ""))
                    .ToList();

            lFInvoices = lInvoices.Select(inv => { return ParsePInvoice(inv, lTerms); }).ToList();
            result = SyncFInvoiceToDatabase(context, lFInvoices);


            return result;
        }

        public static F_CustInvoice ParsePInvoice(P_CustInvoice pPCustInvoice, List<TermHd> lTerms) {
            
            F_CustInvoice vFCustInvoice = new F_CustInvoice();

            vFCustInvoice.InvoiceNumber = pPCustInvoice.InvoiceID;
            vFCustInvoice.CustomerCode = pPCustInvoice.CustomerID;
            vFCustInvoice.CustomerName = pPCustInvoice.CustomerName;

            vFCustInvoice.InvoiceDate = pPCustInvoice.InvoiceDate;
            vFCustInvoice.InvoiceDueDate = (pPCustInvoice.DueDateCalc.HasValue) ? pPCustInvoice.DueDateCalc : pPCustInvoice.DueDate;

            // [Add to P_CustInvoice for Later]
            vFCustInvoice.InvoicePrintDate = pPCustInvoice.InvoicePrintDate;

            vFCustInvoice.TermCode = pPCustInvoice.TermCode;
            vFCustInvoice.TermName = lTerms.SingleOrDefault<TermHd>(th => string.Equals(th.TermCode, vFCustInvoice.TermCode))?.TermAlias ?? pPCustInvoice.TermName;  //--> Term Name show on hover in the text

            vFCustInvoice.CurrencyCode = pPCustInvoice.CurrencyCode;
            vFCustInvoice.ExchangeRate = pPCustInvoice.exchangeRate;


            // [Change for Later] --> need Confirmation
            vFCustInvoice.Amount = pPCustInvoice.TotalGrossAmount;

            vFCustInvoice.Remark = "";


            // [Add to P_CustInvoice for Latter]
            vFCustInvoice.SAPLastChangeDateTime = null;                 // Invoice LastChangeDateTime
            vFCustInvoice.LocalLastChangeDateTime = null;               // Denote when a value is locally updated

            vFCustInvoice.CancellationIndicator = pPCustInvoice.cancellationIndicator;
            vFCustInvoice.ReleaseStatusCode = pPCustInvoice.StatusCode;
            vFCustInvoice.ReleaseStatus = pPCustInvoice.Status;

            // Receipt Data -->  in which have 2 property
            // --- isPaidInFull         (bool)
            // --- _r                   (JArray)
            //              contains    {   receiptNumber: 123435,
            //                              receiptDate: DateTime,
            //                              receiptDescription: text,
            //                              receiptAmount: decimal,
            //                              currencyCode: text
            //                          }
            vFCustInvoice.ReceiptData = new JObject { {"isPaidInFull", false } }.ToString(Newtonsoft.Json.Formatting.None);

            vFCustInvoice.fgPrint = null;
            



            return vFCustInvoice;
        }


        /// <summary>
        /// Synchronizes a list of F_DeliveryNote objects to the database using the provided report context.
        /// </summary>
        /// <param name="context">The database context used for the operation.</param>
        /// <param name="lFDeliveryNotes">A list of F_DeliveryNote objects to be synced to the database.</param>
        /// <returns>
        /// A string indicating the result of the synchronization process, such as success or error message.
        /// </returns>
        public static string SyncFInvoiceToDatabase(ReportContext context, List<F_CustInvoice> lFInvoices)
        {
            // Counter
            int updateCounter = 0;
            int additionCounter = 0;

            foreach (F_CustInvoice fInvoiceEntry in lFInvoices)
            {
                //P_CustInvoice pParent = lPInvoices.SingleOrDefault<P_CustInvoice>(pC => pC.InvoiceID == fInvoiceEntry.InvoiceNumber) ?? new P_CustInvoice();


                bool isUpdate = context.F_CustInvoiceContext.Any<F_CustInvoice>(fdn => string.Equals(fdn.InvoiceNumber, fInvoiceEntry.InvoiceNumber));

                // Uptodate should return true
                // if entry and db equal
                // and false if not
                bool isUpToDate = isUpdate
                            // Check with entry in DB with current iterated value
                            ? isFInvoiceUptoDate(
                                context.F_CustInvoiceContext
                                       .Single<F_CustInvoice> 
                                       (fdn => string.Equals(fdn.InvoiceNumber, 
                                                             fInvoiceEntry.InvoiceNumber)), 
                                fInvoiceEntry)
                            // if its not Update ofcourse it will be true
                            : false;


                // is Needed to be updated
                // is NOT uptodate in Local db
                if (isUpdate && !isUpToDate)
                {
                    F_CustInvoice existingEntry = context.F_CustInvoiceContext
                                .Single<F_CustInvoice>(fdn => string.Equals(fdn.InvoiceNumber, fInvoiceEntry.InvoiceNumber));

                    fInvoiceEntry.ID = existingEntry.ID;
                    fInvoiceEntry.InvoiceFPPrintDate = existingEntry.InvoiceFPPrintDate;
                    fInvoiceEntry.InvoiceSentEmailDate = existingEntry.InvoiceSentEmailDate;
                    fInvoiceEntry.InvoiceConfirmedSentEmailDate = existingEntry.InvoiceConfirmedSentEmailDate;
                    fInvoiceEntry.InvoiceSentLetterDate = existingEntry.InvoiceSentLetterDate;
                    fInvoiceEntry.ReceiptPODate = existingEntry.ReceiptPODate;

                    fInvoiceEntry.fgPrint = existingEntry.fgPrint;
                    fInvoiceEntry.ReceiptData = existingEntry.ReceiptData;
                    fInvoiceEntry._metadata = existingEntry._metadata;
                    //fInvoiceEntry.ReceiptNumber = existingEntry.ReceiptNumber;
                    //fInvoiceEntry.ReceiptPostingDate = existingEntry.ReceiptPostingDate;


                    fInvoiceEntry.Remark = existingEntry.Remark;

                    context.Entry<F_CustInvoice>(existingEntry).CurrentValues.SetValues(fInvoiceEntry);

                    updateCounter++;
                }
                // is Needed to be updated
                // is uptodate
                else if (isUpdate && isUpToDate)
                {
                    F_CustInvoice existingEntry = context.F_CustInvoiceContext
                                .Single<F_CustInvoice>(fdn => string.Equals(fdn.InvoiceNumber, fInvoiceEntry.InvoiceNumber));

                    fInvoiceEntry.ID = existingEntry.ID;
                    fInvoiceEntry.InvoiceFPPrintDate = existingEntry.InvoiceFPPrintDate;
                    fInvoiceEntry.InvoiceSentEmailDate = existingEntry.InvoiceSentEmailDate;
                    fInvoiceEntry.InvoiceConfirmedSentEmailDate = existingEntry.InvoiceConfirmedSentEmailDate;
                    fInvoiceEntry.InvoiceSentLetterDate = existingEntry.InvoiceSentLetterDate;
                    fInvoiceEntry.ReceiptPODate = existingEntry.ReceiptPODate;

                    fInvoiceEntry.fgPrint = existingEntry.fgPrint;
                    fInvoiceEntry.ReceiptData = existingEntry.ReceiptData;
                    fInvoiceEntry._metadata = existingEntry._metadata;
                    //fInvoiceEntry.ReceiptNumber = existingEntry.ReceiptNumber;
                    //fInvoiceEntry.ReceiptPostingDate = existingEntry.ReceiptPostingDate;

                    fInvoiceEntry.Remark = existingEntry.Remark;
                }
                // is Needed to be added to db
                else if (!isUpdate)
                {
                    context.F_CustInvoiceContext.Add(fInvoiceEntry);
                    additionCounter++;
                }



            }
            int rowCount = context.SaveChanges();
            string result = additionCounter != 0 ? $"{additionCounter} Financial Invoice(s) Data Added.\n" : "No Financial Invoice Data Added.\n";
            result = updateCounter != 0 ? $"{result}{updateCounter} Financial Invoice(s) Data Updated." : $"{result}No Financial Invoice Data Updated.";
            return result;
        }

        public static (int statusCode, string invoiceNumber) PatchUpdateFInvoice(ReportContext context,
            PatchInvoiceDTO fInvoicePatchValue
            )
        {
            int statusCode = 200;
            try
            {
                F_CustInvoice existingEntry = context.F_CustInvoiceContext
                                .Single<F_CustInvoice>(fdn => fdn.InvoiceNumber == fInvoicePatchValue.InvoiceNumber);

                existingEntry.ReceiptPODate = fInvoicePatchValue.ReceiptPODate;
                existingEntry.InvoiceFPPrintDate = fInvoicePatchValue.InvoiceFPPrintDate;
                existingEntry.InvoiceSentEmailDate = fInvoicePatchValue.InvoiceSentEmailDate;
                existingEntry.InvoiceConfirmedSentEmailDate = fInvoicePatchValue.InvoiceConfirmedSentEmailDate;
                existingEntry.InvoiceSentLetterDate = fInvoicePatchValue.InvoiceSentLetterDate;
                existingEntry.Remark = fInvoicePatchValue.Remark;


                context.Entry<F_CustInvoice>(existingEntry).CurrentValues.SetValues(existingEntry);
            }
            catch (InvalidOperationException)
            {


                int cF_CustInvoice = context.F_CustInvoiceContext.Where<F_CustInvoice>(fdn => fdn.InvoiceNumber == fInvoicePatchValue.InvoiceNumber).Count();
                if (context.F_DeliveryNoteContext.Count() == 0)
                {
                    statusCode = 410;
                }
                else if (cF_CustInvoice > 1)
                {
                    statusCode = 409;
                }
                else
                {
                    statusCode = 400;
                }
            }
            catch (Exception)
            {
                statusCode = 400;
            }

            int count = statusCode == 200 ? context.SaveChanges() : -1;


            return (statusCode, fInvoicePatchValue.InvoiceNumber);
        }



        public static bool isInvoiceParentUpdated ( P_CustInvoice parent, F_CustInvoice child ) {
            bool isUpdated = false;

            // Check it if it updated
            isUpdated &= string.Equals(parent.cancellationIndicator, child.CancellationIndicator);
            isUpdated &= string.Equals(parent.StatusCode, child.ReleaseStatusCode);
            isUpdated &= string.Equals(parent.TermCode, child.TermCode);


            return isUpdated;
        }

        public static bool isFInvoiceUptoDate(F_CustInvoice inDB, F_CustInvoice inCurr) {

            // Return true if the entry in db is equal
            // with current F_Invoice 
            bool isUpdated = true;

            // Check it if it updated
            isUpdated &= inDB.InvoicePrintDate.Equals(inCurr.InvoicePrintDate);
            isUpdated &= string.Equals(inDB.TermName, inCurr.TermName);
            isUpdated &= string.Equals(inDB.CancellationIndicator, inCurr.CancellationIndicator);
            isUpdated &= string.Equals(inDB.ReleaseStatusCode, inCurr.ReleaseStatusCode);
            isUpdated &= string.Equals(inDB.TermCode, inCurr.TermCode);
            isUpdated &= inDB.LocalLastChangeDateTime == inCurr.LocalLastChangeDateTime;
            isUpdated &= inDB.SAPLastChangeDateTime == inCurr.SAPLastChangeDateTime;


            return isUpdated;
        }
        
        
        // General Function

        /// <summary>
        /// Calculates the interval in days between the received date and the delivery date.
        /// </summary>
        /// <param name="deliveryDateTime">The date and time (nullable).</param>
        /// <param name="receivedDateTime">The date and time(nullable).</param>
        /// <returns>
        /// A nullable integer representing the number of days between the received and delivery dates.
        /// Returns <c>null</c> if either date is <c>null</c>.
        /// </returns>
        public static Func<DateTime?, DateTime?, int?>
            calculateDateInterval = (startDateTime, endDateTime) => {
                if (startDateTime.HasValue && endDateTime.HasValue)
                {
                    if (startDateTime.Value.Date <= endDateTime.Value.Date)
                    {
                        return (int?)(endDateTime.Value.Date - startDateTime.Value.Date).TotalDays;
                    }
                    else
                    {
                        return null;
                    }
                }
                else
                {
                    return null;
                }

            };

    }
}



