using DocumentFormat.OpenXml.Office2010.Excel;
using MessagePack.Formatters;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using TaxIdnProject.InternalService;
using System.Text.Json;

namespace TaxIdnProject.Data
{
    public class SyncFinance
    {

        /// <summary>
        /// Synchronizes Outward Bank.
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
            string endDateFormated = endDate.ToString("yyyy'-'MM'-'dd'T'23':'59':'59");

            // 2024-12-11T00:00:00 

            // Using max possible
            int skipAmount = 0;
            int skipStep = 1;
            //int skipStep = 100;

            // Loop Condition
            bool moreFetch = true;

            List<(OutwardBank, List<OutwardBankItem>)> parsedBankData = new List<(OutwardBank, List<OutwardBankItem>)>();


            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentOutwardBankUrl = String.Format(urlFormatted, skipAmount, startDateFormated, endDateFormated);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentOutwardBankUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;
                    skipAmount += skipStep;

                    

                    // Metric
                    DateTime _startParse = DateTime.Now;

                    foreach (JObject outwardBankEntry in resultsArray)
                    {
                        string LifeCycleStatus = outwardBankEntry.Value<string?>("LifeCycleStatusCode") ?? "";
                        string PaymentExecutionStatus = outwardBankEntry.Value<string?>("PaymentExecutionStatusCode") ?? "";
                        if(LifeCycleStatus == "4" || PaymentExecutionStatus == "10" || PaymentExecutionStatus == "7")
                        {
                            continue;
                        }
                        else
                        {
                            (OutwardBank, List<OutwardBankItem>) newData = OutwardBankParse(context, outwardBankEntry);
                            parsedBankData.Add(newData);
                        }
                    }

