using DocumentFormat.OpenXml.Presentation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Report.Miscs
{
    public class Parameters
    {
        public IDictionary<string, string> uriAPI;
        public IDictionary<string, string> securityAPI;
        public IDictionary<string, string> securityWorkcenter;
        public IDictionary<string, string> tableName;
		
        public string Credential {get{
            return this.securityWorkcenter["Username"] + ':' + this.securityWorkcenter["Password"];
        }}


        public string workcenterURI;
        public string customWorkcenterURI;

        public string workcenterBaseURI;

        private void PopulateCredentialsFromFile(string filePath = "Credential.txt")
        {
            try
            {
                if (File.Exists(filePath))
                {
                    string[] lines = File.ReadAllLines(filePath);

                    foreach (string line in lines)
                    {
                        if (line.StartsWith("Username :"))
                        {
                            securityWorkcenter["Username"] = line.Replace("Username :", "").Trim();
                        }
                        else if (line.StartsWith("Password :"))
                        {
                            securityWorkcenter["Password"] = line.Replace("Password :", "").Trim();
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"File not found: {filePath}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading credentials file: " + ex.Message);
                // Handle exceptions appropriately, e.g., log the error
            }
        }
        public Parameters()
        {
            //workcenterURI = "https://my359301.sapbydesign.com/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my359301.sapbydesign.com/sap/byd/odata/cust/v1/";

            workcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            customWorkcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";
            workcenterBaseURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/";


            //workcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";

            //workcenterURI = "https://my432668.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my432668.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";

            uriAPI = new Dictionary<string, string>();

            //uriAPI["SupplierInvoice"] = workcenterURI + "SrmivB03.svc/SrmivB03?$format=json";
            //uriAPI["SupplierInvoiceItem"] = customWorkcenterURI + "khsupplierinvoice/ItemCollection?$format=json&$expand=ItemTaxCalculation";
            uriAPI["SupplierInvoiceItem"] = customWorkcenterURI + "khsupplierinvoice/SupplierInvoiceCollection?$format=json&$expand=ExternalReference,SellerParty,SellerParty/SellerPartyName,SellerParty/SellerPartyAddress,Item";
            uriAPI["SupplierMaster"] = customWorkcenterURI + "khsupplier/SupplierCollection?$format=json&$expand=TaxNumber";
            uriAPI["CustomerMaster"] = customWorkcenterURI + "khcustomer/CustomerCollection?$format=json";
            uriAPI["CustomerInvoice"] = customWorkcenterURI + "khcustomerinvoice/CustomerInvoiceCollection?$format=json&$expand=BuyerParty,BuyerParty/BuyerPartyName,BuyerParty/BuyerPartyFormattedAddress,CustomerInvoiceTextContent,Item";
            uriAPI["CustomerInvoiceNew"] = customWorkcenterURI + "khcustomerinvoice/CustomerInvoiceCollection?$format=json";
            //uriAPI["PostNoFakturOut"] = customWorkcenterURI + "khcustomerinvoice/TextCollectionCollection";   
            uriAPI["SegmentAddress"] = customWorkcenterURI + "khbusinesspartner/PostalAddressCollection?$expand=&$format=json";
            uriAPI["JournalEntryItem"] = customWorkcenterURI + "khjournalentry/ItemCollection?$format=json";
            uriAPI["JournalEntrySales"] = customWorkcenterURI + "khjournalentry/JournalEntryCollection?$format=json";
            uriAPI["EmailCustomer"] = customWorkcenterURI + "khcustomer/EmailCollection?$format=json";
            uriAPI["DeliveryNote"] = customWorkcenterURI + "khoutbondlogistic/OutboundDeliveryCollection?$format=json";
            uriAPI["ExchangeRate"] = customWorkcenterURI + "khjournalentry/JournalEntryCollection?$format=json&$select=FormattedID,Rate,CurrencyConversionDate&$filter=SetOfBooksID eq 'USD' and TypeCode eq '00025' and FormattedID eq '{0}'";
			
            uriAPI["Inspection"] = customWorkcenterURI + "khinspection/MaterialInspectionCollection?$format=json";
            uriAPI["ProfitnLoss"] = customWorkcenterURI + "khprofitandlost/AccountingDocumentCollection?$format=json";
            uriAPI["ProfitnLossItem"] = customWorkcenterURI + "khprofitandlost/ItemCollection?$format=json";
            uriAPI["OutwardBank"] = customWorkcenterURI + "khtestchild/PaymentOrderCollection?$format=json";
            //uriAPI["OutwardBankExpand"] = "&$expand=Item,AccountingDocument,BusinessPartner,BusinessPartner/Common,BankDetails,HouseBankAccount,AccountingDocument/AccountingDocumentItem,AccountingDocument/AccountingDocumentItem/OverheadCostLedgerAccountItem,AccountingDocument/AccountingDocumentItem/CashLedgerAccountItem"
            //                              + "&$filter=AccountingTransactionDate ge datetime'{1}' and AccountingTransactionDate le datetime'{2}' and PropertyMovementDirectionCode eq '1' and PaymentProcedureCode eq '1' and PaymentExecutionStatusCode eq '6' and LifeCycleStatusCode eq '3' and TypeCode eq '82'"
            //                              + "&$top=100&$skip={0}";
            uriAPI["OutwardBankExpand"] = "&$expand=Item,AccountingDocument,BusinessPartner,BusinessPartner/Common,BankDetails,HouseBankAccount,AccountingDocument/AccountingDocumentItem,AccountingDocument/AccountingDocumentItem/OverheadCostLedgerAccountItem,AccountingDocument/AccountingDocumentItem/CashLedgerAccountItem"
                                          + "&$filter=AccountingTransactionDate ge datetime'{1}' and AccountingTransactionDate le datetime'{2}' and PropertyMovementDirectionCode eq '1' and PaymentProcedureCode eq '1' and TypeCode eq '82'"
                                          + "&$top=100&$skip={0}";
            uriAPI["GoodsAndService"] = customWorkcenterURI + "khgoodsandservice/GoodsAndServiceAcknowledgementCollection?$format=json&$select=ID,Date&$filter=ID eq {0}";
            uriAPI["NewSupplierInvoice"] = customWorkcenterURI + "khsupplierinvoice/SupplierInvoiceCollection?" +
                "$format=json&$expand=PurchaseOrderReference,ConfirmedInboundDeliveryReference,ExternalReference,GoodsAndServiceAcknowledgementReference&" +
                "$filter=TypeCode eq '004' and LifeCycleStatusCode eq '12' and ID eq '{0}'&" +
                "$select=TransactionDate,PurchaseOrderReference/ID,GoodsAndServiceAcknowledgementReference/ID,ConfirmedInboundDeliveryReference/ID,ConfirmedInboundDeliveryReference/TypeCode,ConfirmedInboundDeliveryReference/TypeCodeText,InvoiceDescription";

            uriAPI["NewPurchaseOrder"] = customWorkcenterURI + "khpurchaseorder/PurchaseOrderCollection?$format=json&$expand=PR_Reference,Document_Reference" +
                                        "&$filter=ID eq '{0}'" +
                                        "&$select=ID,OrderedDateTime,Document_Reference/ID,Document_Reference/TypeCode,Document_Reference/TypeCodeText";
            uriAPI["NewPurchaseRequest"] = customWorkcenterURI + "khpurchaserequest/PurchaseRequestCollection?$format=json&$filter=ID eq '{0}'" +
                                        "&$expand=Item&$select=ID,Item/Description,Item/CreationDateTime";
            uriAPI["NewCostCenterMaster"] = customWorkcenterURI + "khtester/CostCentreCollection?$format=json";
            uriAPI["NewGoodsAndService"] = customWorkcenterURI + "khgoodsandservice/GoodsAndServiceAcknowledgementCollection?$format=json&$filter=ID eq '{0}'&$select=ID,TransactionDate";
            uriAPI["NewConfirmedInboundDeliv"] = customWorkcenterURI + "khconfirmeddelivnote/ConfirmedInboundDeliveryCollection?$format=json" +
                                        "&$filter=ID eq '{0}'&$expand=Date&$select=ID,Date";

            // Static Strictly for Single Purpose
            // Accepting only few parameter
            uriAPI["ItemTextFromSalesOrder"] = customWorkcenterURI + "khsalesorder/SalesOrderCollection?$format=json&$expand=Item,Item/ItemText&$select=ID,Item/ItemText/Text,Item/ItemText/TypeCode&$filter=ID eq '{0}'";

            // Report API
            uriAPI["BalanceSheetReportURI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    +"RPFINGLAU04_Q0001QueryResults"
                                    +"?$format=json"
                                    +"&$select=TCLOSESTEP,CFISCPER,CGLACCT,KCAMOUNT_CURRCOMP,RCAMOUNT_CURRCOMP,TGLACCEXT,TGLACCT"
                                    +"&$filter=PARA_FISCPER eq {0} and PARA_FISCYEAR eq {1} and PARA_REP_STRUCTURE  eq 'ZI01'"
                                    // Balshtype -> 2 : current month movement
                                    //              1 : cummulative
                                    //+" and PARA_BALSHTYPE eq '1'"
                                    +"&$top=50&$skip={2}";


            uriAPI["PNLReportURI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    +"RPFINGLAU04_Q0001QueryResults"
                                    +"?$format=json"
                                    +"&$select=TCLOSESTEP,CFISCPER,CGLACCT,KCAMOUNT_CURRCOMP,RCAMOUNT_CURRCOMP,TGLACCEXT,TGLACCT"
                                    +"&$filter=PARA_FISCPER eq {0} and PARA_FISCYEAR eq {1} and PARA_REP_STRUCTURE eq 'ZI02' "
                                    + "and (startswith(CGLACCT,'4') or startswith(CGLACCT,'3'))"
                                    +"&$top=50&$skip={2}";

            uriAPI["PNLReportAdminURI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    + "RPFINGLAU02_Q0001QueryResults"
                                    + "?$format=json"
                                    + "&$select=CGLACCT,TGLACCT,FCDEBIT_CURRCOMP,FCCREDIT_CURRCOMP,"
                                    + "RCCREDIT_CURRCOMP,KCBALANCE_CURRCOMP,TCOST_CTR_UUID,"
                                    + "CCOST_CTR_UUID,CPROFITCTR_UUID,C1COST_CTR_UUIDsPROFITCTR,TCLOSESTEP,UCBALANCE_CURRCOMP"
                                    + "&$filter=startswith(CGLACCT,'42') and PARA_FISCYEARPER eq 0{0}{1} and "
                                    + "CACCDOCTYPE ne '00058'"
                                    + "&$top=50&$skip={2}";

            uriAPI["RawMatReportURI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    + "RPFININVU14_Q0002QueryResults"
                                    + "?$format=json"
                                    + "&$select=CACCBTT,TACCBTT,CGLACCT,TGLACCT,CMATERIAL,TMATERIAL,KCEND_AMT,"
                                    + "KCEND_QTY,KCIN_AMT,KCIN_QTY,KCOUT_AMT,KCOUT_QTY,KCOPEN_AMT,KCOPEN_QTY,UCOPEN_QTY,UCOPEN_AMT"
                                    + "&$top=50&$skip={1}&$inlinecount=allpages"
                                    + "&$filter=PARA_ACCYEARPER ge {0} and PARA_ACCYEARPER le {0} "
                                    + "and (PARA_PRDCTGYID eq '3050' or PARA_PRDCTGYID eq '3060' or "
                                    + "PARA_PRDCTGYID eq '3070' or PARA_PRDCTGYID eq '3080')";

            // Double Check the Amount for Finished Goods and Raw Material
            // Will have the correct amount for transaction type
            // Since it will have price adjustment and reverse 
            // NEED 4 Parameter :
            // {0}   [2] -> 01 to 12 ->      string      | FiscalPeriod
            // {1}   [4] -> 0000 to 9999 ->  int         | FiscalYear
            // {2}  [40] -> string                       | MaterialID
            // {3}   [4] -> string                       | Business Transaction Type ID (Same As in RawMatReportURI)
            uriAPI["FixRM_FG_URI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    + "RPFININVU01_Q0001QueryResults"
                                    + "?$format=json" 
                                    + "&$select=CMATERIAL,TMATERIAL,KCAMTCOMP,RCAMTCOMP,TACCBTT,CACCBTT,KCVALUQTY,UCVALUQTY"
                                    + "&$filter=PARA_FISCYEARPER eq 0{0}{1} and CMATERIAL eq '{2}' and CACCBTT eq '{3}' "
                                    + "and PARA_SETOFBKS eq 'USD'"
                                    + "&$top=50&$skip=0&$inlinecount=allpages";

            uriAPI["FinishedGoodsReportURI"] = workcenterBaseURI + "cc_home_analytics.svc/"
                                    + "RPFININVU14_Q0002QueryResults"
                                    + "?$format=json"
                                    + "&$select=CACCBTT,TACCBTT,CGLACCT,TGLACCT,CMATERIAL,TMATERIAL,KCEND_AMT,"
                                    + "KCEND_QTY,KCIN_AMT,KCIN_QTY,KCOUT_AMT,KCOUT_QTY,KCOPEN_AMT,KCOPEN_QTY,UCOPEN_QTY,UCOPEN_AMT"
                                    + "&$top=50&$skip={1}&$inlinecount=allpages"
                                    + "&$filter=PARA_ACCYEARPER ge {0} and PARA_ACCYEARPER le {0} "
                                    + "and (PARA_PRDCTGYID eq '3010' or PARA_PRDCTGYID eq '3020' or "

                                    // Without Goods WIP
                                    + "PARA_PRDCTGYID eq '3030')";

            // Inlude Finished Goods WIP  
            //+ "PARA_PRDCTGYID eq '3030' or PARA_PRDCTGYID eq '3040')";

            // URI for Validate Invoice
            uriAPI["InvoiceValidator"] = customWorkcenterURI 
                                        + "khcustomerinvoice/CustomerInvoiceCollection?$format=json"
                                        + "&$filter=Date ge datetime'{0}' and Date le datetime'{1}' "
                                        + "and CancellationDocumentIndicator eq true"
                                        + "&$select=ID,CancellationDocumentIndicator"
                                        + "&$top=100&$skip={2}";

            // URI for Invoice with filter 
            uriAPI["InvoiceFilterURL"]=  this.uriAPI["CustomerInvoiceNew"]
                            + "&$expand=PaymentControl,BuyerParty,BuyerParty/BuyerPartyName,"
                            + "BuyerParty/BuyerPartyFormattedAddress,BusinessTransactionDocumentReference,"
                            + "InvolvedParty,InvolvedParty/InvolvedPartyDisplayName,"
                            + "InvolvedParty/InvolvedPartyFormattedAddress,CashDiscountTerms,"
                            + "PriceAndTaxCalculation,Item,Item/ItemPriceAndTaxCalculation,"
                            + "Item/ItemPriceAndTaxCalculation/ItemMainPrice,Item/ItemBusinessTransactionDocumentReference,"
                            + "Item/ItemOriginCustomerInvoiceItemReference,Item/ItemParty,Item/SalesUnitItemParty,"
                            + "Item/ItemText,BillFromParty,BillToParty,OriginCustomerInvoiceReference,"
                            + "TaxReportingUnitParty,TextContent,Item/ItemPriceAndTaxCalculation/ItemTaxDetail"
                            + "&$filter=Date ge datetime'{1}' and Date le datetime'{2}' and ProcessingTypeCode eq 'CI'&$top=100&$skip={0}";

            // URI for Receipt No.
            // "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";
            uriAPI["FinanceReportReceiptURL"] = customWorkcenterURI
                            + "khtestchild/ItemCollection?$format=json"
                            + "&$filter=OriginalDocumentDate ge datetime'{0}' "
                            + "and OriginalDocumentDate le datetime'{1}' "
                            + "and TypeCode eq '28' "
                            + "and PaymentOrder/PropertyMovementDirectionCode eq '2'"
                            + "&$expand=PaymentOrder"
                            + "&$select=ID,TypeCode,TypeCodeText,BankFeeAmount,"
                            + "currencyCode,currencyCodeText,NetAmount,OriginalDocumentDate,"
                            + "PaymentOrder/ID,PaymentOrder/PaymentOrderDescription,"
                            + "PaymentOrder/PropertyMovementDirectionCode,"
                            + "PaymentOrder/PropertyMovementDirectionCodeText,"
                            + "PaymentOrder/AccountingTransactionDate"
                            + "&$top=100"
                            + "&$skip={2}";
                            

            // URI for Receipt by Payment Order Date
            uriAPI["FinanceReportReceiptByPaymentDateURL"] = customWorkcenterURI
                            + "khtestchild/ItemCollection?$format=json"
                            + "&$filter=PaymentOrder/AccountingTransactionDate ge datetime'{0}' "
                            + "and PaymentOrder/AccountingTransactionDate le datetime'{1}' "
                            + "and TypeCode eq '28' "
                            + "and PaymentOrder/PropertyMovementDirectionCode eq '2'"
                            + "&$expand=PaymentOrder"
                            + "&$select=ID,TypeCode,TypeCodeText,BankFeeAmount,"
                            + "currencyCode,currencyCodeText,NetAmount,OriginalDocumentDate,"
                            + "PaymentOrder/ID,PaymentOrder/PaymentOrderDescription,"
                            + "PaymentOrder/PropertyMovementDirectionCode,"
                            + "PaymentOrder/PropertyMovementDirectionCodeText,"
                            + "PaymentOrder/AccountingTransactionDate"
                            + "&$top=100"
                            + "&$skip={2}";

            tableName = new Dictionary<string, string>();

            tableName["SupplierInvoice"] = "PLContainer";
            tableName["CustomerInvoice"] = "PLContainer";
            tableName["FakturNumber"] = "EFakturNumber";

            securityAPI = new Dictionary<string, string>();

            //securityAPI["Username"] = "_TAXINDONESI";
            //securityAPI["Password"] = "BravuraTax1ndonesia";
            
            securityAPI["Username"] = "_BRV_INTEGRA";
            securityAPI["Password"] = "P@$$w0rd@987654321";

            securityWorkcenter = new Dictionary<string, string>();

            //securityWorkcenter["Username"] = "Rizki.Adjie";
            //securityWorkcenter["Password"] = "P@$$w0rd90";

            //Untuk Production
            //securityWorkcenter["Username"] = "jadi.pekik@bravura.co.id";
            //securityWorkcenter["Password"] = "@Statomer9!";

            //Untuk Testing
            // securityWorkcenter["Username"] = "aldrin@bravura.co.id";
            // securityWorkcenter["Password"] = "Marbunaldrin@00";

            //Untuk Production
            //securityWorkcenter["Username"] = "yedi@statomer.com";
            //securityWorkcenter["Password"] = "Yedi@23456789";

            PopulateCredentialsFromFile();


            // OVERRIDE FOR TESTING
            // REMOVE on PROD
            // uriAPI["Inspection"] = uriAPI["Inspection"].Replace("my434699", "my432668");


		}
    }
}