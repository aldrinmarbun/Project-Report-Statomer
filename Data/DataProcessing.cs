using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.ServiceModel;
using System.Text;
using Report.Miscs;
using Report.Models;
using CsvHelper;
using System.Globalization;
using Report.Data.EFakturStructure;
using System.Reflection.Metadata;
using System.Net.Http.Headers;
using System.Net;
using Newtonsoft.Json;
using System.ComponentModel;
using MaintainCustInvoiceRequest;
using System.Xml.Linq;
using System;
using System.Drawing;
using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient.Server;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Options;
using System.Collections.Generic;
using System.Collections;
using System.Configuration;
using Microsoft.CodeAnalysis;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.VisualBasic;
using NuGet.Protocol;
using Report.Pages.CustomerMaster;
using System.Runtime.CompilerServices;
using Humanizer.Localisation;
using ClosedXML.Excel;
using System.IO;
using DocumentFormat.OpenXml.Drawing.Diagrams;

namespace Report.Data
{

    // A singleton
    public class DataProcessing
    {

        public static string _connectionString = @"Data Source=SVR-SAP02\STMSERVER2022;"
                                                + "Initial Catalog=Report.Data_V2;Integrated Security=True;";
        // DESKTOP-Test\SQLEXPRESS;
        // localhost\SQLEXPRESS;
        // SVR-SAP02\STMSERVER2022; for prod connection string Report.Data_V2

        public static async Task<int> processCustMaster(ReportContext context, bool overwriteAll = false)
        {
            // Slim down - CustMaster
            ReportContext _context = context;
            // _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");


            List<Report.Models.CustMaster> rawCustMasterList = _context.CustMaster
                                                                        .Where(c => c.localLastChange.Value != c.processDateTime.Value)
                                                                        .ToList();

            int counter = 0;

            foreach (Report.Models.CustMaster rawCust in rawCustMasterList)
            {

                // Processed Customer
                P_Customer procCust = _context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawCust.InternalID) ?? null;
                bool addCust = false;
                bool updateCust = false;
                // Check Update or Add
                if (procCust == null)
                {
                    addCust = true;
                    procCust = new P_Customer();
                }
                else
                {
                    updateCust = true;
                }

                if (addCust || updateCust)
                {
                    //procCust.RawID = rawCust.ID;
                    procCust.CompanyCode = rawCust.InternalID;
                    procCust.CompanyName = rawCust.BusinessPartnerFormattedName;

                    procCust.FgActive = 999;
                    if (rawCust.LifeCycleStatusCode.Equals("2"))
                    {
                        procCust.FgActive = 1;

                    }
                    else if (rawCust.LifeCycleStatusCode.Equals("4"))
                    {
                        procCust.FgActive = 0;
                    }


                    procCust.Address = rawCust.AS_StreetName;
                    procCust.Address2 = rawCust.AS_StreetSuffixName;
                    procCust.Address3 = rawCust.AS_ADSStreetSuffixName;

                    procCust.PhoneNumber1 = rawCust.aiConventionalPhone_FormattedNumberDescription;
                    procCust.PhoneNumber2 = rawCust.aiFacsimile_FormattedNumberDescription;

                    procCust.Email = rawCust.aiEmail_NormalisedURI;
                    procCust.NPWP = rawCust.tn_TaxNumberID;

                    procCust.DiscountTerm = rawCust.sa_CashDiscountTermsCode;
                    procCust.DiscountText = rawCust.sa_CashDiscountTermsCodeText;

                    procCust.BankCode = rawCust.bd_BankAccountID;
                    procCust.BankName = rawCust.bd_BankFormattedName;

                    procCust.CreationDate = rawCust.CreationDateTime;
                    procCust.DateModified = rawCust.LastchangeDate;



                    procCust.processDateTime = rawCust.localLastChange;


                    rawCust.processDateTime = rawCust.localLastChange;
                }

                if (addCust)
                {
                    procCust.isOverwritable = "y";
                    _context.P_CustomerContext.Add(procCust);
                    // Update processDateTime == to localLastChange
                    _context.CustMaster.Update(rawCust);
                }
                else if (updateCust)
                {
                    if (procCust.isOverwritable == null)
                    {
                        procCust.isOverwritable = "y";
                    }

                    if (procCust.isOverwritable.Equals("y"))
                    {
                        _context.P_CustomerContext.Update(procCust);
                    }

                    // Update processDateTime == to localLastChange
                    _context.CustMaster.Update(rawCust);
                }

            }
            _context.SaveChanges();


            return 200;

        }

        public static async Task<int> processCustMaster_V2(ReportContext context, bool overwriteAll = true)
        {
            // Slim down - CustMaster
            ReportContext _context = context;
            // _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");


            List<Report.Models.CustMaster> rawCustMasterList = _context.CustMaster.ToList();

            int counter = 0;

            foreach (CustMaster rawCust in rawCustMasterList)
            {
                bool isUpdate = _context.P_CustomerContext.Any<P_Customer>(pc => pc.CompanyCode == rawCust.InternalID);

                P_Customer pCust = new P_Customer();

                pCust.CompanyCode = rawCust.InternalID;
                pCust.CompanyName = rawCust.BusinessPartnerFormattedName;

                pCust.FgActive = 999;
                if (rawCust.LifeCycleStatusCode.Equals("2"))
                {
                    pCust.FgActive = 1;

                }
                else if (rawCust.LifeCycleStatusCode.Equals("4"))
                {
                    pCust.FgActive = 0;
                }


                pCust.Address = rawCust.AS_StreetName;
                pCust.Address2 = rawCust.AS_StreetSuffixName;
                pCust.Address3 = rawCust.AS_ADSStreetSuffixName;

                pCust.PhoneNumber1 = rawCust.aiConventionalPhone_FormattedNumberDescription;
                pCust.PhoneNumber2 = rawCust.aiFacsimile_FormattedNumberDescription;

                pCust.Email = rawCust.aiEmail_NormalisedURI;
                pCust.NPWP = rawCust.tn_TaxNumberID;

                pCust.DiscountTerm = rawCust.sa_CashDiscountTermsCode;
                pCust.DiscountText = rawCust.sa_CashDiscountTermsCodeText;

                //subject to change
                pCust.BankCode = rawCust.bd_BankAccountID;
                pCust.BankName = rawCust.bd_BankFormattedName;

                pCust.CreationDate = rawCust.CreationDateTime;
                pCust.DateModified = rawCust.LastchangeDate;



                pCust.processDateTime = DateTime.Now;

                if (isUpdate)
                {
                    //_context
                    P_Customer existingEntry = _context.P_CustomerContext.Single<P_Customer>(p => p.CompanyCode == pCust.CompanyCode);

                    pCust.ID = existingEntry.ID;
                    pCust.BankCode = existingEntry.BankCode;
                    pCust.BankName = existingEntry.BankName;
                    pCust.isOverwritable = existingEntry.isOverwritable;

                    if (pCust.isOverwritable == null)
                    {
                        pCust.isOverwritable = "y";
                    }

                    if (pCust.isOverwritable.Equals("y"))
                    {
                        _context.Entry<P_Customer>(existingEntry).CurrentValues.SetValues(pCust);
                    }

                }
                else
                {
                    // 
                    pCust.isOverwritable = "y";
                    _context.Add<P_Customer>(pCust);
                }
            }
            _context.SaveChanges();


            return 200;

        }

        public string updateSignature(ReportContext context, string sig, string sigtype)
        {
            ReportContext _context = context;

            var existingSig = _context.Signature.SingleOrDefault(a => a.Signature_Type == sigtype);

            existingSig.Name_Signature = sig;

            _context.Update<Signature>(existingSig);

            _context.SaveChanges();

            return "Data has been updated";

        }

        public string addSignature(ReportContext context, string sig, string sigtype)
        {
            ReportContext _context = context;

            bool isExist = _context.Signature.Any(a => a.Signature_Type.Contains(sigtype));

            if (isExist == false)
            {
                Signature newSig = new Signature();

                newSig.Name_Signature = sig;
                newSig.Signature_Type = sigtype;

                _context.Add<Signature>(newSig);

                _context.SaveChanges();

                return "Data has been added";
            }
            else
            {
                return "This type already exist";
            }
        }

        public string InsertBank(ReportContext context, string paycode, string payname, string currcode, string bank, string norek, string namarek, string bankbranch, string bankaddr, string fgnotes)
        {
            //ReportContext _context = context;
            using (var test = context)
            {
                var newBank = new PayType
                {
                    PayCode = paycode,
                    PayName = payname,
                    CurrCode = currcode,
                    Bank = bank,
                    NoRekening = norek,
                    NamaRekening = namarek,
                    BankBranch = bankbranch,
                    BankAddr = bankaddr,
                    FgNotes = fgnotes,
                    UserID = "Yedi",
                    UserDate = DateTime.Now
                };
                context.PayTypeContext.Add(newBank);
                context.SaveChanges();
            }

            return "tbPayType has been added";

        }

        public string InsertManualAdjustment(ReportContext context, int Period, int Year, string trantype, string material, decimal OpAmount, decimal OpQuantity, decimal InAmount, decimal InQUantiy, decimal OutAMount, decimal OutQuantity, decimal EdAmount, decimal EdQuantity, string uom, string note)
        {
            bool isInDB = context.RawMaterialReportDataContext.Where(a => a.GLCode == "Manual_Adjustment" &&
                          a.FiscalPeriod == Period &&
                          a.FiscalYear == Year &&
                          a.transactionTypeCode == trantype).Any();

            if (isInDB == true)
            {
                RawMaterialReportData UpdateVal = context.RawMaterialReportDataContext.FirstOrDefault(a => a.GLCode == "Manual_Adjustment" &&
                          a.FiscalPeriod == Period &&
                          a.FiscalYear == Year &&
                          a.transactionTypeCode == trantype);

                UpdateVal.OpeningBalance_QTY = UpdateVal.OpeningBalance_QTY + OpQuantity;
                UpdateVal.OpeningBalance_Amount = UpdateVal.OpeningBalance_Amount + OpAmount;
                UpdateVal.InBalance_QTY = UpdateVal.InBalance_QTY + InQUantiy;
                UpdateVal.InBalance_Amount = UpdateVal.InBalance_Amount + InAmount;
                UpdateVal.OutBalance_QTY = UpdateVal.OutBalance_QTY + OutQuantity;
                UpdateVal.OutBalance_Amount = UpdateVal.OutBalance_Amount + OutAMount;
                UpdateVal.EndingBalance_QTY = UpdateVal.EndingBalance_QTY + EdQuantity;
                UpdateVal.EndingBalance_Amount = UpdateVal.EndingBalance_Amount + EdAmount;
                //UpdateVal.Note = UpdateVal.Note + " [" + UpdateVal.SyncTime.ToString("dd/MM/YYYY") + "] " + note +  

                context.Update<RawMaterialReportData>(UpdateVal);
                context.SaveChanges();
            }
            else
            {
                //ReportContext _context = context;
                using (var test = context)
                {
                    var adjust = new RawMaterialReportData
                    {
                        FiscalPeriod = Period,
                        FiscalYear = Year,
                        transactionTypeCode = trantype,
                        transactionTypeText = context.RawMaterialReportDataContext.Where(a => a.transactionTypeCode == trantype).Select(a => a.transactionTypeText).FirstOrDefault().ToString(),
                        materialCode = material,
                        materialText = context.RawMaterialMaster.Where(a => a.MaterialID == material).Select(a => a.Description).FirstOrDefault().ToString(),
                        OpeningBalance_Amount = OpAmount,
                        OpeningBalance_QTY = OpQuantity,
                        InBalance_Amount = InAmount,
                        InBalance_QTY = InQUantiy,
                        OutBalance_Amount = OutAMount,
                        OutBalance_QTY = OutQuantity,
                        EndingBalance_Amount = EdAmount,
                        EndingBalance_QTY = EdQuantity,
                        currencyCode = "USD",
                        UOM = uom ?? "KG",
                        GLText = "Manual Adjustment for " + context.RawMaterialMaster.Where(a => a.MaterialID == material).Select(a => a.Description).FirstOrDefault().ToString(),
                        GLCode = "Manual_Adjustment",
                        Note = note,
                        SyncTime = DateTime.Now
                    };

                    context.RawMaterialReportDataContext.Add(adjust);
                    context.SaveChanges();
                }
            }



            return "Adjustment for Raw Material has been added";
        }

        public string UpdateBank(ReportContext context, string paycode, string payname, string currcode, string bank, string norek, string namarek, string bankbranch, string bankaddr, string bankaddr2, string fgnotes)
        {
            ReportContext _context = context;

            var existingBank = _context.PayTypeContext.First(p => p.PayCode == paycode);

            existingBank.PayName = payname;
            existingBank.CurrCode = currcode;
            existingBank.Bank = bank;
            existingBank.NoRekening = norek;
            existingBank.NamaRekening = namarek;
            existingBank.BankBranch = bankbranch;
            existingBank.BankAddr = bankaddr;
            existingBank.BankAddr2 = bankaddr2;
            existingBank.FgNotes = fgnotes;

            _context.PayTypeContext.Update(existingBank);
            _context.SaveChanges();

            return "tbPayType has been updated";

        }

        public string UpdateInspectionMaster(ReportContext context, string findingCode, string findingName, string findingUOM, string findingSpec, string findingMethod, string materialGroup, string Activate)
        {
            ReportContext _context = context;

            tbInspectionMaster existingInspectionData = _context.InspectionMasterContext.First(p => p.FindingCode == findingCode);

            existingInspectionData.FindingName = findingName;
            existingInspectionData.FindingUOM = findingUOM;
            existingInspectionData.FindingSpecification = findingSpec;
            existingInspectionData.FindingMethod = findingMethod;
            existingInspectionData.MaterialGroup = materialGroup;
            existingInspectionData.fgActive = Activate;

            _context.InspectionMasterContext.Update(existingInspectionData);
            _context.SaveChanges();

            return "tbInspectionMaster has been updated";

        }

        public string InsertTerm(ReportContext context, string termcode, string termname, string typerange, int xperiod, int xrange, string condition, int addDay, decimal percentage, decimal ppn)
        {
            //ReportContext _context = context;
            using (var test = context)
            {
                var newTermHd = new TermHd
                {
                    TermCode = termcode,
                    TermName = termname,
                    TypeRange = typerange,
                    XPeriod = xperiod,
                    XRange = xrange,
                    Condition = condition,
                    AddDay = addDay,
                    UserID = "Yedi",
                    UserDate = DateTime.Now
                };
                var newTermDt = new TermDt
                {
                    TermCode = termcode,
                    Period = xperiod,
                    TypeRange = typerange,
                    XRange = xrange,
                    Percentage = percentage,
                    PPn = ppn
                };
                context.TermHdContext.Add(newTermHd);
                context.TermDtContext.Add(newTermDt);
                context.SaveChanges();
            }

            return "tbTermHd and tbTermDt has been added";

        }

        public string UpdateTerm(ReportContext context, string termcode, string termname, string typerange, int xperiod, int xrange, string condition, int addDay, string termalias, decimal percentage, decimal ppn)
        {
            ReportContext _context = context;

            var exTermHd = _context.TermHdContext.First(a => a.TermCode == termcode);
            var exTermDt = _context.TermDtContext.First(a => a.TermCode == termcode);

            //For TermHd
            exTermHd.TermName = termname;
            exTermHd.TypeRange = typerange;
            exTermHd.XPeriod = xperiod;
            exTermHd.XRange = xrange;
            exTermHd.Condition = condition;
            exTermHd.AddDay = addDay;
            exTermHd.TermAlias = termalias;

            //For TermDt
            exTermDt.Period = xperiod;
            exTermDt.TypeRange = typerange;
            exTermDt.XRange = xrange;
            exTermDt.Percentage = percentage;
            exTermDt.PPn = ppn;

            _context.TermHdContext.Update(exTermHd);
            _context.TermDtContext.Update(exTermDt);
            _context.SaveChanges();

            return "tbTermHd and tbTermDt has been updated";

        }

        public static DataTable ExtractExcelData(byte[] excelData)
        {
            DataTable dataTable = new DataTable();

            using (var stream = new MemoryStream(excelData))
            using (var workbook = new XLWorkbook(stream))
            {
                var worksheet = workbook.Worksheet(1); // Get the first worksheet

                // Parse row 9 and row 10 to set up column headers
                var headerRow1 = worksheet.Row(9);
                var headerRow2 = worksheet.Row(10);

                List<string> columnNames = new List<string>();

                // Iterate through the cells in row 9 and 10 to set up headers
                foreach (var cell in headerRow1.CellsUsed())
                {
                    // Get the merged range for this cell
                    var mergedRange = worksheet.MergedRanges.FirstOrDefault(mr => mr.Contains(cell));

                    if (mergedRange != null)
                    {
                        // For merged cells, create composite column names
                        var parentHeader = cell.GetValue<string>();
                        int colSpan = mergedRange.ColumnCount();

                        for (int i = 0; i < colSpan; i++)
                        {
                            var childHeader = headerRow2.Cell(cell.Address.ColumnNumber + i).GetValue<string>();
                            columnNames.Add($"{parentHeader} - {childHeader}");
                        }
                    }
                    else
                    {
                        // For unmerged cells, use the second row header directly
                        var childHeader = headerRow2.Cell(cell.Address.ColumnNumber).GetValue<string>();
                        columnNames.Add(childHeader);
                    }
                }

                // Add columns to DataTable
                foreach (var columnName in columnNames)
                {
                    dataTable.Columns.Add(columnName);
                }

                // Retrieve data from row 11 onwards
                foreach (var row in worksheet.RowsUsed().Skip(10))
                {
                    var dataRow = dataTable.NewRow();
                    int columnIndex = 0;

                    foreach (var cell in row.CellsUsed())
                    {
                        dataRow[columnIndex++] = cell.Value.ToString();
                    }

                    dataTable.Rows.Add(dataRow);
                }
            }

            return dataTable;
        }