                    //// DEBUG
                    //TimeSpan _avgParseTime = (DateTime.Now - _startParse).Divide(resultsArray.Count);
                    //string debugAvgParseTime = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Average Parse Time : {_avgParseTime.ToString(@"d\.hh\:mm\.fff")}";
                    //DebugInvoice(debugAvgParseTime, isDebug);


                }
            }


            string result = "";
            lock (lockSevice)
            {
                //Add to DB
                result = SyncOutwardBankToDatabase(context, parsedBankData);

            }
            return result;
        }

        public static (OutwardBank outward, List<OutwardBankItem> outwardItem) OutwardBankParse(
            ReportContext context,
            JObject BankData
            )
        {

            OutwardBank NewBankData = new OutwardBank();
            List<OutwardBankItem> listItem = new List<OutwardBankItem>();
            OutwardBankItem NewBankItem = new OutwardBankItem();

            NewBankData.OutwardTransferID = BankData.Value<string?>("ID") ?? default;
            
            NewBankData.PostingDate = BankData.Value<DateTime?>("AccountingTransactionDate") ?? default;
            NewBankData.LastChangeDateTime = BankData.Value<DateTime?>("LastChangeDateTime") ?? default;
            NewBankData.LifeCycleStatusText = BankData.Value<string?>("LifeCycleStatusCodeText") ?? default;

            //Get From Business Partner
            JObject BusinessPartner = BankData.Value<JObject>("BusinessPartner");

            JArray? BusinessPartner_Common = BusinessPartner.Value<JArray>("Common") ?? new JArray();
            int count_common = BusinessPartner_Common.Count();
            foreach (JObject commonObject in BusinessPartner_Common)
            {
                count_common = commonObject.Count;
                break;
            }

            if (count_common > 2)
            {
                foreach (var data in BusinessPartner_Common)
                {
                    NewBankData.Payee = (BusinessPartner.Value<string?>("InternalID") ?? "") + " - " + (data.Value<string?>("BusinessPartnerName") ?? "");
                }
            }
            else //For Bank to Bank Case -> No Payee, have to get from Accounting Document / Journal Entry
            {
                JToken AccountingDocument = BankData.Value<JToken>("AccountingDocument");
                JArray AccountingDocumentItem = AccountingDocument.Value<JArray>("AccountingDocumentItem");
                foreach (JToken data in AccountingDocumentItem)
                {
                    string DebitCreditCode = data.Value<string>("DebitCreditCode");
                    if (DebitCreditCode.Equals("1") && (data.Value<string>("ChartOfAccountsItemCode").Equals("111299") || data.Value<string>("ChartOfAccountsItemCode").Equals("111298")))
                    {
                        JToken CashItem = data.Value<JToken>("CashLedgerAccountItem");
                        NewBankData.Payee = CashItem.Value<string>("BusinessPartnerFormattedName") + " - " + AccountingDocumentItem.FirstOrDefault().Value<JToken>("currencyCode").ToString();
                        break;
                    }
                }
            }




            //Get From House Bank Account
            JObject HouseBankAccount = BankData.Value<JObject>("HouseBankAccount");
            NewBankData.PayeeBankAccountID = HouseBankAccount.Value<string?>("Description") ?? default;
            NewBankData.PayerBankAccountNumber = HouseBankAccount.Value<string?>("BankAccountID") ?? default;

            JArray Item = BankData.Value<JArray>("Item");
            //For Suplier Invoice Reference
            if (Item.Count > 0)
            {
                int i = 1;
                foreach (JToken data in Item)
                {
                    string TypeCode = data.Value<string>("TypeCode");
                    //Only Get Supplier Invoice Type
                    if (TypeCode.Equals("127") == true)
                    {
                        //Get Outward Bank ID Reference
                        NewBankItem.OutwardTransferID = BankData.Value<string?>("ID") ?? default;
                        NewBankItem.PostingDate = BankData.Value<DateTime?>("AccountingTransactionDate") ?? default;
                        NewBankItem.ObjectID = data.Value<string?>("ObjectID") ?? default;
                        NewBankItem.DocType = "Supplier Invoice";

                        //Get Supplier Invoice ID
                        NewBankItem.SINumber = data.Value<string>("ID2") ?? "";
                        NewBankItem.Amount = data.Value<decimal?>("NetAmount") ?? default;

                        (DateTime?, string?, List<string>?, List<string>?) SIextract = SupplierInvoiceExtract(context, data.Value<string>("ID2"));

                        NewBankItem.SIDate = SIextract.Item1;
                        //Check if PO ref is not empty
                        if (!SIextract.Item2.Equals("Empty") && !SIextract.Item2.Equals("0"))
                        {
                            NewBankItem.PONumber = SIextract.Item2 ?? "";
                            string? GnS_Reference = string.Join("", SIextract.Item3.Where(i => i != null || i != ""));
                            string? GnS_DocType = string.Join("", SIextract.Item4.Where(i => i != null || i != ""));
                            NewBankItem.RPONumber = GnS_Reference + ";" + GnS_DocType;

                            //if (SIextract.Item4[i].Equals("Goods and Service Acknowledgement"))
                            //{
                            //    NewBankItem.RPODate = getGoodsAndServiceDate(SIextract.Item3, context);
                            //} else if (SIextract.Item4[i].Equals("Inbound Delivery"))
                            //{
                            //    NewBankItem.RPODate = getInboundDeliveryDate(SIextract.Item3, context);
                            //}

                            List<string> allDates = new List<string>();

                            for (int n = 0; n < SIextract.Item3.Count; n++)
                            {
                                string refNo = SIextract.Item3[n].TrimEnd(',');
                                string docType = SIextract.Item4[n].TrimEnd(',');
                                DateTime? rpoDate = null;

                                if (docType.Equals("Goods and Service Acknowledgement"))
                                {
                                    rpoDate = getGoodsAndServiceDate(refNo, context);
                                }
                                else if (docType.Equals("Inbound Delivery"))
                                {
                                    rpoDate = getInboundDeliveryDate(refNo, context);
                                }

                                if (rpoDate.HasValue)
                                {
                                    // store as formatted string (e.g. yyyy-MM-dd)
                                    allDates.Add(rpoDate.Value.ToString("yyyy-MM-dd"));
                                }
                            }

                            // join into one string for SSRS
                            NewBankItem.RPODate = string.Join(",", allDates);

                            (DateTime?, string?, string?) POextract = PurchaseOrderExtract(context, NewBankItem.PONumber);

                            NewBankItem.PODate = POextract.Item1;

                            System.Collections.Generic.Dictionary<string, string> Ref = new System.Collections.Generic.Dictionary<string, string>();

                            bool? index1 = POextract.Item2.ToLower().Contains('|');
                            //Double ID
                            if (index1 == true)
                            {
                                string[] pairs = POextract.Item2.Split('|');
                                foreach (string pair in pairs)
                                {
                                    string[] inPair = pair.Split(";");
                                    if (inPair.Length == 2) // Ensure we have both ID and Type
                                    {
                                        string id = inPair[0];
                                        string type = inPair[1];

                                        //Ref[id] = type; // Use the ID as the key and the Type as the value

                                        if (type.Equals("Purchase Request"))
                                        {
                                            DateTime? PRDate = getPRDate(id, context);
                                            NewBankItem.PRNumber = id;
                                            NewBankItem.PRDate = PRDate;
                                        }
                                        else if(type.Equals("Shopping Cart"))
                                        {
                                            NewBankItem.SCNumber = id;
                                        }
                                    }
                                }
                            }
                            else //SingleID
                            {
                                string[] singlePair = POextract.Item2.Split(';');
                                string singleID = singlePair[0];
                                string singleType = singlePair[1];
                                if (singleType.Equals("Purchase Request"))
                                {
                                    DateTime? PRDate = getPRDate(singleID, context);
                                    NewBankItem.PRNumber = singleID;
                                    NewBankItem.PRDate = PRDate;
                                }else if (singleType.Equals("Shopping Cart"))
                                {
                                    NewBankItem.SCNumber = singleID;
                                }
                            }
                        }
                        //If Purchase Order Reference is empty, get the invoice description
                        else if(SIextract.Item4.Equals("Invoice Description"))
                        {
                            //If PO ID is empty
                            NewBankItem.Description = SIextract.Item3[0] ?? "";
                        }

                        //Add Json data for Journal Entry ID and for Reference Type
                        JToken AccountingDocument = BankData.Value<JToken>("AccountingDocument");
                        string? JournalEntryID = AccountingDocument.Value<string?>("ID") ?? "";
                        NewBankItem.JsonData = new JObject { { "JournalEntryID", JournalEntryID }, {"ReferenceType", "Item" } }.ToString(Newtonsoft.Json.Formatting.None);

                        listItem.Add(NewBankItem);
                    }
                    //For Receivable and Payable Type
                    else if(TypeCode.Equals("798") == true)
                    {
                        NewBankItem.OutwardTransferID = BankData.Value<string?>("ID") ?? default;
                        NewBankItem.PostingDate = BankData.Value<DateTime?>("AccountingTransactionDate") ?? default;
                        NewBankItem.ObjectID = data.Value<string?>("ObjectID") ?? default;

                        //Get Doc Number
                        NewBankItem.DocNumber = data.Value<string?>("ID2") ?? default;
                        string DocumentNumber1 = NewBankItem.DocNumber.Substring(0,1);
                        NewBankItem.DocDate = data.Value<DateTime?>("OriginalDocumentDate") ?? DateTime.MinValue;
                        //Get Doc Description
                        NewBankItem.Description = data.Value<string?>("ID") ?? default;
                        //Minus Only for Other Receivable
                        if (DocumentNumber1 == "3")
                        {
                            NewBankItem.Amount = (data.Value<decimal?>("NetAmount") ?? default) * -1;
                            NewBankItem.DocType = "Receivable";
                        }
                        else
                        {
                            NewBankItem.Amount = data.Value<decimal?>("NetAmount") ?? default;
                            NewBankItem.DocType = "Payable";
                        }

                        //Add Json data for Journal Entry ID and for Reference Type
                        JToken AccountingDocument = BankData.Value<JToken>("AccountingDocument");
                        string? JournalEntryID = AccountingDocument.Value<string?>("ID") ?? "";
                        NewBankItem.JsonData = new JObject { { "JournalEntryID", JournalEntryID }, { "ReferenceType", "Item" } }.ToString(Newtonsoft.Json.Formatting.None);

                        listItem.Add(NewBankItem);
                    }

                    NewBankItem = new OutwardBankItem();
                    i += 1;
                }

            }
            else //For GL Account Reference
            {
                JToken AccountingDocument = BankData.Value<JToken>("AccountingDocument");
                JArray AccountingDocumentItem = AccountingDocument.Value<JArray>("AccountingDocumentItem");
                if (AccountingDocumentItem != null)
                {
                    foreach (JToken data in AccountingDocumentItem)
                    {
                        NewBankItem.GLAccountNumber = data.Value<string>("ChartOfAccountsItemCode") ?? "";
                        NewBankItem.GLAccountDescription = data.Value<string>("ChartOfAccountsItemCodeText") ?? "";
                        if(NewBankItem.GLAccountDescription.Contains("Bank") || NewBankItem.GLAccountDescription.Contains("Petty"))
                        {
                            continue;
                        }
                        NewBankItem.OutwardTransferID = BankData.Value<string?>("ID") ?? default;
                        NewBankItem.PostingDate = BankData.Value<DateTime?>("AccountingTransactionDate") ?? default;
                        NewBankItem.ObjectID = data.Value<string?>("FormattedID") ?? default;
                        
                        NewBankItem.Amount = data.Value<decimal>("BusinessTransactionCurrencyAmount");
                        NewBankItem.Description = data.Value<string>("Note") ?? "";
                        NewBankItem.DocType = "GL Account";

                        string SubledgerAccountTypeCode = data.Value<string>("SubledgerAccountTypeCode");
                        //Get Only Cost Center Sub Ledger
                        if (SubledgerAccountTypeCode.Equals("09"))
                        {
                            JToken OverHeadCostItem = data.Value<JToken>("OverheadCostLedgerAccountItem") ?? default;
                            string? CostCenterUUID = OverHeadCostItem.Value<string>("CostCentreUUID") ?? "";
                            NewBankItem.CostCenterNumber = getCostCenterID(CostCenterUUID, context);
                        }

                        //Add Json data for Journal Entry ID and for Reference Type
                        JToken AccountingDocument_Jt = BankData.Value<JToken>("AccountingDocument");
                        string? JournalEntryID = AccountingDocument_Jt.Value<string?>("ID") ?? "";
                        NewBankItem.JsonData = new JObject { { "JournalEntryID", JournalEntryID }, { "ReferenceType", "GLAccount" } }.ToString(Newtonsoft.Json.Formatting.None);

                        listItem.Add(NewBankItem);

                        NewBankItem = new OutwardBankItem();
                    }
                }
                else //If Status = In Approval and Item Reference = GL Account
                {
                    NewBankItem.OutwardTransferID = BankData.Value<string?>("ID") ?? default;
                    NewBankItem.PostingDate = BankData.Value<DateTime?>("AccountingTransactionDate") ?? default;
                    NewBankItem.DocType = "GL Account";
                }
                
                
            }

            return (NewBankData, listItem);

        }

        public static (DateTime? SupplierInvoiceDate, string? PORef, List<string>? GnSRef, List<string>? GnSDocType) SupplierInvoiceExtract(
            ReportContext context,
            string SInum,
            int retry = 3
            )
        {
            bool moreFetch = true;
            DateTime? SIdate = DateTime.MinValue;
            string? PO = "0";
            List<string>? GnS = new List<string>();
            List<string>? DocType = new List<string>();
            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlSupplierInvoice = _param.uriAPI["NewSupplierInvoice"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlSupplierInvoice, SInum);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {
                        SIdate = data.Value<DateTime?>("TransactionDate") ?? null;
                        //Get Purchase Order ID
                        //Check if PO is not exist
                        JToken POdata = data.Value<JToken>("PurchaseOrderReference");
                        if(POdata.Count() > 0)
                        {
                            PO = POdata.FirstOrDefault().Value<JToken>("ID").ToString() ?? " ";

                            JToken Inbound = data.Value<JToken>("ConfirmedInboundDeliveryReference");
                            if (Inbound.Count() > 0)
                            {
                                foreach(JObject test in Inbound)
                                {
                                    if(GnS.Count == 0)
                                    {
                                        GnS.Add(test.Value<JToken>("ID").ToString() + "," ?? "");
                                        DocType.Add("Inbound Delivery,");
                                    }
                                    else
                                    {
                                        if(!GnS.Any<string>(i => i == (test.Value<JToken>("ID").ToString() + "," ?? ""))){
                                            GnS.Add(test.Value<JToken>("ID").ToString() + "," ?? "");
                                            DocType.Add("Inbound Delivery,");
                                        }
                                    }
                                    
                                }

                            }
                            else
                            {
                                JToken GnSData = data.Value<JToken>("GoodsAndServiceAcknowledgementReference");
                                GnS.Add(GnSData.FirstOrDefault().Value<JToken>("ID")?.ToString() ?? " ");
                                DocType.Add("Goods and Service Acknowledgement"); 
                            }
                        }
                        else//Scenario if Purchase Order is empty
                        {
                            PO = "Empty";
                            GnS.Add(data.Value<string?>("InvoiceDescription") ?? null);
                            DocType.Add("Invoice Description");
                        }

                        

                    }
                }
            }

            return (SIdate,PO,GnS,DocType);

        }

        public static DateTime? getGoodsAndServiceDate(
            string? GnS_ID,
            ReportContext context,
            int retry = 3)
        {
            bool moreFetch = true;
            DateTime? Date = DateTime.MinValue;

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Parameter
            string urlGoodsAndService = _param.uriAPI["NewGoodsAndService"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlGoodsAndService, GnS_ID);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the remaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {
                        Date = data.Value<DateTime?>("TransactionDate") ?? DateTime.MinValue;
                    }
                }
            }

            return Date;

        }

        public static DateTime? getInboundDeliveryDate(
            string? Inbound_ID,
            ReportContext context,
            int retry = 3)
        {
            bool moreFetch = true;
            DateTime? Date = DateTime.MinValue;

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Parameter
            string urlGoodsAndService = _param.uriAPI["NewConfirmedInboundDeliv"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlGoodsAndService, Inbound_ID);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the remaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {   
                        JArray? InboundDelivDate = data.Value<JArray>("Date") ?? new JArray();
                        JToken? startDateTimeToken = InboundDelivDate.FirstOrDefault().Value<JToken?>("StartDateTime");
                        if (startDateTimeToken != null)
                        {
                            string startDateTimeString = startDateTimeToken.ToString();
                            if (DateTime.TryParse(startDateTimeString, out DateTime parsedDateTime))
                            {
                                Date = parsedDateTime;
                            }
                        }
                    }
                }
            }

            return Date;

        }

        public static (DateTime? PODate, string? RPORef, string? RPODocType) PurchaseOrderExtract(
            ReportContext context,
            string POnum,
            int retry = 3
            )
        {
            bool moreFetch = true;
            DateTime? POdate = DateTime.MinValue;
            string? PO = "0";
            string? RPO = "0";
            string? SC = "";
            bool? DocTypeSC = false;
            string? PR = "";
            bool? DocTypePR = false;
            string? DocType = "";
            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlPurchaseOrder = _param.uriAPI["NewPurchaseOrder"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlPurchaseOrder, POnum);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {
                        POdate = data.Value<DateTime?>("OrderedDateTime") ?? null;
                        //Get Purchase Order ID
                        JArray RefData = data.Value<JArray>("Document_Reference");
                        
                        foreach (JToken test in RefData)
                        {
                            string? TempDocType = test.Value<string>("TypeCode") ?? "";
                            string? TempDocTypeText = test.Value<string>("TypeCodeText") ?? "";

                            if (TempDocType.Equals("62"))
                            {
                                SC = test.Value<string>("ID") ?? "";
                                DocTypeSC = true;
                            }else if (TempDocType.Equals("108"))
                            {
                                PR = test.Value<string>("ID") ?? "";
                                DocTypePR = true;
                            }
                        }

                        //Assign ID and Doc Type to Variable
                        if (DocTypePR == true && DocTypeSC == true)
                        {
                            RPO = PR + ";Purchase Request|" + SC + ";Shopping Cart";
                            DocType = "Purchase Request;Shopping Cart";
                        }
                        else if(DocTypePR == true)
                        {
                            RPO = PR + ";Purchase Request";
                            DocType = "Purchase Request";
                        }
                        else
                        {
                            RPO = SC + ";Shopping Cart";
                            DocType = "Shopping Cart";
                        }
                    }
                }
            }

            return (POdate, RPO, DocType);

        }

        public static DateTime? getPRDate(
            string? PR_ID, 
            ReportContext context, 
            int retry = 3)
        {
            bool moreFetch = true;
            DateTime? PRdate = DateTime.MinValue;

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlSupplierInvoice = _param.uriAPI["NewPurchaseRequest"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlSupplierInvoice, PR_ID);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {
                        JToken Item = data.Value<JToken>("Item");
                        PRdate = Item.FirstOrDefault().Value<DateTime?>("CreationDateTime") ?? DateTime.MinValue;
                    }
                }
            }

            return PRdate;

        }

        public static string? SyncOutwardBankToDatabase(
            ReportContext context, 
            List<(OutwardBank outwardBank, 
                List<OutwardBankItem> outwardBankItems)> BankData)
        {
            // Counter
            int updateCounter = 0;
            int additionCounter = 0;

            foreach ((OutwardBank outwardBank, List<OutwardBankItem> outwardBankItems) data in BankData)
            {
                bool isUpdate = false;
                bool isUpToDate = false;
                if (data.outwardBankItems.Count() == 0)
                {
                    var payload = new { JournalEntryID = "", ReferenceType = "" };
                    string json = JsonSerializer.Serialize(payload);
                    OutwardBankItem emptyItem = new OutwardBankItem();
                    emptyItem.JsonData = json;
                    emptyItem.ObjectID = data.outwardBank.OutwardTransferID + " - 01";
                    emptyItem.OutwardTransferID = data.outwardBank.OutwardTransferID;
                    data.outwardBankItems.Add(emptyItem);
                }
                else
                {
                    string? IncomingJson = data.outwardBankItems[0].JsonData ?? null;
                    JObject? JsonDataIncoming = JObject.Parse(IncomingJson) ?? new JObject();
                    string? JournalEntry_Incoming = JsonDataIncoming.Value<string?>("JournalEntryID") ?? null;
                    string? ReferenceType_Incoming = JsonDataIncoming.Value<string?>("ReferenceType") ?? null;

                    bool? CurrentJsonItemExist = context.OutwardBankItemContext.Any<OutwardBankItem>(t => t.JsonData == data.outwardBankItems[0].JsonData);
                    
                    if (CurrentJsonItemExist == true)//For Check if data on db already have json
                    {
                        string? JsonDataFromDB = context.OutwardBankItemContext.FirstOrDefault(a => a.OutwardTransferID == data.outwardBank.OutwardTransferID)?.JsonData ?? null;
                        if (JsonDataFromDB == null) {
                            break;
                        }
                        JObject JOb_DB = JObject.Parse(JsonDataFromDB);
                        string? JournalEntryID_DB = JOb_DB.Value<string?>("JournalEntryID") ?? "";
                        string? ReferenceType_DB = JOb_DB.Value<string?>("ReferenceType") ?? "";
                        isUpdate = context.OutwardBankContext.Any<OutwardBank>(ci => string.Equals(ci.OutwardTransferID, data.outwardBank.OutwardTransferID) && ci.PostingDate == data.outwardBank.PostingDate);
                        isUpdate = isUpdate && (JournalEntryID_DB == JournalEntry_Incoming) && (ReferenceType_DB == ReferenceType_Incoming);
                        isUpToDate = isUpdate && context.OutwardBankContext.Any<OutwardBank>(ci => string.Equals(ci.OutwardTransferID, data.outwardBank.OutwardTransferID)
                                                            && (ci.LastChangeDateTime == data.outwardBank.LastChangeDateTime));
                    }
                    else// If not
                    {
                        isUpdate = context.OutwardBankContext.Any<OutwardBank>(ci => string.Equals(ci.OutwardTransferID, data.outwardBank.OutwardTransferID) && ci.PostingDate == data.outwardBank.PostingDate);
                        isUpToDate = isUpdate && context.OutwardBankContext.Any<OutwardBank>(ci => string.Equals(ci.OutwardTransferID, data.outwardBank.OutwardTransferID)
                                                            && (ci.LastChangeDateTime == data.outwardBank.LastChangeDateTime));
                    }
                }
                
                
                //Update Data
                if (isUpdate && !isUpToDate)
                {
                    OutwardBank existingEntry = context.OutwardBankContext.SingleOrDefault<OutwardBank>(ci => ci.OutwardTransferID == data.outwardBank.OutwardTransferID && ci.PostingDate == data.outwardBank.PostingDate);
                    data.outwardBank.OutwardTransferID = existingEntry.OutwardTransferID;
                    data.outwardBank.ID = existingEntry.ID;
                    //Update data for tbOutwardBank
                    context.Entry<OutwardBank>(existingEntry).CurrentValues.SetValues(data.outwardBank);

                    foreach (OutwardBankItem ItemEntry in data.outwardBankItems)
                    {
                        //OutwardBankItem existingItemEntry = context.OutwardBankItemContext
                        //        .SingleOrDefault<OutwardBankItem>(ci => ci.OutwardTransferID == ItemEntry.OutwardTransferID
                        //                                             && (ci.SINumber == ItemEntry.SINumber || ci.GLAccountNumber == ItemEntry.GLAccountNumber));
                        OutwardBankItem existingItemEntry = context.OutwardBankItemContext
                                .SingleOrDefault<OutwardBankItem>(ci => ci.OutwardTransferID == ItemEntry.OutwardTransferID && ci.ObjectID == ItemEntry.ObjectID && ci.PostingDate == ItemEntry.PostingDate);

                        if (existingItemEntry == null)
                        {
                            context.OutwardBankItemContext.Add(ItemEntry);
                        }
                        else
                        {
                            context.OutwardBankItemContext.Update(existingItemEntry);
                        }

                        //context.Entry<OutwardBankItem>(existingItemEntry).CurrentValues.SetValues(ItemEntry);

                    }
                    List<OutwardBankItem> d = (context.OutwardBankItemContext.Where(ci => ci.OutwardTransferID == existingEntry.OutwardTransferID)).ToList().Where(ci =>
                    {
                        return !data.outwardBankItems.Any(g => g.OutwardTransferID == ci.OutwardTransferID && g.ObjectID == ci.ObjectID);

                    }).ToList();
                    if(d != null)
                    {
                        context.OutwardBankItemContext.RemoveRange(d);
                    }
                    updateCounter++;
                }
                //Add Data
                else if(!isUpdate && !isUpToDate)
                {
                    context.OutwardBankContext.Add(data.outwardBank);
                    foreach (OutwardBankItem invoiceItemEntry in data.outwardBankItems)
                    {
                        context.OutwardBankItemContext.Add(invoiceItemEntry);
                    }
                    additionCounter++;
                }
            }

            int rowCount = context.SaveChanges();
            string result = additionCounter != 0 ? $"{additionCounter} Outward Bank(s) Data Added.\n" : "No Outward Bank(s) Data Added.\n";
            result = updateCounter != 0 ? $"{result}{updateCounter} Outward Bank(s) Data Updated." : $"{result}No Outward Bank(s) Data Updated.";
            return result;
        }

        public static string? getCostCenterID(string? CostCenter_UUID, 
            ReportContext context, 
            int retry = 3)
        {
            bool moreFetch = true;
            string? CostCenter_ID = "Empty" ?? "";

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlCostCenter = _param.uriAPI["NewCostCenterMaster"];

            using (HttpClient _client = new HttpClient())
            {
                _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", auth);
                // Main Loop of this Function
                while (moreFetch)
                {
                    string currentUrl = String.Format(urlCostCenter);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;

                    foreach (JObject data in resultsArray)
                    {
                        string UUID = data.Value<string>("UUID");
                        if (UUID.Equals(CostCenter_UUID))
                        {
                            CostCenter_ID = data.Value<string>("ID") ?? "Empty";
                        }
                    }
                }
            }

            return CostCenter_ID;

        }

    }
}

