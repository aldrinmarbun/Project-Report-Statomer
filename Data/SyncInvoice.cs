using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System.Text;
using TaxIdnProject.InternalService;

namespace TaxIdnProject.Data
{
    public class SyncInvoice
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
        public static string SynchronizeInvoicesInRange(
            ReportContext context,
            DateTime startDate,
            DateTime endDate,
            UniversalLockSevice lockSevice,
            int retry = 3,
            bool isDebug = false)
        {

            // Legal Processing TypeCode
            //List<string> allowedProcessingType = new List<string>() { "CI" };

            // Container
            List<(CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems)>
                invoiceContainer = new List<(CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems)>();

            // Get param
            // Create BasicAuth
            Parameters _param = new Parameters();
            string auth = Convert.ToBase64String(
                                  Encoding.ASCII.GetBytes(
                                  _param.securityWorkcenter["Username"] + ":" +
                                  _param.securityWorkcenter["Password"]));

            // API URL and Paramete
            string urlInvoice = _param.uriAPI["InvoiceFilterURL"];
            string urlSalesOrder = _param.uriAPI["ItemTextFromSalesOrder"];
            string urlRateTarget = _param.uriAPI["ExchangeRate"];

            string startDateFormated = startDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");
            string endDateFormated = endDate.ToString("yyyy'-'MM'-'dd'T'00':'00':'00");

            // 2024-12-11T00:00:00 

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
                    string currentInvoiceUrl = String.Format(urlInvoice, skipAmount, startDateFormated, endDateFormated);

                    string debugStringPos = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Current URL Invoice:"
                                          + $"{currentInvoiceUrl.Substring(currentInvoiceUrl.IndexOf("&$top=100&$skip="))}";
                    DebugInvoice(debugStringPos, isDebug);

                    JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(_client, currentInvoiceUrl, retry);

                    // Is that is the reaining data needed to be Fetched
                    moreFetch = resultsArray.Count == 100;
                    skipAmount += skipStep;

                    // Metric
                    DateTime _startParse = DateTime.Now;

                    foreach (JObject invoiceEntry in resultsArray)
                    {
                        (CustInvoice custInvoice,
                         List<CustInvoiceItem> custInvoiceItems)
                         parsedInvoiceData = ParseInvoiceEntry(context, invoiceEntry, _client,
                                                               urlSalesOrder, urlRateTarget);
                        invoiceContainer.Add(parsedInvoiceData);
                    }

                    // DEBUG
                    //TimeSpan _avgParseTime = (DateTime.Now - _startParse).Divide(resultsArray.Count);
                    //string debugAvgParseTime = $"[{DateTime.Now.ToString("HH:mm:ss.fff")}] Average Parse Time : {_avgParseTime.ToString(@"d\.hh\:mm\.fff")}";
                    //DebugInvoice(debugAvgParseTime, isDebug);
                   

                }
            }


            string result = "";
            lock (lockSevice) {
                result = SyncInvoiceToDatabase(context, ref invoiceContainer);
                // Process it and add to DB
                List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)> processInvoiceResultArray = SyncAndProcessRawInvoice(context, invoiceContainer);

            }
            return result;
        }



        /// <summary>
        /// Parses a JSON invoice entry into a <c>CustInvoice</c> object and its related list of <c>CustInvoiceItem</c> objects,
        /// using additional sales order data retrieved via OData API calls.
        /// </summary>
        /// <param name="context">The database context used for any required lookups or logging.</param>
        /// <param name="invoiceValue">The <c>JObject</c> representing the raw invoice data.</param>
        /// <param name="client">An <c>HttpClient</c> instance with the necessary authentication headers set.</param>
        /// <param name="urlSalesOrder">The API URL used to fetch sales order data related to the invoice.</param>
        /// <param name="urlExchangeRate">The API URL used to fetch exchange rate data relevant to the invoice.</param>
        /// <param name="retry">The number of retry attempts in case an API call fails (default is 3).</param>
        /// <returns>
        /// A tuple containing the parsed <c>CustInvoice</c> object and a list of associated <c>CustInvoiceItem</c> objects.
        /// </returns>
        public static (CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems) ParseInvoiceEntry(
            ReportContext context,
            JObject invoiceValue,
            HttpClient client,
            string urlSalesOrder,
            string urlExchangeRate,
            int retry = 3)
        {

            CustInvoice custInvoiceContainer = new CustInvoice();
            List<CustInvoiceItem> custInvoiceItemsContainer = new List<CustInvoiceItem>();

            // Parsing The CustInvoice info
            custInvoiceContainer.ObjectID = invoiceValue.Value<string?>("ObjectID") ?? default;
            custInvoiceContainer.Date = invoiceValue.Value<DateTime?>("Date") ?? default;
            custInvoiceContainer.InvID = invoiceValue.Value<string?>("ID") ?? default;

            custInvoiceContainer.ReferenceBusinessTransactionDocumentID = invoiceValue.Value<string?>("ReferenceBusinessTransactionDocumentID") ?? default;
            custInvoiceContainer.ProcessingTypeCode = invoiceValue.Value<string?>("ProcessingTypeCode") ?? default;
            custInvoiceContainer.ProcessingTypeCodeText = invoiceValue.Value<string?>("ProcessingTypeCodeText") ?? default;

            custInvoiceContainer.TypeCode = invoiceValue.Value<string?>("TypeCode") ?? default;
            custInvoiceContainer.TypeCodeText = invoiceValue.Value<string?>("TypeCodeText") ?? default;

            custInvoiceContainer.CancellationDocumentIndicator = invoiceValue.Value<string?>("CancellationDocumentIndicator") ?? default;

            custInvoiceContainer.DeviatingPostingDate = invoiceValue.Value<DateTime?>("DeviatingPostingDate") ?? default;
            custInvoiceContainer.CreationDateTime = invoiceValue.Value<DateTime?>("CreationDateTime") ?? default;
            custInvoiceContainer.ConsistencyStatusCode = invoiceValue.Value<string?>("ConsistencyStatusCode") ?? default;

            custInvoiceContainer.ReleaseStatusCode = invoiceValue.Value<string?>("ReleaseStatusCode") ?? default;
            custInvoiceContainer.ReleaseStatusCodeText = invoiceValue.Value<string?>("ReleaseStatusCodeText") ?? default;
            custInvoiceContainer.ApprovalStatusCode = invoiceValue.Value<string?>("ApprovalStatusCode") ?? default;
            custInvoiceContainer.ApprovalStatusCodeText = invoiceValue.Value<string?>("ApprovalStatusCodeText") ?? default;

            custInvoiceContainer.TotalGrossAmount = invoiceValue.Value<decimal?>("TotalGrossAmount") ?? default;
            custInvoiceContainer.TotalGrossAmountCurrencyCode = invoiceValue.Value<string?>("TotalGrossAmountCurrencyCode") ?? default;
            custInvoiceContainer.TotalGrossAmountCurrencyCodeText = invoiceValue.Value<string?>("TotalGrossAmountCurrencyCodeText") ?? default;

            custInvoiceContainer.TotalNetAmount = invoiceValue.Value<decimal?>("TotalNetAmount") ?? default;
            custInvoiceContainer.TotalNetAmountCurrencyCode = invoiceValue.Value<string?>("TotalNetAmountCurrencyCode") ?? default;
            custInvoiceContainer.TotalNetAmountCurrencyCodeText = invoiceValue.Value<string?>("TotalNetAmountCurrencyCodeText") ?? default;

            custInvoiceContainer.TotalTaxAmount = invoiceValue.Value<decimal?>("TotalTaxAmount") ?? default;
            custInvoiceContainer.TotalTaxAmountCurrencyCode = invoiceValue.Value<string?>("TotalTaxAmountCurrencyCode") ?? default;
            custInvoiceContainer.TotalTaxAmountCurrencyCodeText = invoiceValue.Value<string?>("TotalTaxAmountCurrencyCodeText") ?? default;

            custInvoiceContainer.TextExistsIndicator = invoiceValue.Value<string?>("TextExistsIndicator") ?? default;
            custInvoiceContainer.UUID = invoiceValue.Value<string?>("UUID") ?? default;
            custInvoiceContainer.LegalID = invoiceValue.Value<string?>("LegalID") ?? default;

            custInvoiceContainer.AccountsReceivableDueItemTypeCode = invoiceValue.Value<string?>("AccountsReceivableDueItemTypeCode") ?? default;
            custInvoiceContainer.AccountsReceivableDueItemTypeCodeText = invoiceValue.Value<string?>("AccountsReceivableDueItemTypeCodeText") ?? default;

            custInvoiceContainer.LastChangeDateTime = invoiceValue.Value<DateTime?>("LastChangeDateTime") ?? default;
            custInvoiceContainer.TransferLocationName = invoiceValue.Value<string?>("TransferLocationName") ?? default;
            custInvoiceContainer.ClassificationCode = invoiceValue.Value<string?>("ClassificationCode") ?? default;
            custInvoiceContainer.ClassificationCodeText = invoiceValue.Value<string?>("ClassificationCodeText") ?? default;

            custInvoiceContainer.CurrencyCode = invoiceValue.Value<string?>("CurrencyCode") ?? default;
            custInvoiceContainer.CurrencyCodeText = invoiceValue.Value<string?>("CurrencyCodeText") ?? default;
            //  END Easy Part

            //Payment Control
            JToken jsonPaymentControl = invoiceValue.Value<JToken>("PaymentControl");

            custInvoiceContainer.pc_ObjectID = jsonPaymentControl.Value<JToken>("ObjectID")?.ToString() ?? " ";
            custInvoiceContainer.pc_ParentObjectID = jsonPaymentControl.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            custInvoiceContainer.pc_PaymentReferenceID = jsonPaymentControl.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
            custInvoiceContainer.pc_PaymentReferenceTypeCode = jsonPaymentControl.Value<JToken>("PaymentReferenceID")?.ToString() ?? " ";
            custInvoiceContainer.pc_PaymentReferenceTypeCodeText = jsonPaymentControl.Value<JToken>("PaymentReferenceTypeCodeText")?.ToString() ?? " ";
            custInvoiceContainer.pc_PaymentFormCode = jsonPaymentControl.Value<JToken>("PaymentFormCode")?.ToString() ?? " ";
            custInvoiceContainer.pc_PaymentFormCodeText = jsonPaymentControl.Value<JToken>("PaymentFormCodeText")?.ToString() ?? " ";


            //Buyer Party
            JToken buyerPartyJson = invoiceValue.Value<JToken>("BuyerParty");
            JToken buyerPartyNameJson = buyerPartyJson.Value<JToken>("BuyerPartyName");
            JToken buyerPartyFormatAddress = buyerPartyJson.Value<JToken>("BuyerPartyFormattedAddress");

            custInvoiceContainer.bp_ObjectID = buyerPartyJson.Value<JToken>("ObjectID")?.ToString() ?? " ";
            custInvoiceContainer.bp_ParentObjectID = buyerPartyJson.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            custInvoiceContainer.bp_PartyID = buyerPartyJson.Value<JToken>("PartyID")?.ToString() ?? " "; ;
            custInvoiceContainer.bp_FormattedName = buyerPartyNameJson.FirstOrDefault().Value<JToken>("FormattedName")?.ToString() ?? " "; ;
            custInvoiceContainer.bp_FormattedPostalAddressDescription = buyerPartyFormatAddress.FirstOrDefault().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";


            //Involved Party
            JToken involvedPartyArray = invoiceValue.Value<JToken>("InvolvedParty");
            int i = 0;
            foreach (JObject involvedParty in involvedPartyArray)
            {
                switch (i)
                {

                    case 0:
                        {
                            custInvoiceContainer.ip_ObjectID = involvedParty.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip_ParentObjectID = involvedParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip_PartyID = involvedParty.Value<JToken>("PartyID")?.ToString() ?? " ";
                            custInvoiceContainer.ip_PartyTypeCode = involvedParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip_PartyTypeCodeText = involvedParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";

                            custInvoiceContainer.ip_RoleCode = involvedParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip_RoleCodeText = involvedParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";

                            JToken involvedPartyNamePart = involvedParty.Value<JToken>("InvolvedPartyDisplayName");
                            custInvoiceContainer.ip_FormattedName = involvedPartyNamePart?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken involvedPartyAddressPart = involvedParty.Value<JToken>("InvolvedPartyFormattedAddress");
                            custInvoiceContainer.ip_FormattedPostalAddressDescription = involvedPartyAddressPart?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";

                            break;
                        }
                    case 1:
                        {
                            custInvoiceContainer.ip2_ObjectID = involvedParty.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip2_ParentObjectID = involvedParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip2_PartyID = involvedParty.Value<JToken>("PartyID")?.ToString() ?? " ";
                            custInvoiceContainer.ip2_PartyTypeCode = involvedParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip2_PartyTypeCodeText = involvedParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";

                            custInvoiceContainer.ip2_RoleCode = involvedParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip2_RoleCodeText = involvedParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";

                            JToken involvedPartyNamePart = involvedParty.Value<JToken>("InvolvedPartyDisplayName");
                            custInvoiceContainer.ip2_FormattedName = involvedPartyNamePart?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken involvedPartyAddressPart = involvedParty.Value<JToken>("InvolvedPartyFormattedAddress");
                            custInvoiceContainer.ip2_FormattedPostalAddressDescription = involvedPartyAddressPart?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";


                            break;
                        }
                    case 2:
                        {
                            custInvoiceContainer.ip3_ObjectID = involvedParty.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip3_ParentObjectID = involvedParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip3_PartyID = involvedParty.Value<JToken>("PartyID")?.ToString() ?? " ";
                            custInvoiceContainer.ip3_PartyTypeCode = involvedParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip3_PartyTypeCodeText = involvedParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";

                            custInvoiceContainer.ip3_RoleCode = involvedParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip3_RoleCodeText = involvedParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";

                            JToken involvedPartyNamePart = involvedParty.Value<JToken>("InvolvedPartyDisplayName");
                            custInvoiceContainer.ip3_FormattedName = involvedPartyNamePart?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken involvedPartyAddressPart = involvedParty.Value<JToken>("InvolvedPartyFormattedAddress");
                            custInvoiceContainer.ip3_FormattedPostalAddressDescription = involvedPartyAddressPart?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";


                            break;
                        }
                    case 3:
                        {
                            custInvoiceContainer.ip4_ObjectID = involvedParty.Value<JToken>("ObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip4_ParentObjectID = involvedParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                            custInvoiceContainer.ip4_PartyID = involvedParty.Value<JToken>("PartyID")?.ToString() ?? " ";
                            custInvoiceContainer.ip4_PartyTypeCode = involvedParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip4_PartyTypeCodeText = involvedParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";

                            custInvoiceContainer.ip4_RoleCode = involvedParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
                            custInvoiceContainer.ip4_RoleCodeText = involvedParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";

                            JToken involvedPartyNamePart = involvedParty.Value<JToken>("InvolvedPartyDisplayName");
                            custInvoiceContainer.ip4_FormattedName = involvedPartyNamePart?.First().Value<JToken>("FormattedName").ToString() ?? " ";
                            JToken involvedPartyAddressPart = involvedParty.Value<JToken>("InvolvedPartyFormattedAddress");
                            custInvoiceContainer.ip4_FormattedPostalAddressDescription = involvedPartyAddressPart?.First().Value<JToken>("FormattedPostalAddressDescription")?.ToString() ?? " ";


                            break;
                        }

                    default:
                        break;
                }

                i += 1;
            }


            //Cash Discount Term
            JToken cashDiscountTerm = invoiceValue.Value<JToken>("CashDiscountTerms");

            custInvoiceContainer.cdt_ObjectID = "";
            custInvoiceContainer.cdt_ParentObjectID = "";
            custInvoiceContainer.cdt_PaymentTermsCode = "";
            custInvoiceContainer.cdt_PaymentTermsCodeText = "Immediately";
            custInvoiceContainer.cdt_FullPaymentEndDate = DateTime.MinValue;
            custInvoiceContainer.cdt_PaymentBaselineDate = DateTime.MinValue; ;

            if (cashDiscountTerm.Count() > 1)
            {
                custInvoiceContainer.cdt_ObjectID = cashDiscountTerm.Value<JToken>("ObjectID")?.ToString() ?? " ";
                custInvoiceContainer.cdt_ParentObjectID = cashDiscountTerm.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                custInvoiceContainer.cdt_PaymentTermsCode = cashDiscountTerm.Value<JToken>("PaymentTermsCode")?.ToString() ?? " ";
                custInvoiceContainer.cdt_PaymentTermsCodeText =
                    string.IsNullOrEmpty(cashDiscountTerm.Value<JToken>("PaymentTermsCodeText")?.ToString())
                            ? "Immediately"
                            : cashDiscountTerm.Value<JToken>("PaymentTermsCodeText")?.ToString();
                custInvoiceContainer.cdt_FullPaymentEndDate = cashDiscountTerm.Value<DateTime?>("FullPaymentEndDate") ?? DateTime.MinValue;
                custInvoiceContainer.cdt_PaymentBaselineDate = cashDiscountTerm.Value<DateTime?>("PaymentBaselineDate") ?? DateTime.MinValue;
            }


            //Price and Tax Calculation
            JToken priceAndTaxCalc = invoiceValue.Value<JToken>("PriceAndTaxCalculation");
            custInvoiceContainer.patc_ObjectID = "";
            custInvoiceContainer.patc_ParentObjectID = "";

            custInvoiceContainer.patc_CurrencyCode = "";
            custInvoiceContainer.patc_CurrencyCodeText = "";

            custInvoiceContainer.patc_PricingProcedureCode = "";
            custInvoiceContainer.patc_PricingProcedureCodeText = "";

            if (priceAndTaxCalc.Count() > 1)
            {
                custInvoiceContainer.patc_ObjectID = priceAndTaxCalc.Value<JToken>("ObjectID")?.ToString() ?? " ";
                custInvoiceContainer.patc_ParentObjectID = priceAndTaxCalc.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                custInvoiceContainer.patc_CurrencyCode = priceAndTaxCalc.Value<JToken>("CurrencyCode")?.ToString() ?? " ";
                custInvoiceContainer.patc_CurrencyCodeText = priceAndTaxCalc.Value<JToken>("CurrencyCodeText")?.ToString() ?? " ";
                custInvoiceContainer.patc_PricingProcedureCode = priceAndTaxCalc.Value<JToken>("PricingProcedureCode")?.ToString() ?? " ";
                custInvoiceContainer.patc_PricingProcedureCodeText = priceAndTaxCalc.Value<JToken>("PricingProcedureCodeText")?.ToString() ?? " ";
            }

            //Bill From Party
            JToken billFromParty = invoiceValue.Value<JToken>("BillFromParty");

            custInvoiceContainer.bfp_ObjectID = billFromParty.Value<JToken>("ObjectID")?.ToString() ?? " "; ;
            custInvoiceContainer.bfp_ParentObjectID = billFromParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            custInvoiceContainer.bfp_PartyTypeCode = billFromParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
            custInvoiceContainer.bfp_PartyTypeCodeText = billFromParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
            custInvoiceContainer.bfp_PartyID = billFromParty.Value<JToken>("PartyID")?.ToString() ?? " ";
            custInvoiceContainer.bfp_PartyUUID = billFromParty.Value<JToken>("PartyUUID")?.ToString() ?? " ";
            custInvoiceContainer.bfp_RoleCategoryCode = billFromParty.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
            custInvoiceContainer.bfp_RoleCategoryCodeText = billFromParty.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
            custInvoiceContainer.bfp_RoleCode = billFromParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
            custInvoiceContainer.bfp_RoleCodeText = billFromParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
            custInvoiceContainer.bfp_AddressHostTypeCode = billFromParty.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
            custInvoiceContainer.bfp_AddressHostTypeCodeText = billFromParty.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";
            custInvoiceContainer.bfp_AddressHostUUID = billFromParty.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";


            //Bill To Party
            JToken billToParty = invoiceValue.Value<JToken>("BillToParty");

            custInvoiceContainer.btp_ObjectID = billToParty.Value<JToken>("ObjectID")?.ToString() ?? " ";
            custInvoiceContainer.btp_ParentObjectID = billToParty.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            custInvoiceContainer.btp_PartyUUID = billToParty.Value<JToken>("PartyUUID")?.ToString() ?? " ";
            custInvoiceContainer.btp_RoleCategoryCode = billToParty.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
            custInvoiceContainer.btp_RoleCategoryCodeText = billToParty.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";
            custInvoiceContainer.btp_RoleCode = billToParty.Value<JToken>("RoleCode")?.ToString() ?? " ";
            custInvoiceContainer.btp_RoleCodeText = billToParty.Value<JToken>("RoleCodeText")?.ToString() ?? " ";
            custInvoiceContainer.btp_PartyTypeCode = billToParty.Value<JToken>("PartyTypeCode")?.ToString() ?? " ";
            custInvoiceContainer.btp_PartyTypeCodeText = billToParty.Value<JToken>("PartyTypeCodeText")?.ToString() ?? " ";
            custInvoiceContainer.btp_PartyID = billToParty.Value<JToken>("PartyID")?.ToString() ?? " ";
            custInvoiceContainer.btp_AddressHostUUID = billToParty.Value<JToken>("AddressHostUUID")?.ToString() ?? " ";
            custInvoiceContainer.btp_AddressHostTypeCode = billToParty.Value<JToken>("AddressHostTypeCode")?.ToString() ?? " ";
            custInvoiceContainer.btp_AddressHostTypeCodeText = billToParty.Value<JToken>("AddressHostTypeCodeText")?.ToString() ?? " ";


            // Text Content
            JToken textContentsInvoice = invoiceValue.Value<JToken>("TextContent");

            custInvoiceContainer.text_ObjectID = "";
            custInvoiceContainer.text_ParentObjectID = "";
            custInvoiceContainer.text_TypeCode = "";
            custInvoiceContainer.text_TypeCodeText = "";
            custInvoiceContainer.text_Content = "";

            //JObject custInformationText = (JObject)  (textContentsInvoice as JArray).SingleOrDefault(c => c.Value<JToken>("TypeCode").ToString().Equals("10024"));
            foreach (JObject textContent in textContentsInvoice)
            {
                if ((textContent.Value<JToken>("TypeCode")?.ToString() ?? " ") == "10024")
                {
                    custInvoiceContainer.text_ObjectID = textContent.Value<JToken>("ObjectID")?.ToString() ?? " ";
                    custInvoiceContainer.text_ParentObjectID = textContent.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                    custInvoiceContainer.text_TypeCode = textContent.Value<JToken>("TypeCode")?.ToString() ?? " ";
                    custInvoiceContainer.text_TypeCodeText = textContent.Value<JToken>("TypeCodeText")?.ToString() ?? " ";
                    custInvoiceContainer.text_Content = textContent.Value<JToken>("Text")?.ToString() ?? " "; ;


                }

            }

            bool isAddition = context.CustInvoice.Any<CustInvoice>(ci => ci.InvID != custInvoiceContainer.InvID);
            

            if (isAddition)
            {
                string currUrlExchangeRate = string.Format(urlExchangeRate, custInvoiceContainer.InvID);
                (decimal exchangeRate, DateTime exchangeDate) sapExchangeRate = FetchInvoiceExchangeInfo(client, currUrlExchangeRate, retry);
                custInvoiceContainer.exchangeRate = sapExchangeRate.exchangeRate;
                custInvoiceContainer.exchangeDate = sapExchangeRate.exchangeDate;
            }
            else 
            {
                bool isUpdate = context.CustInvoice.Any<CustInvoice>(ci => ci.InvID == custInvoiceContainer.InvID && ci.LastChangeDateTime != custInvoiceContainer.LastChangeDateTime);
                if (isUpdate)
                {
                    string currUrlExchangeRate = string.Format(urlExchangeRate, custInvoiceContainer.InvID);
                    (decimal exchangeRate, DateTime exchangeDate) sapExchangeRate = FetchInvoiceExchangeInfo(client, currUrlExchangeRate, retry);
                    custInvoiceContainer.exchangeRate = sapExchangeRate.exchangeRate;
                    custInvoiceContainer.exchangeDate = sapExchangeRate.exchangeDate;

                }
                else {
                    CustInvoice existingInvoice = context.CustInvoice.Single<CustInvoice>(ci => ci.InvID == custInvoiceContainer.InvID);
                    custInvoiceContainer.exchangeRate = existingInvoice.exchangeRate ?? 0m;
                    custInvoiceContainer.exchangeDate = existingInvoice.exchangeDate ?? DateTime.MinValue;
                }


            }


            // Invoice Item
            JToken itemsJson = invoiceValue.Value<JToken>("Item");
            foreach (JObject itemEntry in itemsJson)
            {
                custInvoiceItemsContainer.Add(ParseInvoiceItemEntry(invoiceID: custInvoiceContainer.InvID, itemEntry));
            }

            // Fixing ItemNote
            // Not Efecient -> Dont take into account whether
            //                 Invoice is Add or Update
            bool isItemTextExist = custInvoiceItemsContainer.Any<CustInvoiceItem>(cii => !string.IsNullOrEmpty(cii.ItemText_Content));
            custInvoiceItemsContainer = isItemTextExist
                                      ? custInvoiceItemsContainer 
                                      : FixInvoiceItemText(context, client, urlSalesOrder, custInvoiceItemsContainer);



            return (custInvoiceContainer, custInvoiceItemsContainer);
        }


        /// <summary>
        /// Parses a JSON object representing a customer invoice item and converts it into a <see cref="CustInvoiceItem"/> instance.
        /// </summary>
        /// <param name="invoiceID">The ID of the invoice to associate with the item. Can be null.</param>
        /// <param name="custInvoiceItem">A <see cref="JObject"/> containing the data for the invoice item.</param>
        /// <returns>A <see cref="CustInvoiceItem"/> object populated with values from the JSON.</returns>

        public static CustInvoiceItem ParseInvoiceItemEntry(string? invoiceID, JObject custInvoiceItem)
        {

            CustInvoiceItem container = new CustInvoiceItem() { Item_InvID = invoiceID };

            // 
            container.Item_ObjectID = custInvoiceItem.Value<string?>("ObjectID") ?? default;
            container.Item_ParentObjectID = custInvoiceItem.Value<string?>("ParentObjectID") ?? default;
            container.Item_ID = custInvoiceItem.Value<string?>("ID") ?? default;

            container.Item_ProcessingTypeCode = custInvoiceItem.Value<JToken>("ProcessingTypeCode")?.ToString() ?? " ";
            container.Item_ProcessingTypeCodeText = custInvoiceItem.Value<JToken>("ProcessingTypeCodeText")?.ToString() ?? " ";

            container.Item_ProductID = custInvoiceItem.Value<JToken>("ProductID")?.ToString() ?? " ";
            container.Item_ProductTypeCode = custInvoiceItem.Value<JToken>("ProductTypeCode")?.ToString() ?? " ";
            container.Item_ProductTypeCodeText = custInvoiceItem.Value<JToken>("ProductTypeCodeText")?.ToString() ?? " ";

            container.Item_CashDiscountDeductibleIndicator = custInvoiceItem.Value<JToken>("CashDiscountDeductibleIndicator")?.ToString() ?? " ";
            container.Item_Description = custInvoiceItem.Value<JToken>("Description")?.ToString() ?? " ";

            container.Item_Quantity = (decimal?)(custInvoiceItem.Value<JToken>("Quantity") ?? 0);
            container.Item_QuantityUnitCode = custInvoiceItem.Value<JToken>("QuantityUnitCode")?.ToString() ?? " ";
            container.Item_QuantityUnitCodeText = custInvoiceItem.Value<JToken>("QuantityUnitCodeText")?.ToString() ?? " ";

            container.Item_GrossAmount = (decimal?)(custInvoiceItem.Value<JToken>("GrossAmount") ?? 0);
            container.Item_GrossAmountCurrencyCode = custInvoiceItem.Value<JToken>("GrossAmountCurrencyCode")?.ToString() ?? " ";
            container.Item_GrossAmountCurrencyCodeText = custInvoiceItem.Value<JToken>("GrossAmountCurrencyCodeText")?.ToString() ?? " ";

            container.Item_NetAmount = (decimal?)(custInvoiceItem.Value<JToken>("NetAmount") ?? 0);
            container.Item_NetAmountCurrencyCode = custInvoiceItem.Value<JToken>("NetAmountCurrencyCode")?.ToString() ?? " ";
            container.Item_NetAmountCurrencyCodeText = custInvoiceItem.Value<JToken>("NetAmountCurrencyCodeText")?.ToString() ?? " ";

            container.Item_TaxAmount = (decimal?)(custInvoiceItem.Value<JToken>("TaxAmount") ?? 0);
            container.Item_TaxAmountCurrencyCode = custInvoiceItem.Value<JToken>("TaxAmountCurrencyCode")?.ToString() ?? " ";
            container.Item_TaxAmountCurrencyCodeText = custInvoiceItem.Value<JToken>("TaxAmountCurrencyCodeText")?.ToString() ?? " ";

            container.Item_ProvisionStartDate = custInvoiceItem.Value<DateTime?>("ProvisionStartDate") ?? DateTime.MinValue;
            container.Item_ProvisionDate = custInvoiceItem.Value<DateTime?>("ProvisionDate") ?? DateTime.MinValue;

            container.Item_SalesOrganisationID = custInvoiceItem.Value<JToken>("SalesOrganisationID")?.ToString() ?? " ";
            container.Item_SalesOrganisationUUID = custInvoiceItem.Value<JToken>("SalesOrganisationUUID")?.ToString() ?? " ";

            container.Item_DistributionChannelCode = custInvoiceItem.Value<JToken>("DistributionChannelCode")?.ToString() ?? " ";
            container.Item_DistributionChannelCodeText = custInvoiceItem.Value<JToken>("DistributionChannelCodeText")?.ToString() ?? " ";

            container.Item_PartyID = custInvoiceItem.Value<JToken>("PartyID")?.ToString() ?? " ";
            container.Item_PartyUUID = custInvoiceItem.Value<JToken>("PartyUUID")?.ToString() ?? " ";

            container.Item_RoleCategoryCode = custInvoiceItem.Value<JToken>("RoleCategoryCode")?.ToString() ?? " ";
            container.Item_RoleCategoryCodeText = custInvoiceItem.Value<JToken>("RoleCategoryCodeText")?.ToString() ?? " ";

            container.Item_RoleCode = custInvoiceItem.Value<JToken>("RoleCode")?.ToString() ?? " ";
            container.Item_RoleCodeText = custInvoiceItem.Value<JToken>("RoleCodeText")?.ToString() ?? " ";

            container.Item_PartyID1 = custInvoiceItem.Value<JToken>("PartyID1")?.ToString() ?? " ";
            container.Item_PartyUUID1 = custInvoiceItem.Value<JToken>("PartyUUID1")?.ToString() ?? " ";

            container.Item_RoleCategoryCode1 = custInvoiceItem.Value<JToken>("RoleCategoryCode1")?.ToString() ?? " ";
            container.Item_RoleCategoryCode1Text = custInvoiceItem.Value<JToken>("RoleCategoryCode1Text")?.ToString() ?? " ";

            container.Item_RoleCode1 = custInvoiceItem.Value<JToken>("RoleCode1")?.ToString() ?? " ";
            container.Item_RoleCode1Text = custInvoiceItem.Value<JToken>("RoleCode1Text")?.ToString() ?? " ";

            // ItemPriceAndTaxCalculation
            JToken itemPriceAndTax = custInvoiceItem.Value<JToken>("ItemPriceAndTaxCalculation");
            container.ItemPATC_ObjectID = itemPriceAndTax.Value<JToken>("ObjectID")?.ToString() ?? " ";
            container.ItemPATC_ParentObjectID = itemPriceAndTax.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            container.ItemPATC_CountryCode = itemPriceAndTax.Value<JToken>("CountryCode")?.ToString() ?? " ";
            container.ItemPATC_CountryCodeText = itemPriceAndTax.Value<JToken>("CountryCodeText")?.ToString() ?? " ";
            container.ItemPATC_TaxJurisdictionCode = itemPriceAndTax.Value<JToken>("TaxJurisdictionCode")?.ToString() ?? " ";
            container.ItemPATC_TaxJurisdictionCodeText = itemPriceAndTax.Value<JToken>("TaxJurisdictionCodeText")?.ToString() ?? " ";
            container.ItemPATC_RegisterDateTime = itemPriceAndTax.Value<DateTime?>("RegisterDateTime") ?? DateTime.MinValue;
            container.ItemPATC_TaxationCharacteristicsCode = itemPriceAndTax.Value<JToken>("TaxationCharacteristicsCode")?.ToString() ?? " ";
            container.ItemPATC_TaxationCharacteristicsCodeText = itemPriceAndTax.Value<JToken>("TaxationCharacteristicsCodeText")?.ToString() ?? " ";
            container.ItemPATC_WTaxationCharacteristicsCode = itemPriceAndTax.Value<JToken>("WithholdingTaxationCharacteristicsCode")?.ToString() ?? " ";
            container.ItemPATC_WTaxationCharacteristicsCodeText = itemPriceAndTax.Value<JToken>("WithholdingTaxationCharacteristicsCodeText")?.ToString() ?? " ";

            JToken patcTaxDetail = itemPriceAndTax.Value<JToken>("ItemTaxDetail");
            container.ItemTAX_ObjectID = patcTaxDetail.FirstOrDefault().Value<JToken>("ObjectID")?.ToString() ?? " ";
            container.ItemTAX_ParentObjectID = patcTaxDetail.FirstOrDefault().Value<JToken>("ParentObjectID")?.ToString() ?? " ";
            container.ItemTAX_TypeCode = patcTaxDetail.FirstOrDefault().Value<JToken>("TypeCode")?.ToString() ?? " ";
            container.ItemTAX_TypeCodeText = patcTaxDetail.FirstOrDefault().Value<JToken>("TypeCodeText")?.ToString() ?? " ";
            container.ItemTAX_RateTypeCode = patcTaxDetail.FirstOrDefault().Value<JToken>("RateTypeCode")?.ToString() ?? " ";
            container.ItemTAX_RateTypeCodeText = patcTaxDetail.FirstOrDefault().Value<JToken>("RateTypeCodeText")?.ToString() ?? " ";

            JToken patcMainPrice = itemPriceAndTax.Value<JToken>("ItemMainPrice");
            container.ItemMP_ObjectID = patcMainPrice.Value<JToken>("ObjectUD")?.ToString() ?? " ";
            container.ItemMP_ParentObjectID = patcMainPrice.Value<JToken>("ParentObjectUD")?.ToString() ?? " ";
            container.ItemMP_CalculatedAmount = (decimal?)(patcMainPrice.Value<JToken>("CalculatedAmount") ?? 0);
            container.ItemMP_CurrencyCode = patcMainPrice.Value<JToken>("CurrencyCode")?.ToString() ?? " ";
            container.ItemMP_CurrencyCodeText = patcMainPrice.Value<JToken>("CurrencyCodeText")?.ToString() ?? " ";
            container.ItemMP_Amount = (decimal?)(patcMainPrice.Value<JToken>("Amount") ?? 0);
            container.ItemMP_currencyCode1 = patcMainPrice.Value<JToken>("CurrencyCode1")?.ToString() ?? " ";
            container.ItemMP_currencyCode1Text = patcMainPrice.Value<JToken>("CurrencyCodeText1")?.ToString() ?? " ";
            container.ItemMP_Quantity = (decimal?)(patcMainPrice.Value<JToken>("Quantity") ?? 0);
            container.ItemMP_unitCode = patcMainPrice.Value<JToken>("unitCode")?.ToString() ?? " ";
            container.ItemMP_unitCodeText = patcMainPrice.Value<JToken>("unitCodeText")?.ToString() ?? " ";
            container.ItemMP_EffectiveIndicator = patcMainPrice.Value<JToken>("EffectiveIndicator")?.ToString() ?? " ";
            container.ItemMP_InactivityReasonCode = patcMainPrice.Value<JToken>("InactivityReasonCode")?.ToString() ?? " ";
            container.ItemMP_InactivityReasonCodeText = patcMainPrice.Value<JToken>("InactivityReasonCodeText")?.ToString() ?? " ";
            container.ItemMP_ManuallyChangedIndicator = patcMainPrice.Value<JToken>("ManuallyChangedIndicator")?.ToString() ?? " ";
            container.ItemMP_BaseDecimalValue = (decimal?)(patcMainPrice.Value<JToken>("BaseDecimalValue") ?? 0);
            container.ItemMP_BaseMeasureUnitCode = patcMainPrice.Value<JToken>("BaseMeasureUnitCode")?.ToString() ?? " ";
            container.ItemMP_BaseMeasureUnitCodeText = patcMainPrice.Value<JToken>("BaseMeasureUnitCodeText")?.ToString() ?? " ";
            container.ItemMP_DecimalValue = (decimal?)(patcMainPrice.Value<JToken>("DecimalValue") ?? 0);
            container.ItemMP_TypeCode = patcMainPrice.Value<JToken>("TypeCode")?.ToString() ?? " ";
            container.ItemMP_TypeCodeText = patcMainPrice.Value<JToken>("TypeCode")?.ToString() ?? " ";

            // Item BTDR Array
            JToken btdRefences = custInvoiceItem.Value<JToken>("ItemBusinessTransactionDocumentReference");
            foreach (JObject btdrEntry in btdRefences)
            {
                // TypeCode
                string btdrTypeCode = (btdrEntry.Value<JToken>("TypeCode")?.ToString() ?? " ");
                if (btdrTypeCode.Equals("114"))
                {
                    container.ItemBTDR_SalesOrderID = btdrEntry.Value<JToken>("ID")?.ToString() ?? " ";
                }
                else if (btdrTypeCode.Equals("73"))
                {
                    container.ItemBTDR_DeliveryNoteID = btdrEntry.Value<JToken>("ID")?.ToString() ?? " ";
                }
                else
                {
                    container.ItemBTDR_ID = btdrEntry.Value<JToken>("ID")?.ToString() ?? " ";
                }
            }

            JToken itemTextContents = custInvoiceItem.Value<JToken>("ItemText");

            foreach (JObject itemText in itemTextContents)
            {
                if ((itemText.Value<JToken>("TypeCode")?.ToString() ?? " ").Equals("10024"))
                {

                    container.ItemText_ObjectID = itemText.Value<JToken>("ObjectID")?.ToString() ?? " ";
                    container.ItemText_ParentObjectID = itemText.Value<JToken>("ParentObjectID")?.ToString() ?? " ";
                    container.ItemText_Content = itemText.Value<JToken>("Text")?.ToString() ?? "";
                    container.ItemText_LanguageCode = itemText.Value<JToken>("LanguageCode")?.ToString() ?? " ";
                    container.ItemText_LanguageCodeText = itemText.Value<JToken>("LanguageCodeText")?.ToString() ?? " ";

                    container.ItemText_TypeCode = itemText.Value<JToken>("TypeCode")?.ToString() ?? " ";
                    container.ItemText_TypeCodeText = itemText.Value<JToken>("TypeCodeText")?.ToString() ?? " ";

                    container.ItemText_AuthorUUID = itemText.Value<JToken>("AuthorUUID")?.ToString() ?? " ";
                    container.ItemText_AuthorName = itemText.Value<JToken>("AuthorName")?.ToString() ?? " ";

                    container.ItemText_CreatedOn = (DateTime?)itemText.Value<DateTime?>("CreatedOn") ?? DateTime.MinValue;
                    container.ItemText_CreatedBy = itemText.Value<JToken>("CreatedBy")?.ToString() ?? " ";

                    container.ItemText_LastUpdatedBy = itemText.Value<JToken>("LastUpdatedBy")?.ToString() ?? " ";
                    container.ItemText_FormattedText = itemText.Value<JToken>("FormattedText")?.ToString() ?? " ";

                }
            }


            return container;
        }

        /// <summary>
        /// Updates the text fields of a list of <c>CustInvoiceItem</c> objects by retrieving and applying 
        /// additional sales order information from an external OData API.
        /// </summary>
        /// <param name="context">The database context used for logging or auxiliary data retrieval.</param>
        /// <param name="client">An <c>HttpClient</c> instance with authentication headers configured for API access.</param>
        /// <param name="urlSalesOrder">The API URL used to fetch sales order data relevant to invoice items.</param>
        /// <param name="custInvoiceItems">The list of <c>CustInvoiceItem</c> objects to be updated.</param>
        /// <returns>A list of <c>CustInvoiceItem</c> objects with updated text fields based on the fetched sales order data.</returns>
        public static List<CustInvoiceItem> FixInvoiceItemText(
            ReportContext context, 
            HttpClient client, 
            string urlSalesOrder, 
            List<CustInvoiceItem> custInvoiceItems)
        {

            string invoiceID = custInvoiceItems.FirstOrDefault()?.Item_InvID ?? "";

            // Container Try to get it from DB first
            List<(string SalesOrderNumber, string ItemTextNote)> ItemNoteBySO = new List<(string SalesOrderNumber, string ItemTextNote)>();
            ItemNoteBySO = context.CustInvoiceItem.Where(cii => cii.Item_InvID == invoiceID && cii.Item_ID == "10").ToList()
                //.DistinctBy(cii => cii.ItemBTDR_SalesOrderID)
                .Select<CustInvoiceItem, (string SalesOrderNumber, string ItemTextNote)>
                (cii => { return (SalesOrderNumber:cii.ItemBTDR_SalesOrderID, ItemTextNote:cii.ItemText_Content); }).ToList();


            // Fetching Data
            foreach (CustInvoiceItem invoiceItem in custInvoiceItems)
            {
                string? currSalesOrderNumber = invoiceItem.ItemBTDR_SalesOrderID;
                if (!string.IsNullOrEmpty(currSalesOrderNumber) && !ItemNoteBySO.Any(nt => string.Equals(nt.SalesOrderNumber, currSalesOrderNumber)))
                {
                    string currUrlSalesOrder = string.Format(urlSalesOrder, currSalesOrderNumber);
                    (string? ItemText_Content, string? ItemText_TypeCode) itemNote = FetchInvoiceItemNote(client, currUrlSalesOrder);
                    if (!string.IsNullOrEmpty(itemNote.ItemText_Content))
                    {
                        ItemNoteBySO.Add((SalesOrderNumber: currSalesOrderNumber, ItemTextNote: itemNote.ItemText_Content));
                    }
                }
            }


            // Apply data to each item
            foreach (CustInvoiceItem invoiceItem in custInvoiceItems)
            {
                invoiceItem.ItemText_Content = ItemNoteBySO
                    .SingleOrDefault<(string SalesOrderNumber,
                                      string ItemTextNote)>
                                      (tn => string.Equals(invoiceItem.ItemBTDR_SalesOrderID, tn.SalesOrderNumber)).ItemTextNote ?? "";
            }

            return custInvoiceItems;
        }

        /// <summary>
        /// Fetches the exchange rate and corresponding date from an external service.
        /// </summary>
        /// <param name="client">An <c>HttpClient</c> instance with the required authentication headers set.</param>
        /// <param name="urlExchangeRate">The API URL used to retrieve the exchange rate data.</param>
        /// <param name="retry">The number of retry attempts in case of resultProcessInvoiceItem failed request (default is 3).</param>
        /// <returns>
        /// A tuple containing the exchange rate as resultProcessInvoiceItem <c>decimal</c> and the corresponding exchange date as resultProcessInvoiceItem <c>DateTime</c>.
        /// </returns>
        public static (decimal exchangeRate, DateTime exchangeDate) FetchInvoiceExchangeInfo(HttpClient client, string urlExchangeRate, int retry = 3)
        {
            //  Take urlExchangeRate --> Format(urlExchangeRate, InvoiceID)
            //  url Already formated
            (decimal exchangeRate, DateTime exchangeDate) resultExchangeInfo = (exchangeRate: 0m, DateTime.MinValue);
            JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(client, urlExchangeRate, retry);


            if (resultsArray.Count > 0)
            {
                resultExchangeInfo.exchangeRate = (Decimal)(resultsArray[0].Value<decimal?>("Rate") ?? 0m);
                resultExchangeInfo.exchangeDate = (DateTime)(resultsArray[0].Value<DateTime?>("CurrencyConversionDate") ?? DateTime.MinValue);
            }

            return resultExchangeInfo;
        }


        /// <summary>
        /// Fetches item-level note details from resultProcessInvoiceItem sales order invoice via an external service.
        /// </summary>
        /// <param name="client">An <c>HttpClient</c> instance with the required authentication headers set.</param>
        /// <param name="urlSalesOrder">The API URL used to retrieve the invoice item note data.</param>
        /// <param name="retry">The number of retry attempts in case of resultProcessInvoiceItem failed request (default is 3).</param>
        /// <returns>
        /// A tuple containing invoice item note fields such as content, language, type, author, and timestamps.
        /// </returns>
        public static (string? ItemText_Content, string? ItemText_TypeCode)
            FetchInvoiceItemNote(HttpClient client, string urlSalesOrder, int retry = 3)
        {

            // Customer Information
            string typeCodeTargets = "10024";

            (string? ItemText_Content, string? ItemText_TypeCode
            ) result = (
                ItemText_Content: null,
                ItemText_TypeCode: null
            );

            // jsonSalesOrderArray is resultProcessInvoiceItem JArray
            Func<JArray, List<(string? ItemText_Content, string? ItemText_TypeCode)>>
                    FlattenSalesOrderItemText = (jsonSalesOrderArray) => {
                        List<(string? ItemText_Content, string? ItemText_TypeCode)> result = new List<(string? ItemText_Content, string? ItemText_TypeCode)>();

                        foreach (JObject soEntry in jsonSalesOrderArray)
                        {
                            foreach (JArray items in (soEntry.Value<JArray?>("Items") ?? new JArray()))
                            {
                                foreach (JArray itemTexts in (items.Value<JArray?>("ItemText") ?? new JArray()))
                                {
                                    string? typeCode = itemTexts.Value<string?>("TypeCode");
                                    if (!string.IsNullOrEmpty(typeCode) && (typeCode?.Equals(typeCodeTargets) ?? false))
                                    {
                                        result.Add((ItemText_Content: itemTexts.Value<string?>("Text"),
                                                    ItemText_TypeCode: typeCode));
                                    }
                                }
                            }

                        }

                        return result;
                    };


            JArray resultsArray = GenericSyncUtility.FetchSAPDataJArray(client, urlSalesOrder, retry);
            result = FlattenSalesOrderItemText(resultsArray).
                        FirstOrDefault(item => typeCodeTargets.Equals(item.ItemText_TypeCode));
            return result;
        }

        /// <summary>
        /// Synchronizes a list of customer invoices and their associated items with the database.
        /// </summary>
        /// <param name="context">The database context used for performing the sync operation.</param>
        /// <param name="invoiceContainer">
        /// A reference to a list of tuples, each containing a <see cref="CustInvoice"/> and a corresponding list of <see cref="CustInvoiceItem"/> objects.
        /// This list will be used to insert or update records in the database.
        /// </param>
        /// <returns>A status message indicating the result of the synchronization process.</returns>

        public static string SyncInvoiceToDatabase(ReportContext context, ref List<(CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems)> invoiceContainer)
        {
            // Counter
            int updateCounter = 0;
            int additionCounter = 0;


            foreach ((CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems) currentInvoiceEntry in invoiceContainer)
            {
                bool isUpdate = context.CustInvoice.Any<CustInvoice>(ci => string.Equals(ci.InvID, currentInvoiceEntry.custInvoice.InvID));
                bool isUpToDate = isUpdate && context.CustInvoice.Any<CustInvoice>(ci => string.Equals(ci.InvID, currentInvoiceEntry.custInvoice.InvID)
                                                    && (ci.LastChangeDateTime == currentInvoiceEntry.custInvoice.LastChangeDateTime));


                // is Needed to be updated
                // is NOT uptodate in Local db
                if (isUpdate && !isUpToDate)
                {
                    CustInvoice existingEntry = context.CustInvoice.SingleOrDefault<CustInvoice>(ci => ci.InvID == currentInvoiceEntry.custInvoice.InvID);
                    currentInvoiceEntry.custInvoice.ID = existingEntry.ID;

                    context.Entry<CustInvoice>(existingEntry).CurrentValues.SetValues(currentInvoiceEntry.custInvoice);



                    foreach (CustInvoiceItem invoiceItemEntry in currentInvoiceEntry.custInvoiceItems)
                    {
                        CustInvoiceItem existingItemEntry = context.CustInvoiceItem
                                .SingleOrDefault<CustInvoiceItem>(ci => ci.Item_InvID == invoiceItemEntry.Item_InvID
                                                                     && ci.Item_ObjectID == invoiceItemEntry.Item_ObjectID);
                        invoiceItemEntry.ID = existingItemEntry.ID;

                        context.Entry<CustInvoiceItem>(existingItemEntry).CurrentValues.SetValues(invoiceItemEntry);

                    }
                    updateCounter++;

                }

                // is Needed to be updated
                // is uptodate
                else if (isUpdate && isUpToDate) {
                    CustInvoice existingEntry = context.CustInvoice.SingleOrDefault<CustInvoice>(ci => ci.InvID == currentInvoiceEntry.custInvoice.InvID);
                    currentInvoiceEntry.custInvoice.ID = existingEntry.ID;
                    foreach (CustInvoiceItem invoiceItemEntry in currentInvoiceEntry.custInvoiceItems)
                    {
                        CustInvoiceItem existingItemEntry = context.CustInvoiceItem
                                .SingleOrDefault<CustInvoiceItem>(ci => ci.Item_InvID == invoiceItemEntry.Item_InvID
                                                                     && ci.Item_ObjectID == invoiceItemEntry.Item_ObjectID);
                        invoiceItemEntry.ID = existingItemEntry.ID;
                    }
                }
                // is Needed to be added to db
                else if (!isUpdate)
                {
                    context.CustInvoice.Add(currentInvoiceEntry.custInvoice);
                    foreach (CustInvoiceItem invoiceItemEntry in currentInvoiceEntry.custInvoiceItems)
                    {
                        context.CustInvoiceItem.Add(invoiceItemEntry);
                    }
                    additionCounter++;
                }


            }


            int rowCount = context.SaveChanges();
            string result = additionCounter != 0 ? $"{additionCounter} Customer Invoice(s) Data Added.\n" : "No Customer Invoice(s) Data Added.\n";
            result = updateCounter != 0 ? $"{result}{updateCounter} Customer Invoice(s) Data Updated." : $"{result}No Customer Invoice(s) Data Updated.";
            return result;
        }

        /// <summary>
        /// Processes raw customer invoice data and synchronizes it with the database, transforming it into a structured format.
        /// </summary>
        /// <param name="context">The database context used for synchronization and processing operations.</param>
        /// <param name="rawInvoiceContainer">
        /// A list of tuples containing raw <see cref="CustInvoice"/> objects and their associated <see cref="CustInvoiceItem"/> entries to be synced.
        /// </param>
        /// <returns>
        /// A list of tuples containing processed <see cref="P_CustInvoice"/> objects and their corresponding lists of <see cref="P_CustInvoiceItem"/> entries,
        /// representing the finalized state after syncing and processing.
        /// </returns>

        public static List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)> 
            SyncAndProcessRawInvoice(ReportContext context, List<(CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems)> rawInvoiceContainer) {

            List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)> 
                processedInvoiceContainer = new List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)>();

            foreach ((CustInvoice custInvoice, List<CustInvoiceItem> custInvoiceItems) rawEntry in rawInvoiceContainer) {

                // TESTING IS NEEDED TO BE CHECKED?
                //bool isUpdate = context.CustInvoice.Any<CustInvoice>(ci => string.Equals(ci.InvID, rawEntry.custInvoice.InvID));
                //bool isUpToDate = isUpdate && context.CustInvoice.Any<CustInvoice>(ci => string.Equals(ci.InvID, rawEntry.custInvoice.InvID)
                //                                    && (ci.LastChangeDateTime == rawEntry.custInvoice.LastChangeDateTime));
                //// is Needed to be updated
                //// is NOT uptodate in Local db
                //if (isUpdate && !isUpToDate) { }
                //// is Needed to be updated
                //// is uptodate
                //else if (isUpdate && isUpToDate) { }
                //// is Needed to be added to db
                //else if (!isUpdate) { }

                CustInvoice rawInvoiceEntry = rawEntry.custInvoice;
                List<P_CustInvoiceItem> processInvoiceItemContainer = new List<P_CustInvoiceItem>();

                foreach (CustInvoiceItem rawInvoiceItem in rawEntry.custInvoiceItems) {
                    Task<int> processInvoiceItem = DataProcessing.processCustInvoiceItemV3(context, rawInvoiceItem, rawInvoiceEntry.LastChangeDateTime);
                    processInvoiceItem.Wait();
                    context.SaveChanges();

                    Console.WriteLine($"Current Item is : {rawInvoiceEntry.InvID} - {rawInvoiceItem.Item_ID}");
                    P_CustInvoiceItem resultProcessInvoiceItem = context.P_InvoiceItemContext
                        //.Where<P_CustInvoiceItem>(pic => pic.InvoiceID.Equals(rawInvoiceEntry.InvID))
                        .Single<P_CustInvoiceItem>(pic => pic.InvoiceID.Equals(rawInvoiceItem.Item_InvID) 
                                                       && pic.ItemID.Equals(rawInvoiceItem.Item_ID));
                    processInvoiceItemContainer.Add(resultProcessInvoiceItem);
                }

                Task<int> processInvoice = DataProcessing.processCustInvoiceV3(context, rawInvoiceEntry);
                processInvoice.Wait();
                context.SaveChanges();

                P_CustInvoice resultProcessInvoice = context.P_InvoiceContext.Single<P_CustInvoice>(p => p.InvoiceID == rawInvoiceEntry.InvID);
                processedInvoiceContainer.Add((PInvoice: resultProcessInvoice, PInvoiceItems: processInvoiceItemContainer));
            }

            return new List<(P_CustInvoice PInvoice, List<P_CustInvoiceItem> PInvoiceItems)>();
        }


        public static void DebugInvoice(string debugString, bool isDebug = false) {
            if (isDebug) {
                Console.WriteLine(debugString);            
            }
        }

    }
}