        // Process Raw Invoice into
        // P_CustInvoice
        public static async Task<int> processCustInvoice(ReportContext context)
        {
            // Slim down - CustInvoice
            ReportContext _context = context;
            // _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");



            // No Update -> only Add
            // Get All 
            List<Report.Models.CustInvoice> rawCustInvoiceArray = await _context.CustInvoice.ToListAsync();
            List<Report.Models.PayType> paytype = await _context.PayTypeContext.ToListAsync();
            int counter = 0;

            foreach (Report.Models.CustInvoice rawInvoice in rawCustInvoiceArray)
            {

                // Processed Customer
                P_CustInvoice procInvoice = _context.P_InvoiceContext.FirstOrDefault(pc => pc.InvoiceID == rawInvoice.InvID) ?? null;
                CustInvoiceItem rawCustInvoiceItem = _context.CustInvoiceItem.FirstOrDefault(a => a.Item_InvID == rawInvoice.InvID) ?? null;
                bool addInvoice = false;
                bool updateInvoice = false;
                // Check Update or Add
                if (procInvoice == null)
                {
                    addInvoice = true;
                    procInvoice = new P_CustInvoice();
                }
                else
                {
                    updateInvoice = true;
                }
                // addInvoice || updateInvoice
                // If update needed
                if (addInvoice)
                {

                    //procInvoice.RawID = rawInvoice.ID;
                    procInvoice.InvoiceID = rawInvoice.InvID;

                    procInvoice.InvoiceDate = rawInvoice.Date;
                    procInvoice.CustomerName = rawInvoice.ip2_FormattedName;
                    procInvoice.CustomerAddress = rawInvoice.ip2_FormattedPostalAddressDescription;

                    // Use select NPWP on P_CustMasterContext
                    P_Customer resultCustomer = _context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawInvoice.ip_PartyID) ?? null;

                    //.Select(c => c.NPWP)
                    //.Where(pc => pc.CompanyCode == rawInvoice.ip_PartyID)
                    //.ToList();

                    string NPWP = "00.000.000.0-000.000"; // Default Value

                    if (resultCustomer != null)
                    {
                        NPWP = resultCustomer.NPWP; // Get First	
                    }

                    procInvoice.CustomerID = rawInvoice.ip_PartyID;
                    procInvoice.SalesOrderID = rawCustInvoiceItem == null ? "0" : rawCustInvoiceItem.ItemBTDR_SalesOrderID;
                    procInvoice.NPWP = NPWP;

                    procInvoice.CurrencyCode = rawInvoice.CurrencyCode;

                    // Remit Default Mitzuo USD
                    procInvoice.TaxCode = rawCustInvoiceItem.ItemTAX_RateTypeCodeText;
                    procInvoice.Remit = paytype.Count < 2 ? null : paytype[1].PayCode;

                    // Currently search on CustInvoice
                    // Later : Update to Use tbTermHd n tbTermDt
                    // 		   for termText n DueDate
                    procInvoice.TermCode = rawInvoice.cdt_PaymentTermsCode; //??
                    procInvoice.TermName = rawInvoice.cdt_PaymentTermsCodeText;
                    procInvoice.DueDate = rawInvoice.cdt_FullPaymentEndDate;



                    // Net, Gross n Tax
                    procInvoice.TotalNetAmount = rawInvoice.TotalNetAmount;
                    procInvoice.TotalTaxAmount = rawInvoice.TotalTaxAmount;
                    procInvoice.TotalGrossAmount = rawInvoice.TotalGrossAmount;

                    procInvoice.fgPrint = 0;


                    // procInvoice.PLFinalDest = "Gudang " + rawInvoice.ip_FormattedName;
                    // procInvoice.PLFinalDestAdress = rawInvoice.ip_FormattedPostalAddressDescription;

                    // procInvoice.PLTKIng = "Gudang " + rawInvoice.ip3_FormattedName;
                    // procInvoice.PLTKIngAddress = rawInvoice.ip3_FormattedPostalAddressDescription;

                    // ExchangeRate
                    procInvoice.exchangeRate = rawInvoice.exchangeRate;
                    procInvoice.exchangeDate = rawInvoice.exchangeDate;

                    procInvoice.processDateTime = DateTime.Now;

                    // Note n ItemNote
                    procInvoice.Note = rawInvoice.text_Content;

                    // ItemNote for LC Term Only
                    procInvoice.ItemNote = null;
                    if (procInvoice.TermName.ToUpper().Contains("LC"))
                    {
                        CustInvoiceItem itemWithNote = _context.CustInvoiceItem.Local.FirstOrDefault(pc => (pc.Item_InvID == procInvoice.InvoiceID) && (pc.ItemText_Content != null)) ?? null;
                        if (itemWithNote != null)
                        {
                            procInvoice.ItemNote = itemWithNote.ItemText_Content;
                        }
                        else
                        {
                            procInvoice.ItemNote = "Parsing Fault";

                        }
                    }

                    // DateTime Calculated -> DueDate
                    // Default: null
                    // string? =/= string 
                    procInvoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString, procInvoice.InvoiceDate.Value, procInvoice.TermCode.ToString());
                }

