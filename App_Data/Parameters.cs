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

        public Parameters()
        {
            //workcenterURI = "https://my359301.sapbydesign.com/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my359301.sapbydesign.com/sap/byd/odata/cust/v1/";

            workcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            customWorkcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";
            //workcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";

            //workcenterURI = "https://my432668.businessbydesign.cloud.sap/sap/byd/odata/analytics/ds/";
            //customWorkcenterURI = "https://my432668.businessbydesign.cloud.sap/sap/byd/odata/cust/v1/";

            uriAPI = new Dictionary<string, string>();

            //uriAPI["SupplierInvoice"] = workcenterURI + "SrmivB03.svc/SrmivB03?$format=json";
            //uriAPI["SupplierInvoiceItem"] = customWorkcenterURI + "khsupplierinvoice/ItemCollection?$format=json&$expand=ItemTaxCalculation";
            uriAPI["SupplierInvoiceItem"] = customWorkcenterURI + "khsupplierinvoice/SupplierInvoiceCollection?$format=json&$expand=ExternalReference,SellerParty,SellerParty/SellerPartyName,SellerParty/SellerPartyAddress,Item";
            uriAPI["SupplierMaster"] = customWorkcenterURI + "khsupplier/SupplierCollection?$format=json&$expand=TaxNumber";
            uriAPI["CustomerMaster"] = customWorkcenterURI + "khcustomer/CustomerCollection?$format=json&$expand=TaxNumber";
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



            // Static Strictly for Single Purpose
            // Accepting only few parameter
            uriAPI["ItemTextFromSalesOrder"] = customWorkcenterURI + "khsalesorder/SalesOrderCollection?$format=json&$expand=Item,Item/ItemText&$select=ID,Item/ItemText/Text,Item/ItemText/TypeCode&$filter=ID eq '{0}'";

            // Report API
            uriAPI["PNLReportURI"] = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cc_home_analytics.svc/"
                                    +"RPFINGLAU04_Q0001QueryResults"
                                    +"?$format=json"
                                    +"&$select=TCLOSESTEP,CFISCPER,CGLACCT,KCAMOUNT_CURRCOMP,RCAMOUNT_CURRCOMP,TGLACCEXT,TGLACCT"
                                    +"&$filter=PARA_FISCPER eq {0} and PARA_FISCYEAR eq {1} and PARA_REP_STRUCTURE  eq 'ZI02'"
                                    +"&$top=50&$skip={2}";

            uriAPI["PNLReportAdminURI"] = "https://my434699.businessbydesign.cloud.sap/sap/byd/odata/cc_home_analytics.svc/"
                                    + "RPFINGLAU02_Q0001QueryResults"
                                    + "?$format=json"
                                    + "&$select=CGLACCT,TGLACCT,FCDEBIT_CURRCOMP,FCCREDIT_CURRCOMP,"
                                    + "RCCREDIT_CURRCOMP,KCBALANCE_CURRCOMP,TCOST_CTR_UUID,"
                                    + "CCOST_CTR_UUID,CPROFITCTR_UUID,C1COST_CTR_UUIDsPROFITCTR,TCLOSESTEP,UCBALANCE_CURRCOMP"
                                    + "&$filter=startswith(CGLACCT,'42') and PARA_FISCYEARPER eq 0{0}{1}"
                                    + "&$top=50&$skip={2}";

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
            securityWorkcenter["Username"] = "aldrin@bravura.co.id";
            securityWorkcenter["Password"] = "Marbunaldrin@00";

            //Untuk Production
            //securityWorkcenter["Username"] = "yedi@statomer.com";
            //securityWorkcenter["Password"] = "Yedi@23456789";
		}
    }
}