                if (addInvoice)
                {
                    _context.P_InvoiceContext.Add(procInvoice);
                    // Update processDateTime == to localLastChange
                    // _context.CustMaster.Update(rawCust);						
                }
                else if (updateInvoice)
                {
                    _context.P_InvoiceContext.Update(procInvoice);
                    // // Update processDateTime == to localLastChange
                    // _context.CustMaster.Update(rawCust);
                }

            }
            _context.SaveChanges();


            return 200;

        }

        public static async Task<int> processCustInvoiceV2(ReportContext context, CustInvoice rawInvoice, string itemNoteParam = "No Data")
        {

            CustInvoice invoiceInDb = context.CustInvoice.FirstOrDefault(a => a.ObjectID == rawInvoice.ObjectID) ?? null;
            // Processed Customer
            P_CustInvoice procInvoice = context.P_InvoiceContext.FirstOrDefault(pc => pc.InvoiceID == rawInvoice.InvID) ?? null;
            CustInvoiceItem rawCustInvoiceItem = context.CustInvoiceItem.Local.FirstOrDefault(a => a.Item_InvID == rawInvoice.InvID) ?? null;
            // List<Report.Models.PayType> paytype = await context.PayTypeContext.ToListAsync();

            // Error not valid properties
            if (invoiceInDb == null)
            {
                // Add
                if (procInvoice == null)
                {
                    procInvoice = new P_CustInvoice();

                    //procInvoice.RawID = rawInvoice.ID;
                    procInvoice.InvoiceID = rawInvoice.InvID;

                    procInvoice.InvoiceDate = rawInvoice.Date;
                    procInvoice.CustomerName = rawInvoice.ip2_FormattedName;
                    procInvoice.CustomerAddress = rawInvoice.ip2_FormattedPostalAddressDescription;

                    // Use select NPWP on P_CustMasterContext
                    P_Customer resultCustomer = context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawInvoice.ip_PartyID) ?? null;
                    //.Select(c => c.NPWP)
                    //.Where(pc => pc.CompanyCode == rawInvoice.ip_PartyID)
                    //.ToList();

                    string NPWP = "00.000.000.0-000.000"; // Default Value
                    string RemitTo = "TTPNI"; // Default BTPN IDR

                    if (resultCustomer != null)
                    {
                        NPWP = resultCustomer.NPWP; // Get First
                        PayType CustomerPayType = context.PayTypeContext.FirstOrDefault<PayType>(py => py.Bank == resultCustomer.BankName);

                        if (CustomerPayType != null)
                        {
                            RemitTo = CustomerPayType.PayCode;
                        }

                    }

                    procInvoice.CustomerID = rawInvoice.ip_PartyID;
                    procInvoice.SalesOrderID = rawCustInvoiceItem == null ? "0" : rawCustInvoiceItem.ItemBTDR_SalesOrderID;
                    procInvoice.NPWP = NPWP;

                    procInvoice.CurrencyCode = rawInvoice.CurrencyCode;

                    // Remit
                    procInvoice.TaxCode = rawCustInvoiceItem.ItemTAX_RateTypeCodeText;
                    procInvoice.Remit = RemitTo;




                    // Currently search on CustInvoice
                    // Later : Update to Use tbTermHd n tbTermDt
                    // 		   for termText n DueDate
                    procInvoice.TermCode = rawInvoice.cdt_PaymentTermsCode; //??
                    procInvoice.TermName = rawInvoice.cdt_PaymentTermsCodeText;
                    procInvoice.DueDate = rawInvoice.cdt_FullPaymentEndDate;



                    // Net, Gross n Tax
                    procInvoice.TotalNetAmount = rawInvoice.TotalNetAmount;
                    procInvoice.TotalTaxAmount = rawInvoice.TotalTaxAmount;
                    procInvoice.TotalGrossAmount = rawInvoice.TotalGrossAmount;

                    procInvoice.fgPrint = 0;


                    // procInvoice.PLFinalDest = "Gudang " + rawInvoice.ip_FormattedName;
                    // procInvoice.PLFinalDestAdress = rawInvoice.ip_FormattedPostalAddressDescription;

                    // procInvoice.PLTKIng = "Gudang " + rawInvoice.ip3_FormattedName;
                    // procInvoice.PLTKIngAddress = rawInvoice.ip3_FormattedPostalAddressDescription;

                    // ExchangeRate
                    procInvoice.exchangeRate = rawInvoice.exchangeRate;
                    procInvoice.exchangeDate = rawInvoice.exchangeDate;

                    procInvoice.processDateTime = DateTime.Now;

                    // Note n ItemNote
                    procInvoice.Note = rawInvoice.text_Content;

                    // ItemNote for LC Term Only
                    procInvoice.ItemNote = null;
                    if (procInvoice.TermName.ToUpper().Contains("LC"))
                    {
                        // Searching
                        CustInvoiceItem tempVal = context.CustInvoiceItem.Local.FirstOrDefault<CustInvoiceItem>(cii => cii.Item_InvID == procInvoice.InvoiceID && cii.ItemText_Content != null) ?? null;
                        if (tempVal != null)
                        {
                            procInvoice.ItemNote = tempVal.ItemText_Content;
                        }
                        else
                        {
                            procInvoice.ItemNote = itemNoteParam;
                        }


                    }
                    else
                    {
                        // Searching
                        CustInvoiceItem tempVal = context.CustInvoiceItem.Local.FirstOrDefault<CustInvoiceItem>(cii => cii.Item_InvID == procInvoice.InvoiceID && cii.ItemText_Content != null);
                        if (tempVal != null)
                        {
                            procInvoice.ItemNote = tempVal.ItemText_Content;
                        }

                    }

                    // DateTime Calculated -> DueDate
                    // Default: null
                    // string? =/= string 
                    // temp
                    procInvoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString, procInvoice.InvoiceDate.Value, procInvoice.TermCode.ToString());
                    //procInvoice.DueDateCalc = DateTime.MaxValue;

                    // status code
                    procInvoice.Status = rawInvoice.ReleaseStatusCodeText;
                    procInvoice.StatusCode = rawInvoice.ReleaseStatusCode;

                    // Signature
                    string signature = "No Master Signature";

                    Signature invoiceSignature = context.Signature.SingleOrDefault<Signature>(s => s.Signature_Type == "Invoice");
                    if (invoiceSignature != null)
                    {
                        signature = invoiceSignature.Name_Signature;
                    }

                    procInvoice.Signature = signature;

                    // Need more safety 
                    // Since multiple ops is possible -> so check it again

                    // Not In DB n IN Mem
                    P_CustInvoice s1 = context.P_InvoiceContext.FirstOrDefault(pc => pc.InvoiceID == procInvoice.InvoiceID) ?? null;
                    P_CustInvoice s2 = context.P_InvoiceContext.Local.FirstOrDefault(pc => pc.InvoiceID == procInvoice.InvoiceID) ?? null;
                    if (s1 == null && s2 == null)
                    {
                        context.P_InvoiceContext.Add(procInvoice);
                    }


                }



            }
            else
            {
                // Update
                if (!invoiceInDb.LastChangeDateTime.Equals(rawInvoice.LastChangeDateTime))
                {
                    //
                    if (procInvoice != null)
                    {

                        // procInvoice = new P_CustInvoice();
                        //procInvoice.RawID = rawInvoice.ID;
                        procInvoice.InvoiceID = rawInvoice.InvID;

                        procInvoice.InvoiceDate = rawInvoice.Date;
                        procInvoice.CustomerName = rawInvoice.ip2_FormattedName;
                        procInvoice.CustomerAddress = rawInvoice.ip2_FormattedPostalAddressDescription;

                        // Use select NPWP on P_CustMasterContext
                        P_Customer resultCustomer = context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawInvoice.ip_PartyID) ?? null;

                        //.Select(c => c.NPWP)
                        //.Where(pc => pc.CompanyCode == rawInvoice.ip_PartyID)
                        //.ToList();
                        string NPWP = "00.000.000.0-000.000"; // Default Value
                        string RemitTo = "TTPNI"; // Default BTPN IDR


                        if (resultCustomer != null)
                        {
                            NPWP = resultCustomer.NPWP; // Get First
                            PayType CustomerPayType = context.PayTypeContext.SingleOrDefault<PayType>(py => py.Bank == resultCustomer.BankName);

                            if (CustomerPayType != null)
                            {
                                RemitTo = CustomerPayType.PayCode;
                            }

                        }

                        procInvoice.CustomerID = rawInvoice.ip_PartyID;
                        procInvoice.SalesOrderID = rawCustInvoiceItem == null ? "0" : rawCustInvoiceItem.ItemBTDR_SalesOrderID;
                        procInvoice.NPWP = NPWP;

                        procInvoice.CurrencyCode = rawInvoice.CurrencyCode;

                        // Remit 
                        procInvoice.TaxCode = rawCustInvoiceItem.ItemTAX_RateTypeCodeText;
                        procInvoice.Remit = RemitTo;

                        // Currently search on CustInvoice
                        // Later : Update to Use tbTermHd n tbTermDt
                        // 		   for termText n DueDate
                        procInvoice.TermCode = rawInvoice.cdt_PaymentTermsCode; //??
                        procInvoice.TermName = rawInvoice.cdt_PaymentTermsCodeText;
                        procInvoice.DueDate = rawInvoice.cdt_FullPaymentEndDate;

                        // Net, Gross n Tax
                        procInvoice.TotalNetAmount = rawInvoice.TotalNetAmount;
                        procInvoice.TotalTaxAmount = rawInvoice.TotalTaxAmount;
                        procInvoice.TotalGrossAmount = rawInvoice.TotalGrossAmount;

                        procInvoice.fgPrint = procInvoice.fgPrint == null ? 0 : procInvoice.fgPrint;


                        // procInvoice.PLFinalDest = "Gudang " + rawInvoice.ip_FormattedName;
                        // procInvoice.PLFinalDestAdress = rawInvoice.ip_FormattedPostalAddressDescription;

                        // procInvoice.PLTKIng = "Gudang " + rawInvoice.ip3_FormattedName;
                        // procInvoice.PLTKIngAddress = rawInvoice.ip3_FormattedPostalAddressDescription;

                        // ExchangeRate
                        procInvoice.exchangeRate = rawInvoice.exchangeRate;
                        procInvoice.exchangeDate = rawInvoice.exchangeDate;

                        procInvoice.processDateTime = DateTime.Now;

                        // Note n ItemNote
                        procInvoice.Note = rawInvoice.text_Content;


                        // ItemNote for LC Term Only
                        //procInvoice.ItemNote = null;
                        //if (procInvoice.TermName.ToUpper().Contains("LC")) {
                        //	//procInvoice.ItemNote = itemNoteParam.Equals("No Data") ? procInvoice.ItemNote : itemNoteParam;
                        //	procInvoice.ItemNote = procInvoice.ItemNote;
                        //}					

                        // DateTime Calculated -> DueDate
                        // Default: null
                        // string? =/= string 
                        procInvoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString, procInvoice.InvoiceDate.Value, procInvoice.TermCode.ToString());

                        // status code
                        procInvoice.Status = rawInvoice.ReleaseStatusCodeText;
                        procInvoice.StatusCode = rawInvoice.ReleaseStatusCode;

                        // Signature
                        string signature = "No Master Signature";

                        Signature invoiceSignature = context.Signature.SingleOrDefault<Signature>(s => s.Signature_Type == "Invoice");
                        if (invoiceSignature != null)
                        {
                            signature = invoiceSignature.Name_Signature;
                        }

                        procInvoice.Signature = signature;

                        // Update to context not yet commit
                        context.P_InvoiceContext.Update(procInvoice);
                    }
                }
                // No update
            }

            return 200;


        }

        public static async Task<int> processCustInvoiceV3(ReportContext context, CustInvoice rawInvoice, string itemNoteParam = "No Data")
        {


            bool isUpdate = context.P_InvoiceContext.Any<P_CustInvoice>(pci => pci.InvoiceID == rawInvoice.InvID);


            // Processit now
            P_CustInvoice procInvoice = new P_CustInvoice();
            CustInvoiceItem rawCustInvoiceItem = context.CustInvoiceItem.Local.FirstOrDefault(a => a.Item_InvID == rawInvoice.InvID) ?? null;


            //procInvoice.RawID = rawInvoice.ID;
            procInvoice.InvoiceID = rawInvoice.InvID;

            procInvoice.InvoiceDate = rawInvoice.Date;
            procInvoice.CustomerName = rawInvoice.ip2_FormattedName;
            procInvoice.CustomerAddress = rawInvoice.ip2_FormattedPostalAddressDescription;

            // Use select NPWP on P_CustMasterContext
            P_Customer resultCustomer = context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawInvoice.ip_PartyID) ?? null;
            //.Select(c => c.NPWP)
            //.Where(pc => pc.CompanyCode == rawInvoice.ip_PartyID)
            //.ToList();

            string NPWP = "00.000.000.0-000.000"; // Default Value
            string RemitTo = "TTPNI"; // Default BTPN IDR

            if (resultCustomer != null)
            {
                NPWP = resultCustomer.NPWP; // Get First
                PayType CustomerPayType = context.PayTypeContext.FirstOrDefault<PayType>(py => py.PayCode == resultCustomer.BankCode); //have to be handled

                if (CustomerPayType != null)
                {
                    RemitTo = CustomerPayType.PayCode;
                }

            }

            procInvoice.CustomerID = rawInvoice.ip_PartyID;
            procInvoice.SalesOrderID = rawCustInvoiceItem == null ? "0" : rawCustInvoiceItem.ItemBTDR_SalesOrderID;
            procInvoice.NPWP = NPWP;

            procInvoice.CurrencyCode = rawInvoice.CurrencyCode;

            // Remit
            procInvoice.TaxCode = rawCustInvoiceItem.ItemTAX_RateTypeCodeText;
            procInvoice.Remit = RemitTo;




            // Currently search on CustInvoice
            // Later : Update to Use tbTermHd n tbTermDt
            // 		   for termText n DueDate
            procInvoice.TermCode = rawInvoice.cdt_PaymentTermsCode; //??
            procInvoice.TermName = rawInvoice.cdt_PaymentTermsCodeText;
            procInvoice.DueDate = rawInvoice.cdt_FullPaymentEndDate;



            // Net, Gross n Tax
            procInvoice.TotalNetAmount = rawInvoice.TotalNetAmount;
            procInvoice.TotalTaxAmount = rawInvoice.TotalTaxAmount;
            procInvoice.TotalGrossAmount = rawInvoice.TotalGrossAmount;

            procInvoice.fgPrint = 0;
            procInvoice.cancellationIndicator = rawInvoice.CancellationDocumentIndicator;

            // ExchangeRate
            procInvoice.exchangeRate = rawInvoice.exchangeRate;
            procInvoice.exchangeDate = rawInvoice.exchangeDate;

            procInvoice.processDateTime = DateTime.Now;

            // Note n ItemNote
            procInvoice.Note = rawInvoice.text_Content;

            // ItemNote for LC Term Only
            procInvoice.ItemNote = null;
            if (procInvoice.TermName.ToUpper().Contains("LC"))
            {
                // Searching
                CustInvoiceItem tempVal = context.CustInvoiceItem.Local.FirstOrDefault<CustInvoiceItem>(cii => cii.Item_InvID == procInvoice.InvoiceID && cii.ItemText_Content != null) ?? null;
                if (tempVal != null)
                {
                    procInvoice.ItemNote = tempVal.ItemText_Content;
                }
                else
                {
                    procInvoice.ItemNote = itemNoteParam;
                }


            }
            else
            {
                // Searching
                CustInvoiceItem tempVal = context.CustInvoiceItem.Local.FirstOrDefault<CustInvoiceItem>(cii => cii.Item_InvID == procInvoice.InvoiceID && cii.ItemText_Content != null);
                if (tempVal != null)
                {
                    procInvoice.ItemNote = tempVal.ItemText_Content;
                }

            }

            // DateTime Calculated -> DueDate
            // Default: null
            // string? =/= string 
            // temp
            procInvoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString, procInvoice.InvoiceDate.Value, procInvoice.TermCode.ToString());
            //procInvoice.DueDateCalc = DateTime.MaxValue;

            // status code
            procInvoice.Status = rawInvoice.ReleaseStatusCodeText;
            procInvoice.StatusCode = rawInvoice.ReleaseStatusCode;
            // Signature
            string signature = "No Master Signature";

            Signature invoiceSignature = context.Signature.SingleOrDefault<Signature>(s => s.Signature_Type == "Invoice");
            if (invoiceSignature != null)
            {
                signature = invoiceSignature.Name_Signature;
            }
            procInvoice.Signature = signature;

            if (isUpdate)
            {

                P_CustInvoice existingInvoice = context.P_InvoiceContext.Single<P_CustInvoice>(cc => cc.InvoiceID == procInvoice.InvoiceID);

                procInvoice.ID = existingInvoice.ID;
                procInvoice.Note = existingInvoice.Note;

                procInvoice.fgPrint = existingInvoice.fgPrint;
                procInvoice.Signature = existingInvoice.Signature;
                procInvoice.Remit = existingInvoice.Remit;
                procInvoice.ItemNote = existingInvoice.ItemNote;
                procInvoice.TermCode = existingInvoice.TermCode;
                procInvoice.TermName = existingInvoice.TermName;

                context.Entry<P_CustInvoice>(existingInvoice).CurrentValues.SetValues(procInvoice);
            }
            else
            {
                context.P_InvoiceContext.Add(procInvoice);
            }




            return 200;


        }

        public static async Task<int> processCustInvoiceItem(ReportContext context)
        {
            // Slim down - CustInvoiceItem
            ReportContext _context = context;

            // List<CustInvoiceItem>
            List<Report.Models.CustInvoiceItem> rawInvoiceItem = await _context.CustInvoiceItem.ToListAsync();

            int counter = 0;

            foreach (CustInvoiceItem rawItem in rawInvoiceItem)
            {
                // Processed InvoiceItem
                P_CustInvoiceItem procItem = _context.P_InvoiceItemContext.FirstOrDefault(pc => (pc.InvoiceID == rawItem.Item_InvID) && (pc.ItemID == rawItem.Item_ID)) ?? null;

                bool addItem = false;
                bool updateItem = false;

                if (procItem == null)
                {
                    addItem = true;
                    procItem = new P_CustInvoiceItem();
                }
                else
                {
                    // if Update
                    updateItem = true;
                }

                // Only Add no Update
                if (addItem)
                {

                    //procItem.RawID = rawItem.ID ?? default(int);
                    procItem.InvoiceID = rawItem.Item_InvID;
                    procItem.MaterialID = rawItem.Item_ProductID;
                    procItem.ItemDescription = rawItem.Item_Description;
                    procItem.Quantity = rawItem.Item_Quantity;

                    string unitCode = rawItem.Item_QuantityUnitCode;

                    // UoM Changed On Report only to keep data integrity
                    procItem.QuantityUnitCode = rawItem.Item_QuantityUnitCode;
                    procItem.unitPrice = rawItem.ItemMP_DecimalValue;
                    procItem.TotalPrice = rawItem.ItemMP_CalculatedAmount;
                    procItem.DeliveryNoteID = rawItem.ItemBTDR_DeliveryNoteID;

                    procItem.processDateTime = DateTime.Now;


                }

                if (addItem)
                {
                    _context.P_InvoiceItemContext.Add(procItem);
                    // Update processDateTime == to localLastChange
                    // _context.CustMaster.Update(rawCust);						
                }
                else if (updateItem)
                {
                    _context.P_InvoiceItemContext.Update(procItem);
                    // // Update processDateTime == to localLastChange
                    // _context.CustMaster.Update(rawCust);
                }

            }
            _context.SaveChanges();


            return 200;
        }


        // Process V2
        // now include update logic
        // and ItemID -> a unique 2 digit number for each invoice

        /// <summary>
        /// Method <c>processCustInvoiceItemV2</c> process inputed Raw data inform of <c>Report.Models.CustInvoiceItem</c>.
        /// It take 3 argument context, rawInvoiceItem, lastChange.
        /// </summary>
        /// <param name="context">ORM EF Core Context</param>
        /// <param name="rawInvoiceItem">Raw Data from SAP translated into <c>Report.Models.CustInvoiceItem</c> object</param>
        /// <param name="lastChange"><c>DateTime?</c> that preferably point to data from invoice of <c>rawInvoiceItem</c></param>
        public static async Task<int> processCustInvoiceItemV2(ReportContext context, Report.Models.CustInvoiceItem rawInvoiceItem, DateTime? lastChange = null)
        {

            // Slim down - CustInvoiceItem
            ReportContext _context = context;

            // List<CustInvoiceItem>
            Report.Models.CustInvoiceItem rawItemInDB = _context.CustInvoiceItem.FirstOrDefault(a => a.Item_ObjectID == rawInvoiceItem.Item_ObjectID) ?? null;

            // Processed Customer
            P_CustInvoiceItem procItem = _context.P_InvoiceItemContext.FirstOrDefault(pc => (pc.InvoiceID == rawInvoiceItem.Item_InvID) && (pc.ItemID == rawInvoiceItem.Item_ID)) ?? null;


            // rawItemInDB ==  null
            // Error not valid properties
            if (rawItemInDB == null)
            {
                //
                if (procItem == null)
                {

                    procItem = new P_CustInvoiceItem();
                    //procItem.RawID = rawInvoiceItem.ID ?? default(int);
                    procItem.InvoiceID = rawInvoiceItem.Item_InvID;
                    procItem.ItemID = rawInvoiceItem.Item_ID;
                    procItem.MaterialID = rawInvoiceItem.Item_ProductID;
                    procItem.ItemDescription = rawInvoiceItem.Item_Description;
                    procItem.Quantity = rawInvoiceItem.Item_Quantity;


                    // UoM Changed On Report only to keep data integrity
                    procItem.QuantityUnitCode = rawInvoiceItem.Item_QuantityUnitCode;
                    procItem.unitPrice = rawInvoiceItem.ItemMP_DecimalValue;
                    procItem.TotalPrice = rawInvoiceItem.ItemMP_CalculatedAmount;
                    procItem.DeliveryNoteID = rawInvoiceItem.ItemBTDR_DeliveryNoteID;

                    procItem.processDateTime = DateTime.Now;

                    // Not In DB n IN Mem
                    P_CustInvoiceItem? s1 = _context.P_InvoiceItemContext.FirstOrDefault(pc => pc.InvoiceID == procItem.InvoiceID && pc.ItemID == procItem.ItemID) ?? null;
                    P_CustInvoiceItem? s2 = _context.P_InvoiceItemContext.Local.FirstOrDefault(pc => pc.InvoiceID == procItem.InvoiceID && pc.ItemID == procItem.ItemID) ?? null;
                    if (s1 == null && s2 == null)
                    {
                        // context.P_InvoiceContext.Add(procInvoice);
                        _context.P_InvoiceItemContext.Add(procItem);
                    }

                }

            }
            else
            {
                // Update
                CustInvoice invoiceInDb = _context.CustInvoice.FirstOrDefault(a => a.InvID == rawInvoiceItem.Item_InvID) ?? null;

                bool shouldUpdate = true;
                if (lastChange == null || invoiceInDb == null) { shouldUpdate = true; }
                else if (!(lastChange == null || invoiceInDb == null))
                {
                    shouldUpdate = lastChange.Equals(invoiceInDb.LastChangeDateTime);
                }

                if (shouldUpdate && procItem != null)
                {
                    //procItem.RawID = rawInvoiceItem.ID ?? default(int);
                    procItem.InvoiceID = rawInvoiceItem.Item_InvID;
                    procItem.ItemID = rawInvoiceItem.Item_ID;
                    procItem.MaterialID = rawInvoiceItem.Item_ProductID;
                    procItem.ItemDescription = rawInvoiceItem.Item_Description;
                    procItem.Quantity = rawInvoiceItem.Item_Quantity;


                    // UoM Changed On Report only to keep data integrity
                    procItem.QuantityUnitCode = rawInvoiceItem.Item_QuantityUnitCode;
                    procItem.unitPrice = rawInvoiceItem.ItemMP_DecimalValue;
                    procItem.TotalPrice = rawInvoiceItem.ItemMP_CalculatedAmount;
                    procItem.DeliveryNoteID = rawInvoiceItem.ItemBTDR_DeliveryNoteID;

                    procItem.processDateTime = DateTime.Now;


                    // Update to context not yet commit
                    _context.P_InvoiceItemContext.Update(procItem);
                }


            }
            return 200;
        }


        /// <summary>
        /// Method <c>processCustInvoiceItemV3</c> process inputed Raw data inform of <c>Report.Models.CustInvoiceItem</c>.
        /// It take 3 argument context, rawInvoiceItem, lastChange.
        /// </summary>
        /// <param name="context">ORM EF Core Context</param>
        /// <param name="rawInvoiceItem">Raw Data from SAP translated into <c>Report.Models.CustInvoiceItem</c> object</param>
        /// <param name="lastChange"><c>DateTime?</c> that preferably point to data from invoice of <c>rawInvoiceItem</c></param>
        public static async Task<int> processCustInvoiceItemV3(ReportContext context, CustInvoiceItem rawInvoiceItem, DateTime? lastChange = null)
        {

            // Slim down - CustInvoiceItem
            ReportContext _context = context;


            bool isUpdate = _context.P_InvoiceItemContext.Any<P_CustInvoiceItem>
                    (pic => pic.InvoiceID == rawInvoiceItem.Item_InvID
                         && pic.ItemID == rawInvoiceItem.Item_ID);

            P_CustInvoiceItem custItem = new P_CustInvoiceItem();

            custItem.InvoiceID = rawInvoiceItem.Item_InvID;
            custItem.ItemID = rawInvoiceItem.Item_ID;
            custItem.MaterialID = rawInvoiceItem.Item_ProductID;
            custItem.ItemDescription = rawInvoiceItem.Item_Description;
            custItem.Quantity = rawInvoiceItem.Item_Quantity;


            // UoM Changed On Report only to keep data integrity
            custItem.QuantityUnitCode = rawInvoiceItem.Item_QuantityUnitCode;
            custItem.unitPrice = rawInvoiceItem.ItemMP_DecimalValue;
            custItem.TotalPrice = rawInvoiceItem.ItemMP_CalculatedAmount;
            custItem.DeliveryNoteID = rawInvoiceItem.ItemBTDR_DeliveryNoteID;

            custItem.processDateTime = DateTime.Now;


            if (isUpdate)
            {
                P_CustInvoiceItem existingItemEntry = _context.P_InvoiceItemContext.Single<P_CustInvoiceItem>
                        (cc => cc.InvoiceID == custItem.InvoiceID && cc.ItemID == custItem.ItemID);

                custItem.ID = existingItemEntry.ID;
                context.Entry<P_CustInvoiceItem>(existingItemEntry).CurrentValues.SetValues(custItem);
            }
            else
            {
                _context.P_InvoiceItemContext.Add(custItem);

            }
            return 200;
        }

        // Calculate DueDate using 
        public static DateTime? calculateDueDate(string _cred, DateTime invDate, string TermCode)
        {
            DateTime? result = null;
            using (SqlConnection conn = new SqlConnection(connectionString: _cred))
            {
                //'2024/01/06', '20NM'
                conn.Open();

                string spName = @"[SP_FindDueDate]";
                SqlCommand sqlCommand = new SqlCommand(spName, conn);
                sqlCommand.CommandType = CommandType.StoredProcedure;

                sqlCommand.Parameters.Add(new SqlParameter("@Date", invDate));
                sqlCommand.Parameters.Add(new SqlParameter("@Term", TermCode));


                using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                {
                    // iterate through results, printing each to console
                    while (rdr.Read())
                    {
                        //Console.WriteLine(rdr.HasRows);
                        result = (rdr["DueDate"] != DBNull.Value) ? Convert.ToDateTime(rdr["DueDate"]) : null;
                    }
                }


                // Console.WriteLine(result);
                conn.Close();
            }

            return result;
        }

        public static DateTime? calcDueDateV2(DateTime invDate, string TermCode)
        {
            return DataProcessing.calculateDueDate(DataProcessing._connectionString, invDate, TermCode);
        }


        public static int CallSackageFunction(string _cred, string materialID, decimal quantity)
        {
            int result = 0;
            string connectionString = _cred;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("SELECT dbo.SF_CalculateSackage(@MaterialID, @Quantity)", connection))
                {
                    // Add parameters
                    command.Parameters.Add(new SqlParameter("@MaterialID", SqlDbType.VarChar, 64) { Value = materialID ?? (object)DBNull.Value });
                    command.Parameters.Add(new SqlParameter("@Quantity", SqlDbType.Decimal) { Value = quantity });

                    // Execute the query
                    result = (int)command.ExecuteScalar();
                }
                connection.Close();
            }

            return result;
        }


        // Process SalesData
        public static async Task<byte[]> generateSalesDetailReport(string _cred, DateTime fromDate, DateTime toDate)
        {
            // Used for COLName -> A, B, C and Such
            string addColNum(string colName, int increment)
            {

                // InvalidState
                foreach (char c in colName)
                {
                    if (!char.IsLetter(c)) { return colName; }

                }

                colName = colName.ToUpper();
                List<Char> charArr = colName.ToList<char>();



                int lastIndex = charArr.Count - 1;
                while (increment != 0)
                {
                    if (charArr.Equals('A') && increment < 0)
                    {
                        return "A";
                    }

                    // Up
                    if (increment > 0)
                    {
                        if (charArr[lastIndex].Equals('Z'))
                        {

                            charArr.Add('A');
                            int pointer = lastIndex;
                            int i = 1;
                            lastIndex = charArr.Count - 1;
                            while (pointer >= 0 && i > 0)
                            {
                                if (charArr[pointer].Equals('Z'))
                                {
                                    charArr[pointer] = 'A';
                                }
                                else
                                {
                                    //int cVal = (int) charArr[pointer];
                                    charArr[pointer] = Convert.ToChar((int)charArr[pointer] + 1);
                                    i = 0;
                                }
                                pointer = pointer - 1;
                            }


                            lastIndex = lastIndex + 1;
                        }
                        else
                        {
                            charArr[lastIndex] = Convert.ToChar((int)charArr[lastIndex] + 1);
                        }
                    }
                    // Down
                    else if (increment < 0)
                    {
                        if (charArr[lastIndex].Equals('A'))
                        {
                            // 
                            charArr.RemoveAt(lastIndex);
                            int i = 1;
                            lastIndex = charArr.Count - 1;
                            int pointer = lastIndex - 1;
                            while (pointer >= 0 && i > 0)
                            {
                                if (charArr[pointer].Equals('A'))
                                {

                                    charArr[pointer] = 'Z';
                                    i = 0;
                                }
                                else
                                {
                                    //int cVal = (int) charArr[pointer];
                                    charArr[pointer] = Convert.ToChar((int)charArr[pointer] - 1);
                                    i = 0;
                                }
                                pointer = pointer - 1;
                            }


                            lastIndex = lastIndex + 1;
                        }
                        else
                        {
                            charArr[lastIndex] = Convert.ToChar((int)charArr[lastIndex] - 1);
                        }

                    }


                    // Move increment
                    increment = increment > 0 ? increment - 1 : increment + 1;
                }

                string result = "";
                foreach (char c in charArr)
                {
                    result = result + c;

                }
                return result;




            }


            // Get month range, only work for a mont
            string getRange(DateTime fromDate, DateTime toDate)
            {
                bool isToDateEndofMonh = DateTime.DaysInMonth(toDate.Year, toDate.Month) == toDate.Day;
                bool isDateSameMonth = fromDate.Year == toDate.Year && fromDate.Month == toDate.Month;
                bool isFromDateStartofMonth = fromDate.Day == 1;


                // Range 1 month
                if (isDateSameMonth && isDateSameMonth && isFromDateStartofMonth)
                {
                    return fromDate.ToString("MMMM") + " - Sales Report";
                }
                else
                {
                    return "Sales Report";
                    //return fromDate.ToString("ddMMyy") + " - " + toDate.ToString("ddMMyy") + " - Sales Report";
                }
            }

            // Used SP to get value of a spesific material group value
            List<(string CompID, string CompName, decimal TotalQty, decimal Amount, decimal VAT, decimal TotalAmount)> getSalesDetailData(string connectionString, DateTime fromDate, DateTime toDate)
            {

                List<(string CompID, string CompName, decimal TotalQty, decimal Amount, decimal VAT, decimal TotalAmount)> result =
                            new List<(string CompID, string CompName, decimal TotalQty, decimal Amount, decimal VAT, decimal TotalAmount)>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    StringBuilder sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("Select ");
                    sqlQueryBuilder.Append("PCI0.CustomerID, MIN(PCI0.CustomerName) AS CustomerName, SUM(PCII.Quantity) AS TotalQty, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalNetAmount * PCI0.exchangeRate) AS TotalNet, SUM(PCI0.TotalTaxAmount * PCI0.exchangeRate) AS TotalTax, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalGrossAmount * PCI0.exchangeRate) AS TotalGross ");
                    sqlQueryBuilder.Append("FROM			P_CustInvoiceItem AS PCII ");
                    sqlQueryBuilder.Append("JOIN            P_CustInvoice AS PCI0 ");
                    sqlQueryBuilder.Append("ON              PCI0.InvoiceID = PCII.InvoiceID ");
                    sqlQueryBuilder.Append("WHERE           PCI0.InvoiceDate >= @DateStart ");
                    sqlQueryBuilder.Append("AND             PCI0.InvoiceDate < DATEADD(\"D\",1,@DateEnd) ");
                    sqlQueryBuilder.Append("GROUP BY        PCI0.CustomerID ");
                    sqlQueryBuilder.Append("ORDER BY        CustomerName ");



                    string sqlQuery = sqlQueryBuilder.ToString();
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@DateStart", SqlDbType.DateTime2).Value = fromDate;
                    sqlCommand.Parameters.Add("@DateEnd", SqlDbType.DateTime2).Value = toDate;
                    //sqlCommand.Parameters.Add("@DateStart", fromDate);

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;

                            string CompID = (rdr["CustomerID"] != DBNull.Value) ? rdr["CustomerID"].ToString() : "";
                            string CompName = (rdr["CustomerName"] != DBNull.Value) ? rdr["CustomerName"].ToString() : "";
                            decimal TotalQty = (rdr["TotalQty"] != DBNull.Value) ? (decimal)rdr["TotalQty"] : 0;
                            decimal TotalNet = (rdr["TotalNet"] != DBNull.Value) ? (decimal)rdr["TotalNet"] : 0;
                            decimal TotalTax = (rdr["TotalTax"] != DBNull.Value) ? (decimal)rdr["TotalTax"] : 0;
                            decimal TotalGross = (rdr["TotalGross"] != DBNull.Value) ? (decimal)rdr["TotalGross"] : 0;


                            result.Add((CompID: CompID, CompName: CompName, TotalQty: TotalQty, Amount: TotalNet, VAT: TotalTax, TotalAmount: TotalGross));
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;

            }

            // Get Product group from db
            List<String?> getProductGroup(string connectionString)
            {

                List<String?> result = new List<String?>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string sqlQuery = "SELECT MaterialGroup " +
                                       "FROM tbProductGroupMaster " +
                                       "GROUP BY MaterialGroup " +
                                       "ORDER BY MaterialGroup;";
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            result.Add(temp);
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;



            }

            // Get Sales Detail per Material Group and Company
            (string? MatGroup, decimal? TotalQty,
             string? UnitCode, decimal? AvgPriceLocal,
             decimal? AvgPriceForex, decimal? TotalPriceLocal,
             decimal? TotalPriceForex) getSalesDetailperMatGroup(string connectionString, DateTime fromDate, DateTime toDate, string CompID, string? MatGroup)

            {


                string? MatGroupVal = null;
                decimal? TotalQty = null;
                string? UnitCode = null;

                decimal? AvgPriceLocal = null;
                decimal? AvgPriceForex = null;
                decimal? TotalPriceLocal = null;
                decimal? TotalPriceForex = null;



                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string spName = "[SP_CalculateSalesDetail]";
                    SqlCommand sqlCommand = new SqlCommand(spName, conn);
                    sqlCommand.CommandType = CommandType.StoredProcedure;



                    sqlCommand.Parameters.Add(new SqlParameter("@DateStart", fromDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@DateEnd", toDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@CustomerID", CompID));
                    sqlCommand.Parameters.Add(new SqlParameter("@MaterialGroup", MatGroup));
                    // sqlCommand.Parameters.Add("@MaterialGroup", SqlDbType.VarChar).Value = "STM-65";
                    // Console.WriteLine(string.Join(",", sqlCommand.Parameters.Cast<SqlParameter>().ToList().Select(p => $"{p.ParameterName}={p.Value}")));



                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //  (string? MatGroup, decimal? TotalQty,
                            //string? UnitCode, decimal? AvgPriceLocal,
                            //decimal? AvgPriceForex, decimal? TotalPriceLocal,
                            //decimal? TotalPriceForex)
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            //result.Add(temp);

                            MatGroupVal = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            TotalQty = (rdr["TotalQuantity"] != DBNull.Value) ? (decimal?)rdr["TotalQuantity"] : null;
                            UnitCode = (rdr["UnitCode"] != DBNull.Value) ? rdr["UnitCode"].ToString() : null;

                            AvgPriceLocal = (rdr["AvgPriceLocal"] != DBNull.Value) ? (decimal?)rdr["AvgPriceLocal"] : null;
                            AvgPriceForex = (rdr["AvgPriceForex"] != DBNull.Value) ? (decimal?)rdr["AvgPriceForex"] : null;
                            TotalPriceLocal = (rdr["TotalPriceLocal"] != DBNull.Value) ? (decimal?)rdr["TotalPriceLocal"] : null;
                            TotalPriceForex = (rdr["TotalPriceForex"] != DBNull.Value) ? (decimal?)rdr["TotalPriceForex"] : null;


                        }
                    }

                    //Console.WriteLine(result);
                    conn.Close();
                }
                (string? MatGroup, decimal? TotalQty,
                  string? UnitCode, decimal? AvgPriceLocal,
                  decimal? AvgPriceForex, decimal? TotalPriceLocal,
                  decimal? TotalPriceForex) result = (MatGroup: MatGroupVal, TotalQty: TotalQty,
                                                      UnitCode: UnitCode, AvgPriceLocal: AvgPriceLocal,
                                                      AvgPriceForex: AvgPriceForex, TotalPriceLocal: TotalPriceLocal,
                                                      TotalPriceForex: TotalPriceForex);
                return result;


            }

            // Internal Function END

            // Set OffGrade Name 
            string offGradeGroupName = "Off Grade";
            // Get Month Name
            string sheetName = getRange(fromDate, toDate);

            string startingCell = "A9";
            string endingCell = "";

            // Result byte[]
            byte[] xlsxBytes = new byte[] { };

            using (XLWorkbook workBook = new XLWorkbook())
            {

                IXLWorksheet sheet = workBook.Worksheets.Add(sheetName + "-USD");
                IXLWorksheet sheetIDR = workBook.Worksheets.Add(sheetName + "-IDR");
                // Column Config
                // CustName
                IXLColumn colA = sheet.Column("A");
                colA.Width = 40;

                colA = sheetIDR.Column("A");
                colA.Width = 40;

                //// TotalQuantity
                //IXLColumn colB = sheet.Column("B");
                //colB.Width = 10;

                string headerSummary = "B";
                for (int i = 0; i < 4; i++)
                {
                    IXLColumn col = sheet.Column(headerSummary);
                    col.Width = 15;
                    headerSummary = addColNum(headerSummary, 1);

                }



                // Title
                sheet.Cell("A1").Value = "PT. Standard Toyo Polymer";
                sheet.Cell(1, 1).Style.Font.Bold = true;
                //sheet.Range("A1:A3").Merge();

                sheet.Cell("A3").Value = "Sales Report Details";
                sheet.Cell("A4").Value = "Periode : " + fromDate.ToString("dd MMM yyyy") + " s/d " + toDate.ToString("dd MMM yyyy");
                sheet.Cell("A5").Value = "Created On : " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");


                // Header
                // CustName
                sheet.Cell("A9").Value = "Customer";
                sheet.Cell("A9").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("A9").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("A9:A10").Merge();
                sheet.Cell("A9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Cell("A10").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                sheet.Cell("A9").Style.Border.RightBorder = XLBorderStyleValues.Medium;

                // TotalQuantity
                sheet.Cell("B9").Value = "Total Qty";
                sheet.Cell("B9").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("B9").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("B9:B10").Merge();
                sheet.Cell("B9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Cell("B10").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                // Amount -> NetAmount
                sheet.Cell("C9").Value = "Amount";
                sheet.Cell("C9").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("C9").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("C9:C10").Merge();
                sheet.Cell("C9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Cell("C10").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                // VAT
                sheet.Cell("D9").Value = "VAT";
                sheet.Cell("D9").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("D9").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("D9:D10").Merge();
                sheet.Cell("D9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Cell("D10").Style.Border.BottomBorder = XLBorderStyleValues.Thin;

                // Total Amount -> Gross
                sheet.Cell("E9").Value = "Total Amount";
                sheet.Cell("E9").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell("E9").Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                sheet.Range("E9:E10").Merge();
                sheet.Cell("E9").Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                sheet.Cell("E10").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                sheet.Cell("E9").Style.Border.RightBorder = XLBorderStyleValues.Medium;


                // Product Group
                string start = "F";
                int pNameRow = 9;
                int pPropRow = 10;
                Dictionary<string?, List<String>> productGroupCol = new Dictionary<string?, List<String>>();
                List<string?> prodGroup = getProductGroup(_cred);
                //Console.WriteLine(prodGroup.Count);
                prodGroup.Add(offGradeGroupName);


                foreach (string? prodGName in prodGroup)
                {
                    productGroupCol[prodGName] = new List<String>();



                    productGroupCol[prodGName].Add(start);
                    start = addColNum(start, 1);
                    productGroupCol[prodGName].Add(start);
                    start = addColNum(start, 1);
                    productGroupCol[prodGName].Add(start);
                    start = addColNum(start, 1);

                    // Console.WriteLine("[{0}]", string.Join(", ", productGroupCol[prodGName]));

                    //string prodName = productGroupCol[prodGName][0];
                    string prodNameStart = String.Format("{0}{1}", productGroupCol[prodGName][0], pNameRow);
                    string prodNameEnd = String.Format("{0}{1}", productGroupCol[prodGName][productGroupCol[prodGName].Count - 1], pNameRow);


                    // Console.WriteLine(prodGName + ":" + prodNameStart + " " + prodNameEnd);
                    sheet.Cell(prodNameStart).Value = prodGName;
                    sheet.Cell(prodNameStart).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(prodNameStart).Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                    sheet.Range(String.Format("{0}:{1}", prodNameStart, prodNameEnd)).Merge();
                    sheet.Cell(prodNameStart).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(prodNameStart).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(prodNameEnd).Style.Border.RightBorder = XLBorderStyleValues.Medium;


                    string qtyHeader = String.Format("{0}{1}", productGroupCol[prodGName][0], pPropRow);
                    string ttlHeader = String.Format("{0}{1}", productGroupCol[prodGName][1], pPropRow);
                    string frxHeader = String.Format("{0}{1}", productGroupCol[prodGName][2], pPropRow);


                    sheet.Cell(qtyHeader).Value = "Qty";
                    sheet.Cell(ttlHeader).Value = "Total";
                    sheet.Cell(frxHeader).Value = "PriceForex";

                    sheet.Cell(qtyHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(ttlHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    sheet.Cell(frxHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                    sheet.Cell(qtyHeader).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(qtyHeader).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(ttlHeader).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(ttlHeader).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(frxHeader).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(frxHeader).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(frxHeader).Style.Border.RightBorder = XLBorderStyleValues.Medium;


                    foreach (string cName in productGroupCol[prodGName])
                    {
                        IXLColumn col = sheet.Column(cName);
                        col.Width = 10;
                    }

                    IXLColumn colTTL = sheet.Column(productGroupCol[prodGName][1]);
                    colTTL.Width = 15;

                }

                // Loop for Data useGetSalesDetailData
                List<(string CompID,
                      string CompName,
                      decimal TotalQty,
                      decimal Amount,
                      decimal VAT,
                      decimal TotalAmount)> genericSales = getSalesDetailData(_cred, fromDate, toDate);

                string startColData = "A";
                string endColData = "E";


                int index = 11;
                int topIndex = index;
                foreach ((string CompID,
                          string CompName,
                          decimal TotalQty,
                          decimal Amount,
                          decimal VAT,
                          decimal TotalAmount) tData in genericSales)
                {

                    //a
                    string pointerColData = startColData;
                    string cusNameLoc = String.Format("{0}{1}", pointerColData, index);
                    string custQtyLoc = String.Format("{0}{1}", addColNum(pointerColData, 1), index);
                    string custNetLoc = String.Format("{0}{1}", addColNum(pointerColData, 2), index);
                    string custTaxLoc = String.Format("{0}{1}", addColNum(pointerColData, 3), index);
                    string custGrsLoc = String.Format("{0}{1}", addColNum(pointerColData, 4), index);


                    //sheet.Cell(custQtyLoc).Value = tData.TotalQty.ToString("N0");
                    //sheet.Cell(custNetLoc).Value = tData.Amount.ToString("N2");
                    //sheet.Cell(custTaxLoc).Value = tData.VAT.ToString("N2");
                    //sheet.Cell(custGrsLoc).Value = tData.TotalAmount.ToString("N2");

                    sheet.Cell(cusNameLoc).Value = tData.CompName;
                    sheet.Cell(custQtyLoc).Value = tData.TotalQty;
                    sheet.Cell(custNetLoc).Value = tData.Amount;
                    sheet.Cell(custTaxLoc).Value = tData.VAT;
                    sheet.Cell(custGrsLoc).Value = tData.TotalAmount;

                    sheet.Cell(custQtyLoc).Style.NumberFormat.Format = "#,##0";
                    sheet.Cell(custNetLoc).Style.NumberFormat.Format = "#,##0.00";
                    sheet.Cell(custTaxLoc).Style.NumberFormat.Format = "#,##0.00";
                    sheet.Cell(custGrsLoc).Style.NumberFormat.Format = "#,##0.00";


                    sheet.Cell(cusNameLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                    sheet.Cell(custQtyLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    sheet.Cell(custNetLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    sheet.Cell(custTaxLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    sheet.Cell(custGrsLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    sheet.Cell(cusNameLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(custQtyLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(custNetLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(custTaxLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(custGrsLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;


                    sheet.Cell(cusNameLoc).Style.Border.RightBorder = XLBorderStyleValues.Medium;
                    sheet.Cell(custGrsLoc).Style.Border.RightBorder = XLBorderStyleValues.Medium;

                    // Iterate through all material group now
                    foreach (string? prodGroupName in prodGroup)
                    {
                        string? mg = prodGroupName == offGradeGroupName ? "PVC OFF-Grade" : prodGroupName;
                        (string? MatGroup, decimal? TotalQty,
                         string? UnitCode, decimal? AvgPriceLocal,
                         decimal? AvgPriceForex, decimal? TotalPriceLocal,
                         decimal? TotalPriceForex) result = getSalesDetailperMatGroup(connectionString: _cred, fromDate: fromDate, toDate: toDate, CompID: tData.CompID, MatGroup: mg);

                        if (result.TotalQty != null)
                        {
                            result.MatGroup = result.MatGroup == "PVC OFF-Grade" ? offGradeGroupName : result.MatGroup;
                            //Dictionary<string?, List<String>> productGroupCol
                            List<String> colLocGroup = productGroupCol[result.MatGroup];

                            String qtyLoc = String.Format("{0}{1}", colLocGroup[0], index);
                            String netLoc = String.Format("{0}{1}", colLocGroup[1], index);
                            String avgLoc = String.Format("{0}{1}", colLocGroup[2], index);

                            sheet.Cell(qtyLoc).Value = result.TotalQty.Value;
                            sheet.Cell(netLoc).Value = result.TotalPriceForex.Value;
                            sheet.Cell(avgLoc).Value = result.AvgPriceForex.Value;

                            sheet.Cell(qtyLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            sheet.Cell(netLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                            sheet.Cell(avgLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                            sheet.Cell(qtyLoc).Style.NumberFormat.Format = "#,##0";
                            sheet.Cell(netLoc).Style.NumberFormat.Format = "#,##0.00";
                            sheet.Cell(avgLoc).Style.NumberFormat.Format = "#,##0.000000";

                            sheet.Cell(qtyLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            sheet.Cell(netLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            sheet.Cell(avgLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            sheet.Cell(avgLoc).Style.Border.RightBorder = XLBorderStyleValues.Medium;


                        }
                        else
                        {
                            //Dictionary<string?, List<String>> productGroupCol
                            mg = mg == "PVC OFF-Grade" ? offGradeGroupName : mg;
                            List<String> colLocGroup = productGroupCol[mg];

                            String qtyLoc = String.Format("{0}{1}", colLocGroup[0], index);
                            String netLoc = String.Format("{0}{1}", colLocGroup[1], index);
                            String avgLoc = String.Format("{0}{1}", colLocGroup[2], index);

                            sheet.Cell(qtyLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            sheet.Cell(netLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                            sheet.Cell(avgLoc).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

                            sheet.Cell(avgLoc).Style.Border.RightBorder = XLBorderStyleValues.Medium;


                        }

                    }

                    index++;
                }



                // Out of forEach
                // Total Text
                string totalHeader = String.Format("{0}{1}", startColData, index);
                sheet.Cell(totalHeader).Value = "Total";
                sheet.Cell(totalHeader).Style.Font.Bold = true;

                sheet.Cell(totalHeader).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                sheet.Cell(totalHeader).Style.Border.OutsideBorder = XLBorderStyleValues.Medium;

                string colPointer = addColNum(startColData, 1);
                while (colPointer != addColNum(endColData, 1))
                {
                    // Console.WriteLine(string.Format("=SUM({0}{1}:{2}{3})", colPointer, topIndex, colPointer, index - 1));
                    if (colPointer == "B")
                    {
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.NumberFormat.Format = "#,##0";
                    }
                    else
                    {
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.NumberFormat.Format = "#,##0.00";
                    }
                    sheet.Cell(string.Format("{0}{1}", colPointer, index)).FormulaA1 = string.Format("=SUM({0}{1}:{2}{3})", colPointer, topIndex, colPointer, index - 1);
                    sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Font.Bold = true;

                    if (colPointer == addColNum(startColData, 1))
                    {
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.LeftBorder = XLBorderStyleValues.Medium;
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    }
                    else if (colPointer == endColData)
                    {
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.RightBorder = XLBorderStyleValues.Medium;
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.LeftBorder = XLBorderStyleValues.Thin;

                    }
                    else
                    {
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                        sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.LeftBorder = XLBorderStyleValues.Thin;

                    }

                    sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.TopBorder = XLBorderStyleValues.Medium;
                    sheet.Cell(string.Format("{0}{1}", colPointer, index)).Style.Border.BottomBorder = XLBorderStyleValues.Medium;

                    colPointer = addColNum(colPointer, 1);
                }

                // ProductGroup 
                foreach (string prodKey in productGroupCol.Keys.ToList<string>())
                {
                    List<string> prodValList = productGroupCol[prodKey];


                    String qtyLoc = String.Format("{0}{1}", prodValList[0], index);
                    String netLoc = String.Format("{0}{1}", prodValList[1], index);
                    String avgLoc = String.Format("{0}{1}", prodValList[2], index);

                    sheet.Cell(qtyLoc).FormulaA1 = string.Format("=SUM({0}{1}:{2}{3})", prodValList[0], topIndex, prodValList[0], index - 1); ;
                    sheet.Cell(netLoc).FormulaA1 = string.Format("=SUM({0}{1}:{2}{3})", prodValList[1], topIndex, prodValList[1], index - 1); ;
                    sheet.Cell(avgLoc).FormulaA1 = string.Format("=IF({2} > 0,{0}/{1}, 0)", netLoc, qtyLoc, qtyLoc); ;

                    sheet.Cell(qtyLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    sheet.Cell(netLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    sheet.Cell(avgLoc).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;

                    sheet.Cell(qtyLoc).Style.NumberFormat.Format = "#,##0";
                    sheet.Cell(netLoc).Style.NumberFormat.Format = "#,##0.00";
                    sheet.Cell(avgLoc).Style.NumberFormat.Format = "#,##0.000000";

                    sheet.Cell(qtyLoc).Style.Font.Bold = true;
                    sheet.Cell(netLoc).Style.Font.Bold = true;
                    sheet.Cell(avgLoc).Style.Font.Bold = true;


                    sheet.Cell(qtyLoc).Style.Border.TopBorder = XLBorderStyleValues.Medium;
                    sheet.Cell(qtyLoc).Style.Border.BottomBorder = XLBorderStyleValues.Medium;

                    sheet.Cell(netLoc).Style.Border.TopBorder = XLBorderStyleValues.Medium;
                    sheet.Cell(netLoc).Style.Border.BottomBorder = XLBorderStyleValues.Medium;

                    sheet.Cell(avgLoc).Style.Border.TopBorder = XLBorderStyleValues.Medium;
                    sheet.Cell(avgLoc).Style.Border.BottomBorder = XLBorderStyleValues.Medium;


                    sheet.Cell(qtyLoc).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(avgLoc).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    sheet.Cell(avgLoc).Style.Border.RightBorder = XLBorderStyleValues.Medium;

                }
                // And the workbook calculation mode:
                workBook.CalculateMode = XLCalculateMode.Auto;


                using (MemoryStream ms = new MemoryStream())
                {
                    workBook.SaveAs(ms);
                    xlsxBytes = ms.ToArray();
                }
            }


            return xlsxBytes;
        }

        public static async Task<byte[]> generateSalesDetailXLSV2(string connectionString, DateTime fromDate, DateTime toDate,
                                string companyName = "PT. Standard Toyo Polymer", bool showEmptyGroup = false,
                                string local = "IDR", string forex = "USD")
        {


            string getRange(DateTime fromDate, DateTime toDate)
            {
                bool isToDateEndofMonh = DateTime.DaysInMonth(toDate.Year, toDate.Month) == toDate.Day;
                bool isDateSameMonth = fromDate.Year == toDate.Year && fromDate.Month == toDate.Month;
                bool isFromDateStartofMonth = fromDate.Day == 1;


                // Range 1 month
                if (isDateSameMonth && isDateSameMonth && isFromDateStartofMonth)
                {
                    return fromDate.ToString("MMMM") + " - Sales Report ";
                }
                else
                {
                    return "Sales Report ";
                    //return fromDate.ToString("ddMMyy") + " - " + toDate.ToString("ddMMyy") + " - Sales Report";
                }
            }

            // Get Product group from db
            List<String?> getProductGroup(string connectionString)
            {

                List<String?> result = new List<String?>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string sqlQuery = "SELECT MaterialGroup " +
                                       "FROM tbProductGroupMaster " +
                                       "GROUP BY MaterialGroup " +
                                       "ORDER BY MaterialGroup;";
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            result.Add(temp);
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;



            }

            // Used SP to get value of a spesific material group value
            List<(string CompID, string CompName, decimal TotalQty, decimal NetForex, decimal TaxForex, decimal GrossForex
                , decimal NetLocal, decimal TaxLocal, decimal GrossLocal)> getSalesDetailData(string connectionString, DateTime fromDate, DateTime toDate)
            {

                List<(string CompID,
                      string CompName,
                      decimal TotalQty,
                      decimal NetForex,
                      decimal TaxForex,
                      decimal GrossForex,
                      decimal NetLocal,
                      decimal TaxLocal,
                      decimal GrossLocal)> result =
                            new List<(string CompID,
                                      string CompName,
                                      decimal TotalQty,
                                      decimal NetForex,
                                      decimal TaxForex,
                                      decimal GrossForex,
                                      decimal NetLocal,
                                      decimal TaxLocal,
                                      decimal GrossLocal)>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    StringBuilder sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("Select ");
                    sqlQueryBuilder.Append("PCI0.CustomerID, MIN(PCI0.CustomerName) AS CustomerName, SUM(PCII.Quantity) AS TotalQty, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalNetAmount * PCI0.exchangeRate) AS TotalNetForex, SUM(PCI0.TotalTaxAmount * PCI0.exchangeRate) AS TotalTaxForex, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalGrossAmount * PCI0.exchangeRate) AS TotalGrossForex, SUM(PCI0.TotalNetAmount) AS TotalNetLocal, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalTaxAmount) AS TotalTaxLocal, SUM(PCI0.TotalGrossAmount) AS TotalGrossLocal ");
                    sqlQueryBuilder.Append("FROM			P_CustInvoiceItem AS PCII ");
                    sqlQueryBuilder.Append("JOIN            P_CustInvoice AS PCI0 ");
                    sqlQueryBuilder.Append("ON              PCI0.InvoiceID = PCII.InvoiceID ");
                    sqlQueryBuilder.Append("WHERE           PCI0.InvoiceDate >= @DateStart ");
                    sqlQueryBuilder.Append("AND             PCI0.InvoiceDate < DATEADD(D,1,@DateEnd) ");
                    sqlQueryBuilder.Append("AND             PCII.MaterialID IS NOT NULL  ");
                    sqlQueryBuilder.Append("AND             PCII.MaterialID <> '' ");
                    sqlQueryBuilder.Append("GROUP BY        PCI0.CustomerID ");
                    sqlQueryBuilder.Append("ORDER BY        CustomerName ");



                    string sqlQuery = sqlQueryBuilder.ToString();
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@DateStart", SqlDbType.DateTime2).Value = fromDate;
                    sqlCommand.Parameters.Add("@DateEnd", SqlDbType.DateTime2).Value = toDate;
                    //sqlCommand.Parameters.Add("@DateStart", fromDate);

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;

                            string CompID = (rdr["CustomerID"] != DBNull.Value) ? rdr["CustomerID"].ToString() : "";
                            string CompName = (rdr["CustomerName"] != DBNull.Value) ? rdr["CustomerName"].ToString() : "";
                            decimal TotalQty = (rdr["TotalQty"] != DBNull.Value) ? (decimal)rdr["TotalQty"] : 0;
                            decimal NetForex = (rdr["TotalNetForex"] != DBNull.Value) ? (decimal)rdr["TotalNetForex"] : 0;
                            decimal TaxForex = (rdr["TotalTaxForex"] != DBNull.Value) ? (decimal)rdr["TotalTaxForex"] : 0;
                            decimal GrossForex = (rdr["TotalGrossForex"] != DBNull.Value) ? (decimal)rdr["TotalGrossForex"] : 0;
                            decimal NetLocal = (rdr["TotalNetLocal"] != DBNull.Value) ? (decimal)rdr["TotalNetLocal"] : 0;
                            decimal TaxLocal = (rdr["TotalTaxLocal"] != DBNull.Value) ? (decimal)rdr["TotalTaxLocal"] : 0;
                            decimal GrossLocal = (rdr["TotalGrossLocal"] != DBNull.Value) ? (decimal)rdr["TotalGrossLocal"] : 0;


                            result.Add((CompID: CompID, CompName: CompName, TotalQty: TotalQty,
                                        NetForex: NetForex, TaxForex: TaxForex, GrossForex: GrossForex,
                                        NetLocal: NetLocal, TaxLocal: TaxLocal, GrossLocal: GrossLocal));
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;

            }



            // Get Sales Detail per Material Group and Company
            (string? MatGroup, decimal? TotalQty,
            string? UnitCode, decimal? AvgPriceLocal,
            decimal? AvgPriceForex, decimal? TotalPriceLocal,
            decimal? TotalPriceForex) getSalesDetailperMatGroup(string connectionString, DateTime fromDate, DateTime toDate, string CompID, string? MatGroup)

            {

                string? MatGroupVal = null;
                decimal? TotalQty = null;
                string? UnitCode = null;

                decimal? AvgPriceLocal = null;
                decimal? AvgPriceForex = null;
                decimal? TotalPriceLocal = null;
                decimal? TotalPriceForex = null;



                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string spName = "[SP_CalculateSalesDetail]";
                    SqlCommand sqlCommand = new SqlCommand(spName, conn);
                    sqlCommand.CommandType = CommandType.StoredProcedure;



                    sqlCommand.Parameters.Add(new SqlParameter("@DateStart", fromDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@DateEnd", toDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@CustomerID", CompID));
                    sqlCommand.Parameters.Add(new SqlParameter("@MaterialGroup", MatGroup));
                    // sqlCommand.Parameters.Add("@MaterialGroup", SqlDbType.VarChar).Value = "STM-65";
                    // Console.WriteLine(string.Join(",", sqlCommand.Parameters.Cast<SqlParameter>().ToList().Select(p => $"{p.ParameterName}={p.Value}")));



                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //  (string? MatGroup, decimal? TotalQty,
                            //string? UnitCode, decimal? AvgPriceLocal,
                            //decimal? AvgPriceForex, decimal? TotalPriceLocal,
                            //decimal? TotalPriceForex)
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            //result.Add(temp);

                            MatGroupVal = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            TotalQty = (rdr["TotalQuantity"] != DBNull.Value) ? (decimal?)rdr["TotalQuantity"] : null;
                            UnitCode = (rdr["UnitCode"] != DBNull.Value) ? rdr["UnitCode"].ToString() : null;

                            AvgPriceLocal = (rdr["AvgPriceLocal"] != DBNull.Value) ? (decimal?)rdr["AvgPriceLocal"] : null;
                            AvgPriceForex = (rdr["AvgPriceForex"] != DBNull.Value) ? (decimal?)rdr["AvgPriceForex"] : null;
                            TotalPriceLocal = (rdr["TotalPriceLocal"] != DBNull.Value) ? (decimal?)rdr["TotalPriceLocal"] : null;
                            TotalPriceForex = (rdr["TotalPriceForex"] != DBNull.Value) ? (decimal?)rdr["TotalPriceForex"] : null;


                        }
                    }

                    //Console.WriteLine(result);
                    conn.Close();
                }
                (string? MatGroup, decimal? TotalQty,
                 string? UnitCode, decimal? AvgPriceLocal,
                 decimal? AvgPriceForex, decimal? TotalPriceLocal,
                 decimal? TotalPriceForex) result = (MatGroup: MatGroupVal, TotalQty: TotalQty,
                                                     UnitCode: UnitCode, AvgPriceLocal: AvgPriceLocal,
                                                     AvgPriceForex: AvgPriceForex, TotalPriceLocal: TotalPriceLocal,
                                                     TotalPriceForex: TotalPriceForex);
                return result;
            }
            // CompanyName
            // Use Param

            // Set OffGrade Name 
            string offGradeGroupName = "Off Grade";
            DateTime creationTime = DateTime.Now;


            // Starting Data cell
            // Not Header 
            int startingRow = 9;        // Always refer to header
            int startingColumn = 1;     // This refer to Customer Column

            int dataStartRow = startingRow + 2;
            int dataStartColumn = startingColumn;


            // Product group Header, Such AS PR-100, TH-600 etc
            // Starting row of Product Group Header 
            int startingProductGroupHeaderRow = startingRow;
            int startingProductGroupHeaderColumn = -1; // Put after the GeneralDataHeader, Dynamic Location

            // Ending Col -> Bottom Right
            int endingRow = -1;
            int endingColumn = -1;

            // HardCoding
            // XLSX Sheet
            Dictionary<string, IXLWorksheet> workSheet = new Dictionary<string, IXLWorksheet>();
            workSheet[local] = null;
            workSheet[forex] = null;


            // GeneralData ColSize [CustName, TotalQty, Amount, VAT, Total Amount]
            int[] generalDataColSize = new int[] { 40, 15, 18, 18, 18 };
            string[] generalDataText = new string[] { "Customer", "Total Qty", "Amount", "VAT", "Total Amount" };


            // General Product Group 
            // Key -> column text
            // Value -> Column Size
            Dictionary<string, int> generalProdGroup = new Dictionary<string, int>
    {
        {"Qty", 10},
        //{"Total", 15},
        {"Avg Price", 10}
    };

            // Generic Data Number Format
            List<string> genericDataNumFormat = new List<string> { "#,##0", "#,##0.00", "#,##0.00", "#,##0.00" };
            Dictionary<string, string> prodDataNumFormat = new Dictionary<string, string> {
        {"Qty", "#,##0"},
        //{"Total", "#,##0.00"},
        {"Avg Price", "#,##0.000000"}
    };



            // Byte result
            byte[] byteResult = new byte[] { };

            using (XLWorkbook workBook = new XLWorkbook())
            {

                // Generate the Sheet with SheetName
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    // Get Month Name for Sheet
                    string sheetName = String.Format("{0}({1})", getRange(fromDate, toDate), currCode);
                    workSheet[currCode] = workBook.Worksheets.Add(sheetName);
                }




                // Set Table Header Value
                // General Data Header
                int lastGeneralDataHeader = -1;
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    IXLWorksheet workingSheet = workSheet[currCode];
                    // Work from this for header
                    int pointerRow = startingRow;
                    int pointerColumn = startingColumn;

                    // Iterate Through all Header Summary Column

                    for (int i = 0; i < generalDataColSize.Length; i++)
                    {
                        IXLRange summaryHeader = workingSheet.Range(workingSheet.Cell(pointerRow, pointerColumn),
                                                                    workingSheet.Cell(pointerRow + 1, pointerColumn));

                        summaryHeader.Value = generalDataText[i];
                        workingSheet.Column(pointerColumn).Width = currCode != "USD" ? generalDataColSize[i] + 4 : generalDataColSize[i];
                        summaryHeader.Merge();


                        // Border
                        summaryHeader.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        // Aligment
                        summaryHeader.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        summaryHeader.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                        // Move Column Right
                        pointerColumn = pointerColumn + 1;
                    }
                    lastGeneralDataHeader = pointerColumn;
                }


                // Generate Product Group Header Info
                startingProductGroupHeaderColumn = lastGeneralDataHeader;
                Dictionary<string?, (int minCol, int maxCol, Dictionary<string?, int> subCol)> productGroupColInfo = new Dictionary<string?, (int minCol, int maxCol, Dictionary<string?, int> subCol)>();
                //Dictionary<string?, List<String>> productGroupCol = new Dictionary<string?, List<String>>();
                List<string?> productGroupList = getProductGroup(connectionString);

                // IMPORTANT
                //productGroupList.Add(offGradeGroupName);
                int prodColStart = startingProductGroupHeaderColumn;
                foreach (string? productGroupName in productGroupList)
                {
                    // Inside
                    Dictionary<string?, int> subColumn = new Dictionary<string?, int>();
                    int minCol = prodColStart;
                    int maxCol = prodColStart;
                    foreach (string subColKey in generalProdGroup.Keys.ToList())
                    {
                        Console.WriteLine(productGroupName + " - " + subColKey);
                        subColumn[subColKey] = prodColStart;
                        prodColStart = prodColStart + 1;
                    }

                    maxCol = prodColStart - 1;

                    productGroupColInfo[productGroupName] = (minCol: minCol, maxCol: maxCol, subCol: subColumn);
                    //Console.WriteLine(productGroupColInfo[productGroupName].subCol["Qty"]);
                }


                // Set Product Group Header Info in Sheet
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    IXLWorksheet workingSheet = workSheet[currCode];

                    foreach (string prodName in productGroupColInfo.Keys.ToList())
                    {
                        // Product GroupName
                        IXLRange prodNameCol = workingSheet.Range(workingSheet.Cell(startingRow, productGroupColInfo[prodName].minCol),
                                                                   workingSheet.Cell(startingRow, productGroupColInfo[prodName].maxCol));
                        prodNameCol.Value = prodName;
                        prodNameCol.Merge();
                        //Console.WriteLine(workingSheet.MergedRanges.GetIntersectedRanges(workingSheet.Cell(startingRow, productGroupColInfo[prodName].minCol)).FirstOrDefault().ColumnCount());

                        prodNameCol.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                        prodNameCol.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        // Border ?
                        prodNameCol.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        // Now Sub Column
                        // Qty, Total, Avg
                        foreach (string subColKey in productGroupColInfo[prodName].subCol.Keys.ToList<string>())
                        {
                            IXLCell subColCell = workingSheet.Cell(startingRow + 1, productGroupColInfo[prodName].subCol[subColKey]);

                            // Text
                            subColCell.Value = subColKey;

                            // Alignment n WIdth
                            subColCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            workingSheet.Column(productGroupColInfo[prodName].subCol[subColKey]).Width = currCode != "USD" ? generalProdGroup[subColKey] + 4 : generalProdGroup[subColKey];


                            subColCell.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        }


                    }


                }

                // Get Generic Data, Qty, VAT, Net, Gross, 
                List<(string CompID,
                      string CompName,
                      decimal TotalQty,
                      decimal NetForex,
                      decimal TaxForex,
                      decimal GrossForex,
                      decimal NetLocal,
                      decimal TaxLocal,
                      decimal GrossLocal)> genericSales = getSalesDetailData(connectionString, fromDate, toDate);

                // Contain current row -> used
                int dataIndexRow = dataStartRow;

                // Iterate thorough each company
                foreach ((string CompID,
                          string CompName,
                          decimal TotalQty,
                          decimal NetForex,
                          decimal TaxForex,
                          decimal GrossForex,
                          decimal NetLocal,
                          decimal TaxLocal,
                          decimal GrossLocal) salesSummary in genericSales)
                {

                    // Generic Data
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        // Iterate through cell
                        // Work from this for header
                        int pointerRow = dataIndexRow;
                        int pointerColumn = startingColumn;

                        // Data Cell
                        IXLCell custNameCell = workingSheet.Cell(pointerRow, startingColumn);
                        IXLCell ttlQtyCell = workingSheet.Cell(pointerRow, startingColumn + 1);
                        IXLCell ttlNetCell = workingSheet.Cell(pointerRow, startingColumn + 2);
                        IXLCell ttlTaxCell = workingSheet.Cell(pointerRow, startingColumn + 3);
                        IXLCell ttlGrsCell = workingSheet.Cell(pointerRow, startingColumn + 4);

                        // Fill the Data
                        custNameCell.Value = salesSummary.CompName;
                        ttlQtyCell.Value = salesSummary.TotalQty;

                        // For Spesific Data, local and forex spesific
                        if (currCode.Equals(local))
                        {
                            // Local currency
                            ttlNetCell.Value = salesSummary.NetLocal;
                            ttlTaxCell.Value = salesSummary.TaxLocal;
                            ttlGrsCell.Value = salesSummary.GrossLocal;

                        }
                        else
                        {
                            // Forex Currency
                            ttlNetCell.Value = salesSummary.NetForex;
                            ttlTaxCell.Value = salesSummary.TaxForex;
                            ttlGrsCell.Value = salesSummary.GrossForex;
                        }

                        // Set Number format
                        ttlQtyCell.Style.NumberFormat.Format = genericDataNumFormat[0];
                        ttlNetCell.Style.NumberFormat.Format = genericDataNumFormat[1];
                        ttlTaxCell.Style.NumberFormat.Format = genericDataNumFormat[2];
                        ttlGrsCell.Style.NumberFormat.Format = genericDataNumFormat[3];


                        ttlQtyCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlNetCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlTaxCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlGrsCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                    }
                    // Iterate through all productGroup
                    foreach (string? prodGroupName in productGroupColInfo.Keys.ToList())
                    {
                        string? mg = prodGroupName == offGradeGroupName ? "PVC OFF-Grade" : prodGroupName;
                        (string? MatGroup, decimal? TotalQty,
                         string? UnitCode, decimal? AvgPriceLocal,
                         decimal? AvgPriceForex, decimal? TotalPriceLocal,
                         decimal? TotalPriceForex) result =
                         getSalesDetailperMatGroup(connectionString: connectionString, fromDate: fromDate, toDate: toDate, CompID: salesSummary.CompID, MatGroup: mg);


                        foreach (string currCode in workSheet.Keys.ToList())
                        {
                            // Get the sheet
                            IXLWorksheet workingSheet = workSheet[currCode];

                            // Iterate thorough subcol
                            //Console.WriteLine("Qty", prodGroupName);

                            foreach (string colName in productGroupColInfo[prodGroupName].subCol.Keys.ToList())
                            {
                                IXLCell currCell = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodGroupName].subCol[colName]);

                                if (colName.Equals("Qty"))
                                {
                                    currCell.Value = result.TotalQty;
                                }
                                else if (colName.Equals("Total"))
                                {
                                    currCell.Value = currCode == local ? result.TotalPriceLocal : result.TotalPriceForex;
                                }
                                else if (colName.Equals("Avg Price"))
                                {
                                    currCell.Value = currCode == local ? result.AvgPriceLocal : result.AvgPriceForex;
                                }


                                currCell.Style.NumberFormat.Format = currCode != "USD" ? "#,##0.00" : prodDataNumFormat[colName];
                                currCell.Style
                                        .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                            }

                        }
                    }





                    dataIndexRow = dataIndexRow + 1;

                }



                // Now total Generic Data
                for (int i = 1; i < lastGeneralDataHeader; i++)
                {
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        // Value
                        IXLCell currCell = workingSheet.Cell(dataIndexRow, i);
                        if (i == 1)
                        {
                            currCell.Value = "Total";

                        }
                        else
                        {
                            string colLetter = currCell.WorksheetColumn().ColumnLetter();
                            currCell.FormulaA1 = String.Format("=SUM({0}{1}:{2}{3})", colLetter, dataStartRow, colLetter, dataIndexRow - 1);
                            currCell.Style.NumberFormat.Format = genericDataNumFormat[i - 2];
                        }
                        currCell.Style.Font.Bold = true;
                        currCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Medium)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Medium)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                    }
                }



                // Get Right Most -> col in INT
                int lastCol = -1;

                // For GroupProduct Info Calculation
                foreach (string prodName in productGroupColInfo.Keys.ToList())
                {
                    // Iterate through this

                    //
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        foreach (string subColName in productGroupColInfo[prodName].subCol.Keys.ToList())
                        {

                            // Value
                            IXLCell currCell = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName]);

                            lastCol = currCell.WorksheetColumn().ColumnNumber();
                            if (subColName.Equals("Avg Price"))
                            {

                                string qtyName = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - (productGroupColInfo[prodName].subCol.ToList().Count - 1))
                                                              .WorksheetColumn().ColumnLetter() + (dataIndexRow - 1).ToString();
                                string ttlName = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - (productGroupColInfo[prodName].subCol.ToList().Count - 2))
                                                              .WorksheetColumn().ColumnLetter() + (dataIndexRow - 1).ToString();
                                string avgName = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName])
                                                              .WorksheetColumn().ColumnLetter() + (dataIndexRow - 1).ToString();

                                string qtyStart = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - (productGroupColInfo[prodName].subCol.ToList().Count - 1))
                                                              .WorksheetColumn().ColumnLetter() + dataStartRow;

                                string avgStart = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName])
                                      .WorksheetColumn().ColumnLetter() + dataStartRow;

                                string qtyCheck = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - (productGroupColInfo[prodName].subCol.ToList().Count - 1))
                                                              .WorksheetColumn().ColumnLetter() + (dataIndexRow).ToString();
                                // dataStartRow
                                // =SUMPRODUCT(H11:H72, I11:I72)/SUM(H11:H72)
                                // =IF(P73 = 0, 0, SUMPRODUCT(P73, Q73)/SUM(P73))
                                string cFA = String.Format("=IF({4} <= 0, 0, SUMPRODUCT({2}:{0}, {3}:{1})/SUM({3}:{0}))", qtyName, avgName, qtyStart, avgStart, qtyCheck);
                                //string cellFormulaAvg = String.Format("=IF({1} > 0,{0}/{1}, 0)", ttlName, qtyName, qtyName);
                                currCell.FormulaA1 = cFA;


                            }
                            else
                            {
                                string colLetter = currCell.WorksheetColumn().ColumnLetter();
                                currCell.FormulaA1 = String.Format("=IF(SUM({0}{1}:{2}{3}) = 0, 0, SUM({0}{1}:{2}{3}))", colLetter, dataStartRow, colLetter, dataIndexRow - 1);
                            }
                            currCell.Style.Font.Bold = true;
                            currCell.Style.NumberFormat.Format = prodDataNumFormat[subColName];
                            currCell.Style.NumberFormat.Format = subColName == "Avg Price" && currCode != "USD" ? "#,##0.00" : prodDataNumFormat[subColName];

                            currCell.Style
                                    .Border.SetTopBorder(XLBorderStyleValues.Medium)
                                    .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                    .Border.SetBottomBorder(XLBorderStyleValues.Medium)
                                    .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        }
                    }


                }

                // Clear Empty Group
                //Console.WriteLine(showEmptyGroup);
                //if (!showEmptyGroup)
                //{
                //	for (int i = lastCol; i >= 1; i--)
                //	{
                //		foreach (string currCode in workSheet.Keys.ToList())
                //		{
                //			// Get the sheet
                //			IXLWorksheet workingSheet = workSheet[currCode];

                //			// Value CELL
                //			IXLCell currCell = workingSheet.Cell(dataIndexRow, i);

                //			decimal? val = null;
                //                  //Console.WriteLine("*" + val);
                //                  bool success = currCell.TryGetValue<decimal?>(out val);
                //			if (success)
                //			{
                //                      //Console.WriteLine("BAm ;" + dataIndexRow + "," + currCell.WorksheetColumn().ColumnNumber());
                //                      //Console.WriteLine(val);
                //                      decimal temp = success ? val.HasValue ? val.Value : 0 : 0;
                //				if (temp == 0)
                //				{
                //                          //Console.WriteLine("Bang ;" + dataIndexRow +"," +currCell.WorksheetColumn().ColumnNumber());
                //					workingSheet.Column(currCell.WorksheetColumn().ColumnNumber()).Delete();
                //				}
                //			}
                //		}
                //	}
                //}

                // Get Column to Delete
                List<int> columnToDelete = new List<int>();

                if (!showEmptyGroup)
                {

                    // Get Column to Kill
                    for (int i = 1; i <= lastCol; i++)
                    {
                        IXLWorksheet workingSheet = workSheet[workSheet.Keys.ToList().FirstOrDefault()];

                        // Value Cell
                        IXLCell currCell2 = workingSheet.Cell(dataIndexRow, i);
                        Console.WriteLine("Bang : " + dataIndexRow + ", " + i + "[Val]");
                        Console.WriteLine(currCell2.FormulaA1);

                        decimal? cellValue = null;
                        bool isValidDecimal = currCell2.TryGetValue<decimal?>(out cellValue);
                        Console.WriteLine("CVal" + cellValue);
                        if (isValidDecimal)
                        {
                            decimal temp = isValidDecimal ? cellValue.HasValue ? cellValue.Value : 0 : 0;
                            Console.WriteLine(temp);
                            if (temp <= 0)
                            {
                                columnToDelete.Add(currCell2.WorksheetColumn().ColumnNumber());
                                columnToDelete.Add(currCell2.WorksheetColumn().ColumnNumber() + 1);
                            }

                        }
                    }
                }

                // Sort Descending
                columnToDelete.Sort((x, y) => y.CompareTo(x));
                Console.WriteLine(string.Join(",", columnToDelete));

                if (columnToDelete.Count > 0 && !showEmptyGroup)
                {
                    foreach (int colNum in columnToDelete)
                    {
                        foreach (string currCode in workSheet.Keys.ToList())
                        {
                            // Get the sheet
                            IXLWorksheet workingSheet = workSheet[currCode];

                            workingSheet.Column(colNum).Delete();
                        }


                    }


                }



                // Lastly
                // Header data -> Title, period, created on, etc
                foreach (string currCode in workSheet.Keys.ToList())
                {

                    IXLWorksheet workingSheet = workSheet[currCode];
                    //workSheet[currCode].Column(1).Width = 40;
                    workingSheet.Cell(1, 1).Value = companyName;

                    //workingSheet.Cell(1, 1).Style.Font.FontSize = 14;
                    //workingSheet.Cell(1, 1).Style.Font.Bold = true;

                    workingSheet.Cell(1, 1).Style
                            .Font.SetFontSize(14)
                            .Font.SetBold(true);


                    workingSheet.Range(workingSheet.Cell(1, 1), workingSheet.Cell(1, 3)).Merge();

                    IXLRange sheetTitle = workingSheet.Range(workingSheet.Cell(3, 1), workingSheet.Cell(3, 3));
                    sheetTitle.Value = String.Format("Sales Report ({0})", currCode);
                    sheetTitle.Merge();

                    IXLRange sheetPeriod = workingSheet.Range(workingSheet.Cell(4, 1), workingSheet.Cell(4, 3));
                    sheetPeriod.Value = String.Format("Periode : {0} s/d {1}", fromDate.ToString("dd MMM yyyy"), toDate.ToString("dd MMM yyyy"));
                    sheetPeriod.Merge();

                    IXLRange sheetCreationTime = workingSheet.Range(workingSheet.Cell(5, 1), workingSheet.Cell(5, 3));
                    sheetCreationTime.Value = String.Format("Created On :  {0}", creationTime.ToString("dd/MM/yyyy HH:mm:ss"));
                    sheetCreationTime.Merge();

                }



                using (MemoryStream excelByteStream = new MemoryStream())
                {
                    workBook.SaveAs(excelByteStream);
                    byteResult = excelByteStream.ToArray();
                }

            }


            return byteResult;
        }


        public static async Task<byte[]> generateSalesDetailReportV2_0(string connectionString, DateTime fromDate, DateTime toDate,
                                string companyName = "PT. Standard Toyo Polymer", bool showEmptyGroup = true,
                                string local = "IDR", string forex = "USD")
        {


            string getRange(DateTime fromDate, DateTime toDate)
            {
                bool isToDateEndofMonh = DateTime.DaysInMonth(toDate.Year, toDate.Month) == toDate.Day;
                bool isDateSameMonth = fromDate.Year == toDate.Year && fromDate.Month == toDate.Month;
                bool isFromDateStartofMonth = fromDate.Day == 1;


                // Range 1 month
                if (isDateSameMonth && isDateSameMonth && isFromDateStartofMonth)
                {
                    return fromDate.ToString("MMMM") + " - Sales Report ";
                }
                else
                {
                    return "Sales Report ";
                    //return fromDate.ToString("ddMMyy") + " - " + toDate.ToString("ddMMyy") + " - Sales Report";
                }
            }

            // Get Product group from db
            List<String?> getProductGroup(string connectionString)
            {

                List<String?> result = new List<String?>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string sqlQuery = "SELECT MaterialGroup " +
                                       "FROM tbProductGroupMaster " +
                                       "GROUP BY MaterialGroup " +
                                       "ORDER BY MaterialGroup;";
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            result.Add(temp);
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;



            }

            // Used SP to get value of a spesific material group value
            List<(string CompID, string CompName, decimal TotalQty, decimal NetForex, decimal TaxForex, decimal GrossForex
                , decimal NetLocal, decimal TaxLocal, decimal GrossLocal)> getSalesDetailData(string connectionString, DateTime fromDate, DateTime toDate)
            {

                List<(string CompID,
                      string CompName,
                      decimal TotalQty,
                      decimal NetForex,
                      decimal TaxForex,
                      decimal GrossForex,
                      decimal NetLocal,
                      decimal TaxLocal,
                      decimal GrossLocal)> result =
                            new List<(string CompID,
                                      string CompName,
                                      decimal TotalQty,
                                      decimal NetForex,
                                      decimal TaxForex,
                                      decimal GrossForex,
                                      decimal NetLocal,
                                      decimal TaxLocal,
                                      decimal GrossLocal)>();
                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    StringBuilder sqlQueryBuilder = new StringBuilder();
                    sqlQueryBuilder.Append("Select ");
                    sqlQueryBuilder.Append("PCI0.CustomerID, MIN(PCI0.CustomerName) AS CustomerName, SUM(PCII.Quantity) AS TotalQty, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalNetAmount * PCI0.exchangeRate) AS TotalNetForex, SUM(PCI0.TotalTaxAmount * PCI0.exchangeRate) AS TotalTaxForex, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalGrossAmount * PCI0.exchangeRate) AS TotalGrossForex, SUM(PCI0.TotalNetAmount) AS TotalNetLocal, ");
                    sqlQueryBuilder.Append("SUM(PCI0.TotalTaxAmount) AS TotalTaxLocal, SUM(PCI0.TotalGrossAmount) AS TotalGrossLocal ");
                    sqlQueryBuilder.Append("FROM			P_CustInvoiceItem AS PCII ");
                    sqlQueryBuilder.Append("JOIN            P_CustInvoice AS PCI0 ");
                    sqlQueryBuilder.Append("ON              PCI0.InvoiceID = PCII.InvoiceID ");
                    sqlQueryBuilder.Append("WHERE           PCI0.InvoiceDate >= @DateStart ");
                    sqlQueryBuilder.Append("AND             PCI0.InvoiceDate < DATEADD(\"D\",1,@DateEnd) ");
                    sqlQueryBuilder.Append("GROUP BY        PCI0.CustomerID ");
                    sqlQueryBuilder.Append("ORDER BY        CustomerName ");



                    string sqlQuery = sqlQueryBuilder.ToString();
                    SqlCommand sqlCommand = new SqlCommand(sqlQuery, conn);
                    sqlCommand.CommandType = CommandType.Text;
                    sqlCommand.Parameters.Add("@DateStart", SqlDbType.DateTime2).Value = fromDate;
                    sqlCommand.Parameters.Add("@DateEnd", SqlDbType.DateTime2).Value = toDate;
                    //sqlCommand.Parameters.Add("@DateStart", fromDate);

                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;

                            string CompID = (rdr["CustomerID"] != DBNull.Value) ? rdr["CustomerID"].ToString() : "";
                            string CompName = (rdr["CustomerName"] != DBNull.Value) ? rdr["CustomerName"].ToString() : "";
                            decimal TotalQty = (rdr["TotalQty"] != DBNull.Value) ? (decimal)rdr["TotalQty"] : 0;
                            decimal NetForex = (rdr["TotalNetForex"] != DBNull.Value) ? (decimal)rdr["TotalNetForex"] : 0;
                            decimal TaxForex = (rdr["TotalTaxForex"] != DBNull.Value) ? (decimal)rdr["TotalTaxForex"] : 0;
                            decimal GrossForex = (rdr["TotalGrossForex"] != DBNull.Value) ? (decimal)rdr["TotalGrossForex"] : 0;
                            decimal NetLocal = (rdr["TotalNetLocal"] != DBNull.Value) ? (decimal)rdr["TotalNetLocal"] : 0;
                            decimal TaxLocal = (rdr["TotalTaxLocal"] != DBNull.Value) ? (decimal)rdr["TotalTaxLocal"] : 0;
                            decimal GrossLocal = (rdr["TotalGrossLocal"] != DBNull.Value) ? (decimal)rdr["TotalGrossLocal"] : 0;


                            result.Add((CompID: CompID, CompName: CompName, TotalQty: TotalQty,
                                        NetForex: NetForex, TaxForex: TaxForex, GrossForex: GrossForex,
                                        NetLocal: NetLocal, TaxLocal: TaxLocal, GrossLocal: GrossLocal));
                        }
                    }


                    //Console.WriteLine(result);
                    conn.Close();
                }

                return result;

            }



            // Get Sales Detail per Material Group and Company
            (string? MatGroup, decimal? TotalQty,
            string? UnitCode, decimal? AvgPriceLocal,
            decimal? AvgPriceForex, decimal? TotalPriceLocal,
            decimal? TotalPriceForex) getSalesDetailperMatGroup(string connectionString, DateTime fromDate, DateTime toDate, string CompID, string? MatGroup)

            {

                string? MatGroupVal = null;
                decimal? TotalQty = null;
                string? UnitCode = null;

                decimal? AvgPriceLocal = null;
                decimal? AvgPriceForex = null;
                decimal? TotalPriceLocal = null;
                decimal? TotalPriceForex = null;



                using (SqlConnection conn = new SqlConnection(connectionString: connectionString))
                {
                    //'2024/01/06', '20NM'
                    conn.Open();

                    string spName = "[SP_CalculateSalesDetail]";
                    SqlCommand sqlCommand = new SqlCommand(spName, conn);
                    sqlCommand.CommandType = CommandType.StoredProcedure;



                    sqlCommand.Parameters.Add(new SqlParameter("@DateStart", fromDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@DateEnd", toDate));
                    sqlCommand.Parameters.Add(new SqlParameter("@CustomerID", CompID));
                    sqlCommand.Parameters.Add(new SqlParameter("@MaterialGroup", MatGroup));
                    // sqlCommand.Parameters.Add("@MaterialGroup", SqlDbType.VarChar).Value = "STM-65";
                    // Console.WriteLine(string.Join(",", sqlCommand.Parameters.Cast<SqlParameter>().ToList().Select(p => $"{p.ParameterName}={p.Value}")));



                    using (SqlDataReader rdr = sqlCommand.ExecuteReader())
                    {
                        // iterate through results, printing each to console
                        while (rdr.Read())
                        {
                            //  (string? MatGroup, decimal? TotalQty,
                            //string? UnitCode, decimal? AvgPriceLocal,
                            //decimal? AvgPriceForex, decimal? TotalPriceLocal,
                            //decimal? TotalPriceForex)
                            //Console.WriteLine(rdr.HasRows);
                            //string? temp = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            //result.Add(temp);

                            MatGroupVal = (rdr["MaterialGroup"] != DBNull.Value) ? rdr["MaterialGroup"].ToString() : null;
                            TotalQty = (rdr["TotalQuantity"] != DBNull.Value) ? (decimal?)rdr["TotalQuantity"] : null;
                            UnitCode = (rdr["UnitCode"] != DBNull.Value) ? rdr["UnitCode"].ToString() : null;

                            AvgPriceLocal = (rdr["AvgPriceLocal"] != DBNull.Value) ? (decimal?)rdr["AvgPriceLocal"] : null;
                            AvgPriceForex = (rdr["AvgPriceForex"] != DBNull.Value) ? (decimal?)rdr["AvgPriceForex"] : null;
                            TotalPriceLocal = (rdr["TotalPriceLocal"] != DBNull.Value) ? (decimal?)rdr["TotalPriceLocal"] : null;
                            TotalPriceForex = (rdr["TotalPriceForex"] != DBNull.Value) ? (decimal?)rdr["TotalPriceForex"] : null;


                        }
                    }

                    //Console.WriteLine(result);
                    conn.Close();
                }
                (string? MatGroup, decimal? TotalQty,
                 string? UnitCode, decimal? AvgPriceLocal,
                 decimal? AvgPriceForex, decimal? TotalPriceLocal,
                 decimal? TotalPriceForex) result = (MatGroup: MatGroupVal, TotalQty: TotalQty,
                                                     UnitCode: UnitCode, AvgPriceLocal: AvgPriceLocal,
                                                     AvgPriceForex: AvgPriceForex, TotalPriceLocal: TotalPriceLocal,
                                                     TotalPriceForex: TotalPriceForex);
                return result;
            }
            // CompanyName
            // Use Param

            // Set OffGrade Name 
            string offGradeGroupName = "Off Grade";
            DateTime creationTime = DateTime.Now;


            // Starting Data cell
            // Not Header 
            int startingRow = 9;        // Always refer to header
            int startingColumn = 1;     // This refer to Customer Column

            int dataStartRow = startingRow + 2;
            int dataStartColumn = startingColumn;


            // Product group Header, Such AS PR-100, TH-600 etc
            // Starting row of Product Group Header 
            int startingProductGroupHeaderRow = startingRow;
            int startingProductGroupHeaderColumn = -1; // Put after the GeneralDataHeader, Dynamic Location

            // Ending Col -> Bottom Right
            int endingRow = -1;
            int endingColumn = -1;

            // HardCoding
            // XLSX Sheet
            Dictionary<string, IXLWorksheet> workSheet = new Dictionary<string, IXLWorksheet>();
            workSheet[local] = null;
            workSheet[forex] = null;


            // GeneralData ColSize [CustName, TotalQty, Amount, VAT, Total Amount]
            int[] generalDataColSize = new int[] { 40, 15, 18, 18, 18 };
            string[] generalDataText = new string[] { "Customer", "Total Qty", "Amount", "VAT", "Total Amount" };


            // General Product Group 
            // Key -> column text
            // Value -> Column Size
            Dictionary<string, int> generalProdGroup = new Dictionary<string, int>
            {
                {"Qty", 10},
                {"Total", 15},
                {"Avg Price", 10}
            };

            // Generic Data Number Format
            List<string> genericDataNumFormat = new List<string> { "#,##0", "#,##0.00", "#,##0.00", "#,##0.00" };
            Dictionary<string, string> prodDataNumFormat = new Dictionary<string, string> {
                {"Qty", "#,##0"},
                {"Total", "#,##0.00"},
                {"Avg Price", "#,##0.000000"}
            };



            // Byte result
            byte[] byteResult = new byte[] { };

            using (XLWorkbook workBook = new XLWorkbook())
            {

                // Generate the Sheet with SheetName
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    // Get Month Name for Sheet
                    string sheetName = String.Format("{0}({1})", getRange(fromDate, toDate), currCode);
                    workSheet[currCode] = workBook.Worksheets.Add(sheetName);
                }




                // Set Table Header Value
                // General Data Header
                int lastGeneralDataHeader = -1;
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    IXLWorksheet workingSheet = workSheet[currCode];
                    // Work from this for header
                    int pointerRow = startingRow;
                    int pointerColumn = startingColumn;

                    // Iterate Through all Header Summary Column

                    for (int i = 0; i < generalDataColSize.Length; i++)
                    {
                        IXLRange summaryHeader = workingSheet.Range(workingSheet.Cell(pointerRow, pointerColumn),
                                                                    workingSheet.Cell(pointerRow + 1, pointerColumn));

                        summaryHeader.Value = generalDataText[i];
                        workingSheet.Column(pointerColumn).Width = currCode != "USD" ? generalDataColSize[i] + 4 : generalDataColSize[i];
                        summaryHeader.Merge();


                        // Border
                        summaryHeader.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        // Aligment
                        summaryHeader.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        summaryHeader.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);

                        // Move Column Right
                        pointerColumn = pointerColumn + 1;
                    }
                    lastGeneralDataHeader = pointerColumn;
                }


                // Generate Product Group Header Info
                startingProductGroupHeaderColumn = lastGeneralDataHeader;
                Dictionary<string?, (int minCol, int maxCol, Dictionary<string?, int> subCol)> productGroupColInfo = new Dictionary<string?, (int minCol, int maxCol, Dictionary<string?, int> subCol)>();
                //Dictionary<string?, List<String>> productGroupCol = new Dictionary<string?, List<String>>();
                List<string?> productGroupList = getProductGroup(connectionString);
                productGroupList.Add(offGradeGroupName);
                int prodColStart = startingProductGroupHeaderColumn;
                foreach (string? productGroupName in productGroupList)
                {
                    // Inside
                    Dictionary<string?, int> subColumn = new Dictionary<string?, int>();
                    int minCol = prodColStart;
                    int maxCol = prodColStart;
                    foreach (string subColKey in generalProdGroup.Keys.ToList())
                    {
                        subColumn[subColKey] = prodColStart;
                        prodColStart = prodColStart + 1;
                    }
                    maxCol = prodColStart - 1;

                    productGroupColInfo[productGroupName] = (minCol: minCol, maxCol: maxCol, subCol: subColumn);
                    //Console.WriteLine(productGroupColInfo[productGroupName].subCol["Qty"]);
                }


                // Set Product Group Header Info in Sheet
                foreach (string currCode in workSheet.Keys.ToList())
                {
                    IXLWorksheet workingSheet = workSheet[currCode];

                    foreach (string prodName in productGroupColInfo.Keys.ToList())
                    {
                        // Product GroupName
                        IXLRange prodNameCol = workingSheet.Range(workingSheet.Cell(startingRow, productGroupColInfo[prodName].minCol),
                                                                   workingSheet.Cell(startingRow, productGroupColInfo[prodName].maxCol));
                        prodNameCol.Value = prodName;
                        prodNameCol.Merge();
                        prodNameCol.Style.Alignment.SetVertical(XLAlignmentVerticalValues.Center);
                        prodNameCol.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                        // Border ?
                        prodNameCol.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        // Now Sub Column
                        // Qty, Total, Avg
                        foreach (string subColKey in productGroupColInfo[prodName].subCol.Keys.ToList<string>())
                        {
                            IXLCell subColCell = workingSheet.Cell(startingRow + 1, productGroupColInfo[prodName].subCol[subColKey]);

                            // Text
                            subColCell.Value = subColKey;

                            // Alignment n WIdth
                            subColCell.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                            workingSheet.Column(productGroupColInfo[prodName].subCol[subColKey]).Width = currCode != "USD" ? generalProdGroup[subColKey] + 4 : generalProdGroup[subColKey];


                            subColCell.Style
                            .Border.SetTopBorder(XLBorderStyleValues.Thin)
                            .Border.SetRightBorder(XLBorderStyleValues.Thin)
                            .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                            .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                        }


                    }


                }

                // Get Generic Data, Qty, VAT, Net, Gross, 
                List<(string CompID,
                      string CompName,
                      decimal TotalQty,
                      decimal NetForex,
                      decimal TaxForex,
                      decimal GrossForex,
                      decimal NetLocal,
                      decimal TaxLocal,
                      decimal GrossLocal)> genericSales = getSalesDetailData(connectionString, fromDate, toDate);

                // Contain current row -> used
                int dataIndexRow = dataStartRow;

                // Iterate thorough each company
                foreach ((string CompID,
                          string CompName,
                          decimal TotalQty,
                          decimal NetForex,
                          decimal TaxForex,
                          decimal GrossForex,
                          decimal NetLocal,
                          decimal TaxLocal,
                          decimal GrossLocal) salesSummary in genericSales)
                {

                    // Generic Data
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        // Iterate through cell
                        // Work from this for header
                        int pointerRow = dataIndexRow;
                        int pointerColumn = startingColumn;

                        // Data Cell
                        IXLCell custNameCell = workingSheet.Cell(pointerRow, startingColumn);
                        IXLCell ttlQtyCell = workingSheet.Cell(pointerRow, startingColumn + 1);
                        IXLCell ttlNetCell = workingSheet.Cell(pointerRow, startingColumn + 2);
                        IXLCell ttlTaxCell = workingSheet.Cell(pointerRow, startingColumn + 3);
                        IXLCell ttlGrsCell = workingSheet.Cell(pointerRow, startingColumn + 4);

                        // Fill the Data
                        custNameCell.Value = salesSummary.CompName;
                        ttlQtyCell.Value = salesSummary.TotalQty;

                        // For Spesific Data, local and forex spesific
                        if (currCode.Equals(local))
                        {
                            // Local currency
                            ttlNetCell.Value = salesSummary.NetLocal;
                            ttlTaxCell.Value = salesSummary.TaxLocal;
                            ttlGrsCell.Value = salesSummary.GrossLocal;

                        }
                        else
                        {
                            // Forex Currency
                            ttlNetCell.Value = salesSummary.NetForex;
                            ttlTaxCell.Value = salesSummary.TaxForex;
                            ttlGrsCell.Value = salesSummary.GrossForex;
                        }

                        // Set Number format
                        ttlQtyCell.Style.NumberFormat.Format = genericDataNumFormat[0];
                        ttlNetCell.Style.NumberFormat.Format = genericDataNumFormat[1];
                        ttlTaxCell.Style.NumberFormat.Format = genericDataNumFormat[2];
                        ttlGrsCell.Style.NumberFormat.Format = genericDataNumFormat[3];


                        ttlQtyCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlNetCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlTaxCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        ttlGrsCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                    }
                    // Iterate through all productGroup
                    foreach (string? prodGroupName in productGroupColInfo.Keys.ToList())
                    {
                        string? mg = prodGroupName == offGradeGroupName ? "PVC OFF-Grade" : prodGroupName;
                        (string? MatGroup, decimal? TotalQty,
                         string? UnitCode, decimal? AvgPriceLocal,
                         decimal? AvgPriceForex, decimal? TotalPriceLocal,
                         decimal? TotalPriceForex) result =
                         getSalesDetailperMatGroup(connectionString: connectionString, fromDate: fromDate, toDate: toDate, CompID: salesSummary.CompID, MatGroup: mg);


                        foreach (string currCode in workSheet.Keys.ToList())
                        {
                            // Get the sheet
                            IXLWorksheet workingSheet = workSheet[currCode];

                            // Iterate thorough subcol
                            //Console.WriteLine("Qty", prodGroupName);

                            foreach (string colName in productGroupColInfo[prodGroupName].subCol.Keys.ToList())
                            {
                                IXLCell currCell = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodGroupName].subCol[colName]);

                                if (colName.Equals("Qty"))
                                {
                                    currCell.Value = result.TotalQty;
                                }
                                else if (colName.Equals("Total"))
                                {
                                    currCell.Value = currCode == local ? result.TotalPriceLocal : result.TotalPriceForex;
                                }
                                else if (colName.Equals("Avg Price"))
                                {
                                    currCell.Value = currCode == local ? result.AvgPriceLocal : result.AvgPriceForex;
                                }


                                currCell.Style.NumberFormat.Format = currCode != "USD" ? "#,##0.00" : prodDataNumFormat[colName];
                                currCell.Style
                                        .Border.SetTopBorder(XLBorderStyleValues.Thin)
                                        .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                        .Border.SetBottomBorder(XLBorderStyleValues.Thin)
                                        .Border.SetLeftBorder(XLBorderStyleValues.Thin);

                            }

                        }
                    }





                    dataIndexRow = dataIndexRow + 1;

                }



                // Now total Generic Data
                for (int i = 1; i < lastGeneralDataHeader; i++)
                {
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        // Value
                        IXLCell currCell = workingSheet.Cell(dataIndexRow, i);
                        if (i == 1)
                        {
                            currCell.Value = "Total";

                        }
                        else
                        {
                            string colLetter = currCell.WorksheetColumn().ColumnLetter();
                            currCell.FormulaA1 = String.Format("=SUM({0}{1}:{2}{3})", colLetter, dataStartRow, colLetter, dataIndexRow - 1);
                            currCell.Style.NumberFormat.Format = genericDataNumFormat[i - 2];
                        }
                        currCell.Style.Font.Bold = true;
                        currCell.Style
                                .Border.SetTopBorder(XLBorderStyleValues.Medium)
                                .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                .Border.SetBottomBorder(XLBorderStyleValues.Medium)
                                .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                    }
                }

                // For GroupProduct Info Calculation
                foreach (string prodName in productGroupColInfo.Keys.ToList())
                {
                    // Iterate through this

                    //
                    foreach (string currCode in workSheet.Keys.ToList())
                    {
                        // Get the sheet
                        IXLWorksheet workingSheet = workSheet[currCode];

                        foreach (string subColName in productGroupColInfo[prodName].subCol.Keys.ToList())
                        {
                            // Value
                            IXLCell currCell = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName]);
                            if (subColName.Equals("Avg Price"))
                            {
                                string qtyName = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - 2)
                                                              .WorksheetColumn().ColumnLetter() + dataIndexRow.ToString();
                                string ttlName = workingSheet.Cell(dataIndexRow, productGroupColInfo[prodName].subCol[subColName] - 1)
                                                              .WorksheetColumn().ColumnLetter() + dataIndexRow.ToString();
                                string cellFormulaAvg = String.Format("=IF({2} > 0,{0}/{1}, 0)", ttlName, qtyName, qtyName);
                                currCell.FormulaA1 = cellFormulaAvg;


                            }
                            else
                            {
                                string colLetter = currCell.WorksheetColumn().ColumnLetter();
                                currCell.FormulaA1 = String.Format("=SUM({0}{1}:{2}{3})", colLetter, dataStartRow, colLetter, dataIndexRow - 1);
                            }
                            currCell.Style.Font.Bold = true;
                            currCell.Style.NumberFormat.Format = prodDataNumFormat[subColName];
                            currCell.Style.NumberFormat.Format = subColName == "Avg Price" && currCode != "USD" ? "#,##0.00" : prodDataNumFormat[subColName];

                            currCell.Style
                                    .Border.SetTopBorder(XLBorderStyleValues.Medium)
                                    .Border.SetRightBorder(XLBorderStyleValues.Thin)
                                    .Border.SetBottomBorder(XLBorderStyleValues.Medium)
                                    .Border.SetLeftBorder(XLBorderStyleValues.Thin);
                        }
                    }


                }




                // Lastly
                // Header data -> Title, period, created on, etc
                foreach (string currCode in workSheet.Keys.ToList())
                {

                    IXLWorksheet workingSheet = workSheet[currCode];
                    //workSheet[currCode].Column(1).Width = 40;
                    workingSheet.Cell(1, 1).Value = companyName;

                    //workingSheet.Cell(1, 1).Style.Font.FontSize = 14;
                    //workingSheet.Cell(1, 1).Style.Font.Bold = true;

                    workingSheet.Cell(1, 1).Style
                            .Font.SetFontSize(14)
                            .Font.SetBold(true);


                    workingSheet.Range(workingSheet.Cell(1, 1), workingSheet.Cell(1, 3)).Merge();

                    IXLRange sheetTitle = workingSheet.Range(workingSheet.Cell(3, 1), workingSheet.Cell(3, 3));
                    sheetTitle.Value = String.Format("Sales Report ({0})", currCode);
                    sheetTitle.Merge();

                    IXLRange sheetPeriod = workingSheet.Range(workingSheet.Cell(4, 1), workingSheet.Cell(4, 3));
                    sheetPeriod.Value = String.Format("Periode : {0} s/d {1}", fromDate.ToString("dd MMM yyyy"), toDate.ToString("dd MMM yyyy"));
                    sheetPeriod.Merge();

                    IXLRange sheetCreationTime = workingSheet.Range(workingSheet.Cell(5, 1), workingSheet.Cell(5, 3));
                    sheetCreationTime.Value = String.Format("Created On :  {0}", creationTime.ToString("dd/MM/yyyy HH:mm:ss"));
                    sheetCreationTime.Merge();

                }



                using (MemoryStream excelByteStream = new MemoryStream())
                {
                    workBook.SaveAs(excelByteStream);
                    byteResult = excelByteStream.ToArray();
                }

            }


            return byteResult;
        }

        public static async Task<int> processDeliveryNote(ReportContext context, DeliveryNote rawDeliveryNote)
        {

            DeliveryNote deliveryNoteinDB = context.DeliveryNote.FirstOrDefault(a => a.Object_ID == rawDeliveryNote.Object_ID) ?? null;
            // Processed Delivery Note
            P_DeliveryNote procDelivNote = context.P_DeliveryNoteContext.FirstOrDefault(pc => pc.DeliverNoteID == rawDeliveryNote.NoteID) ?? null;
            DeliveryNoteItem rawDeliveryNoteItem = context.DeliveryNoteItem.Local.FirstOrDefault(a => a.Item_NoteID == rawDeliveryNote.NoteID) ?? null;

            // Error not valid properties
            if (deliveryNoteinDB == null)
            {
                // Add
                procDelivNote = new P_DeliveryNote();
                procDelivNote.DeliverNoteID = rawDeliveryNote.NoteID;
                DateTime? rawCreationDate = rawDeliveryNote.CreationDateTime;
                procDelivNote.CreationDateTime = rawCreationDate.GetValueOrDefault().AddHours(7);


                procDelivNote.BillToName = rawDeliveryNote.PRPName_FormattedName;
                procDelivNote.BillToAddress_FirstLine = rawDeliveryNote.BPPostalAddress_StreetName;
                procDelivNote.BillToAddress_SecondLine = rawDeliveryNote.BPPostalAddress_StreetSuffixName;
                procDelivNote.BillToAddress_ThirdLine = rawDeliveryNote.BPPostalAddress_CountryCodeText;


                procDelivNote.ShipToName = rawDeliveryNote.PRPName_FormattedName;
                procDelivNote.ShipToAddress_FirstLine = rawDeliveryNote.STLPA_StreetName;
                procDelivNote.ShipToAddress_SecondLine = rawDeliveryNote.STLPA_StreetSuffixName;
                procDelivNote.ShipToAddress_ThirdLine = rawDeliveryNote.STLPA_CountryCodeText;

                procDelivNote.PickupOrderNo = rawDeliveryNoteItem.ItemReference_ID;
                //to be changed
                procDelivNote.PurchaseOrderNo = rawDeliveryNoteItem.ItemReference_PoID;

                procDelivNote.ShippingPeriod = rawDeliveryNote.SP_StartDateTime;
                procDelivNote.ShippingPeriod = procDelivNote.ShippingPeriod.GetValueOrDefault().AddHours(7);
                procDelivNote.ArrivalPeriod = rawDeliveryNote.AP_StartDateTime;
                procDelivNote.ArrivalPeriod = procDelivNote.ArrivalPeriod.GetValueOrDefault().AddHours(7);

                procDelivNote.Angkutan = rawDeliveryNote.FFPName_FormattedName;
                procDelivNote.KendaraanNo = rawDeliveryNote.TN_Text_AEC;
                procDelivNote.ContainerNo = rawDeliveryNote.TN_Text_CI;
                procDelivNote.SealNo = " ";
                procDelivNote.fgPrint = 0;

                context.P_DeliveryNoteContext.Add(procDelivNote);


            }
            else
            {
                // Update
                //if (!deliveryNoteinDB.LastChangeDateTime.Equals(rawDeliveryNote.LastChangeDateTime))
                //if (deliveryNoteinDB.LastChangeDateTime != rawDeliveryNote.LastChangeDateTime)
                //{
                if (procDelivNote != null)
                {
                    procDelivNote.DeliverNoteID = rawDeliveryNote.NoteID;
                    procDelivNote.CreationDateTime = rawDeliveryNote.CreationDateTime;

                    procDelivNote.BillToName = rawDeliveryNote.PRPName_FormattedName;
                    procDelivNote.BillToAddress_FirstLine = rawDeliveryNote.BPPostalAddress_StreetName;
                    procDelivNote.BillToAddress_SecondLine = rawDeliveryNote.BPPostalAddress_StreetSuffixName;
                    procDelivNote.BillToAddress_ThirdLine = rawDeliveryNote.BPPostalAddress_CountryCodeText;


                    procDelivNote.ShipToName = rawDeliveryNote.PRPName_FormattedName;
                    procDelivNote.ShipToAddress_FirstLine = rawDeliveryNote.STLPA_StreetName;
                    procDelivNote.ShipToAddress_SecondLine = rawDeliveryNote.STLPA_StreetSuffixName;
                    procDelivNote.ShipToAddress_ThirdLine = rawDeliveryNote.STLPA_CountryCodeText;

                    procDelivNote.PickupOrderNo = rawDeliveryNoteItem.ItemReference_ID;
                    //to be changed
                    procDelivNote.PurchaseOrderNo = rawDeliveryNoteItem.ItemReference_PoID;

                    procDelivNote.ShippingPeriod = rawDeliveryNote.SP_StartDateTime;
                    procDelivNote.ArrivalPeriod = rawDeliveryNote.AP_StartDateTime;

                    procDelivNote.Angkutan = rawDeliveryNote.FFPName_FormattedName;
                    procDelivNote.KendaraanNo = rawDeliveryNote.TN_Text_AEC;
                    procDelivNote.ContainerNo = rawDeliveryNote.TN_Text_CI;
                    procDelivNote.SealNo = " ";

                    // Update to context not yet commit
                    context.P_DeliveryNoteContext.Update(procDelivNote);

                }


                //}
                // No update
            }

            return 200;


        }

        public static async Task<int> processDeliveryNoteItem(ReportContext context, Report.Models.DeliveryNoteMaterialDetail rawMaterial, Report.Models.DeliveryNoteItem rawItem, DateTime? lastChange = null)
        {

            // Slim down - CustInvoiceItem
            ReportContext _context = context;

            // List<CustInvoiceItem>
            Report.Models.DeliveryNoteMaterialDetail rawMaterialInDB = _context.DeliveryNoteMaterialDetail.FirstOrDefault(a => (a.Material_NoteID == rawMaterial.Material_NoteID && a.Material_ObjectID == rawMaterial.Material_ObjectID) || (a.Material_NoteID == rawMaterial.Material_NoteID && a.Material_IdentifiedStockID == rawMaterial.Material_IdentifiedStockID)) ?? null;

            // Processed Customer
            P_DeliveryNoteItem procItem = _context.P_DeliveryNoteItemContext.FirstOrDefault(pc => (pc.DeliveryNoteID == rawMaterial.Material_NoteID) && (pc.LineItemID == rawMaterial.Material_LineItemID) && (pc.IdentifiedStockID == rawMaterial.Material_IdentifiedStockID)) ?? null;


            // rawItemInDB ==  null
            // Error not valid properties
            if (rawMaterialInDB == null)
            {
                //
                if (procItem == null)
                {
                    procItem = new P_DeliveryNoteItem();

                    //procItem.RawID = rawInvoiceItem.ID ?? default(int);
                    procItem.DeliveryNoteID = rawMaterial.Material_NoteID;
                    procItem.LineItemID = rawMaterial.Material_LineItemID;
                    procItem.Description = rawMaterial.Material_Description;
                    procItem.IdentifiedStockID = rawMaterial.Material_IdentifiedStockID;
                    procItem.QuantityKg = rawMaterial.MaterialQuantity_Quantity;
                    procItem.ItemNote = rawItem.ItemText_Text;

                    //Use [SF_CalculateSackage] function
                    procItem.QuantitySak = (decimal)DataProcessing.CallSackageFunction(DataProcessing._connectionString, rawMaterial.Material_ProductID, rawMaterial.MaterialQuantity_Quantity);

                    _context.P_DeliveryNoteItemContext.Add(procItem);


                }

            }
            else
            {
                // Update
                DeliveryNote delivinDB = context.DeliveryNote.FirstOrDefault(a => a.NoteID == rawMaterial.Material_NoteID) ?? null;

                bool shouldUpdate = true;
                if (lastChange == null || delivinDB == null) { shouldUpdate = true; }
                else if (!(lastChange == null || delivinDB == null))
                {
                    shouldUpdate = lastChange.Equals(delivinDB.LastChangeDateTime);
                }

                if (shouldUpdate && procItem != null)
                {
                    procItem.DeliveryNoteID = rawMaterial.Material_NoteID;
                    procItem.LineItemID = rawMaterial.Material_LineItemID;
                    procItem.Description = rawMaterial.Material_Description;
                    procItem.IdentifiedStockID = rawMaterial.Material_IdentifiedStockID;
                    procItem.QuantityKg = rawMaterial.MaterialQuantity_Quantity;
                    procItem.ItemNote = rawItem.ItemText_Text;

                    //Use [SF_CalculateSackage] function
                    procItem.QuantitySak = (decimal)DataProcessing.CallSackageFunction(DataProcessing._connectionString, rawMaterial.Material_ProductID, rawMaterial.MaterialQuantity_Quantity);


                    // Update to context not yet commit
                    _context.P_DeliveryNoteItemContext.Update(procItem);
                }


            }
            return 200;
        }

        public static string deleteDeliveryNote(ReportContext context, string DelNoteID)
        {
            string message;
            try
            {
                var deleteDeliveryNote = context.DeliveryNote.FirstOrDefault(a => a.NoteID == DelNoteID) ?? null;
                var deleteDeliveryNoteItem = context.DeliveryNoteItem.Where(a => a.Item_NoteID == DelNoteID).ToList() ?? null;
                var deleteDeliveryNoteMaterial = context.DeliveryNoteMaterialDetail.Where(a => a.Material_NoteID == DelNoteID).ToList() ?? null;
                var deleteP_deliverynote = context.P_DeliveryNoteContext.FirstOrDefault(a => a.DeliverNoteID == DelNoteID) ?? null;
                var deleteP_deliverynoteitem = context.P_DeliveryNoteItemContext.Where(a => a.DeliveryNoteID == DelNoteID).ToList() ?? null;

                if (deleteDeliveryNote == null || deleteDeliveryNoteItem == null || deleteDeliveryNoteMaterial == null || deleteP_deliverynote == null || deleteP_deliverynoteitem == null)
                {
                    throw new InvalidOperationException($"One or more related records for DeliveryNote {DelNoteID} could not be found.");
                }

                context.P_DeliveryNoteItemContext.RemoveRange(deleteP_deliverynoteitem);
                context.P_DeliveryNoteContext.Remove(deleteP_deliverynote);
                context.DeliveryNoteMaterialDetail.RemoveRange(deleteDeliveryNoteMaterial);
                context.DeliveryNoteItem.RemoveRange(deleteDeliveryNoteItem);
                context.DeliveryNote.Remove(deleteDeliveryNote);

                context.SaveChanges();

                message = "Successfully delete Delivery Note : " + DelNoteID;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting DeliveryNote {DelNoteID}: {ex.Message}");
                message = "Error deleting Delivery Note : " + DelNoteID;
                throw;
            }
            return message;
        }

        // Increment fgPrint &&
        //	InvoicePrintDate if its null

        /*	updateInvoiceMetadata 
		*	Accept context and InvoiceId
		*	
		*	Tobe honest this is an important function 
		*		and need to be logged each time it run
		*
		*	Possible Return Value :
		*	  - 10  : Catascrophic Failure
		*	  - 100 : Error Exception Cought
		* 	  - 200 : Success
		*/
        public static int updateInvoiceMetadata(ReportContext context, string InvoiceId)
        {

            // Default value
            // Invalid 
            int returnValue = 10;
            try
            {

                if (InvoiceId.Trim() == "")
                {
                    throw new Exception(message: $"[{DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")}]Invoice not Exist or InvoiceID ( {InvoiceId} ) is null");


                }

                // Might cause error comaprising String? and String
                bool isAnyInvoice = context.P_InvoiceContext.Any<P_CustInvoice>(p =>
                    String.Equals(p.InvoiceID, InvoiceId)
                );


                // Failure State
                if (!isAnyInvoice || InvoiceId == null)
                {
                    throw new Exception(message: $"[{DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")}]Invoice not Exist or InvoiceID ( {InvoiceId} ) is null");
                }

                // Should be safe since the Invoice Will always exist
                P_CustInvoice InvoiceData = context.P_InvoiceContext.Single<P_CustInvoice>(p => String.Equals(p.InvoiceID, InvoiceId));
                InvoiceData.fgPrint = InvoiceData.fgPrint + 1;
                if (InvoiceData.InvoicePrintDate == null)
                {
                    InvoiceData.InvoicePrintDate = DateTime.Now.Date;
                }
                context.P_InvoiceContext.Update(InvoiceData);
                context.SaveChanges();
                returnValue = 200;

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                returnValue = 100;
            }

            return returnValue;

            // Coalesce value will never be 
            // string corrInvoiceID = InvoiceId?.ToString() ?? "InvalidInvoiceID";


            // P_CustInvoice InvoiceData = context.P_InvoiceContext.FirstOrDefault<P_CustInvoice>(p => String.Equals(p.InvoiceID, InvoiceId)) ?? null;

            // if (InvoiceData != null) {
            // 	InvoiceData.fgPrint = InvoiceData.fgPrint + 1;
            // 	if (InvoiceData.InvoicePrintDate == null) {
            //         InvoiceData.InvoicePrintDate = DateTime.Now.Date;
            //     }				
            // 	context.P_InvoiceContext.Update(InvoiceData);
            // 	context.SaveChanges();
            // 	return 200;
            // }
            // return 100;
        }
        public static int incrementDeliveryNoteFgPrint(ReportContext context, string DeliveryNoteID)
        {
            P_DeliveryNote DeliveryNoteData = context.P_DeliveryNoteContext.FirstOrDefault<P_DeliveryNote>(p => p.DeliverNoteID == DeliveryNoteID) ?? null;

            if (DeliveryNoteData != null)
            {
                DeliveryNoteData.fgPrint = DeliveryNoteData.fgPrint + 1;

                context.P_DeliveryNoteContext.Update(DeliveryNoteData);
                context.SaveChanges();
                return 200;
            }
            return 100;
        }

        public void LockData(ReportContext context, int fiscalperiod, int fiscalyear)
        {
            PeriodLock updateData = context.PeriodLockContext.FirstOrDefault(a => a.FiscalPeriod.Equals(fiscalperiod) && a.FiscalYear.Equals(fiscalyear));

            updateData.isLock = "y";
            context.Update<PeriodLock>(updateData);
            context.SaveChanges();
        }

        public void UnlockData(ReportContext context, int fiscalperiod, int fiscalyear)
        {
            PeriodLock updateData = context.PeriodLockContext.FirstOrDefault(a => a.FiscalPeriod.Equals(fiscalperiod) && a.FiscalYear.Equals(fiscalyear));

            updateData.isLock = "n";
            context.Update<PeriodLock>(updateData);
            context.SaveChanges();
        }

        public static int updateP_CustMasterBank(ReportContext context, string companyCode, string BankName)
        {
            P_Customer custMaster = context.P_CustomerContext.SingleOrDefault(pcm => pcm.CompanyCode == companyCode);



            if (custMaster == null)
            {
                return -1;
            }
            else
            {
                custMaster.BankName = BankName;

                context.Update<P_Customer>(custMaster);
                context.SaveChanges();
                return 1;
            }

        }

        public static string? getItemText_FromSalesOrder(ReportContext context, string SalesOrderID, int retry = 3)
        {
            // Dangerous
            string? result = null;
            Parameters param = new Parameters();

            string auth = Convert.ToBase64String(
                            Encoding.ASCII.GetBytes(
                            param.securityWorkcenter["Username"] + ":" +
                            param.securityWorkcenter["Password"]));

            string uriAPI = String.Format(param.uriAPI["ItemTextFromSalesOrder"], SalesOrderID);

            using (HttpClient client = new HttpClient())
            {

                // Authorization 
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                        .AuthenticationHeaderValue
                                        ("Basic", auth);


                Task<HttpResponseMessage> responseTask = client.GetAsync(uriAPI);
                responseTask.Wait();

                int tried = 1;
                // Try severaltimes
                while (!responseTask.Result.IsSuccessStatusCode && tried <= retry)
                {
                    // Retry Part
                    responseTask = client.GetAsync(uriAPI);
                    responseTask.Wait();

                    tried++;
                }

                HttpResponseMessage httpresult = responseTask.Result;

                // After retried x times
                // Still failed throw exception
                if (!httpresult.IsSuccessStatusCode)
                {
                    throw new Exception("Failed to fetch data from OData service.");
                }

                Task<string> message = httpresult.Content.ReadAsStringAsync();
                message.Wait();

                string jsonRaw = message.Result;
                JObject jsonResponse = JObject.Parse(jsonRaw);
                JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];

                // Strategy always pick first
                JObject SalesOrderEntry = (JObject)jsonEnumerableData.FirstOrDefault();
                if (SalesOrderEntry != null)
                {
                    JObject ItemEntry = (JObject)(SalesOrderEntry.SelectToken("Item") as JArray).FirstOrDefault();
                    if (ItemEntry != null)
                    {
                        JObject ItemTextEntry = (JObject)(ItemEntry.SelectToken("ItemText") as JArray).FirstOrDefault();
                        if (ItemTextEntry != null)
                        {
                            result = ItemTextEntry.Value<string?>("Text");
                        }
                    }
                }



                // Iteration HELL
                //foreach (JObject entryData in jsonEnumerableData) {
                //	foreach (JObject itemData in (JArray)entryData["Item"]) {
                //		foreach (JObject itemTextData in (JArray)itemData["ItemText"]) {
                //			if (result == null) {
                //				result = itemTextData.Value<string?>("Text");
                //			}
                //		}
                //	}
                //}

            }

            return result;
        }

        public string getSAPCredential(DbSet<Credential> CredContext)
        {

            string result = "ERROR";

            Credential queryResult = CredContext.FirstOrDefault<Credential>(c => c.CredType == "SAP_CRED");
            if (queryResult != null)
            {
                result = queryResult.CredValue;
            }
            return result;
        }

        public int updateSAPCredential(DbSet<Credential> CredContext, string email, string pass)
        {
            Credential queryResult = CredContext.FirstOrDefault<Credential>(c => c.CredType == "SAP_CRED");
            bool addCred = false;
            if (queryResult == null)
            {
                queryResult = new Credential();
                queryResult.CredType = "SAP_CRED";
                addCred = true;
            }

            queryResult.CredValue = email + ":" + pass;
            if (addCred)
            {
                CredContext.Add(queryResult);
                return 201;
            }
            else
            {
                CredContext.Update(queryResult);
                return 202;
            }
        }
    }
}


// Create TaskResult Class
// Which can be used to store result of a task
// This way Task can be generalized