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

namespace Report.Data {
	
	// A singleton
	public class DataProcessing {

		private static string _connectionString = @"Data Source=SVR-SAP02\STMSERVER2022;"
                                                 + "Initial Catalog=Report.Data;Integrated Security=True;";
		
		public static async Task<int> processCustMaster (ReportContext context) {
			// Slim down - CustMaster
			ReportContext _context = context;
			// _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");

			
			List<Report.Models.CustMaster> rawCustMasterList =  _context.CustMaster
																		.Where(c => c.localLastChange.Value != c.processDateTime.Value) 
																		.ToList();
			
			int counter = 0;
			
			foreach (Report.Models.CustMaster rawCust in rawCustMasterList) {
				
				// Processed Customer
				P_Customer procCust = _context.P_CustomerContext.FirstOrDefault(pc => pc.CompanyCode == rawCust.InternalID) ?? null;
				bool addCust = false;
				bool updateCust = false;
				// Check Update or Add
				if (procCust == null) {
					addCust = true;
					procCust = new P_Customer();
				} else {
					updateCust = true;					
				}
				
				if (addCust || updateCust) {
					procCust.RawID = rawCust.ID;
					procCust.CompanyCode = rawCust.InternalID;
					procCust.CompanyName = rawCust.BusinessPartnerFormattedName;
					
					procCust.FgActive = 999;
					if (rawCust.LifeCycleStatusCode.Equals("2")) {
						procCust.FgActive = 1;
						
					} else if (rawCust.LifeCycleStatusCode.Equals("4")) {
						procCust.FgActive = 0;						
					}
					
					string address = "";
					address += rawCust.aiPostalAddress_StreetName;
					address += " ";
					
					if (!rawCust.aiPostalAddress_StreetSuffixName.Equals("-")) {
						address += rawCust.aiPostalAddress_StreetSuffixName;
					}
					address += ", ";
					address += rawCust.aiPostalAddress_StreetPostalCode + ", ";
					address += rawCust.aiPostalAddress_CityName;
					
					procCust.Address = address;
					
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
				
				if (addCust) {
					_context.P_CustomerContext.Add(procCust);
					// Update processDateTime == to localLastChange
					_context.CustMaster.Update(rawCust);						
				} else if (updateCust) {
					_context.P_CustomerContext.Update(procCust);
					// Update processDateTime == to localLastChange
					_context.CustMaster.Update(rawCust);
				}

			}
			_context.SaveChanges();

					
			return 200;

		}	
		public string updateSignature (ReportContext context, string sig)
		{
            ReportContext _context = context;

			var existingSig = _context.Signature.FirstOrDefault();

			existingSig.Name_Signature = sig;

			_context.Signature.Update(existingSig);

			_context.SaveChanges();

			return "Data has been updated";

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
	

		// Process Raw Invoice into
		// P_CustInvoice
		public static async Task<int> processCustInvoice (ReportContext context) {
			// Slim down - CustInvoice
			ReportContext _context = context;
			// _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");

			
			
			// No Update -> only Add
			// Get All 
			List<Report.Models.CustInvoice> rawCustInvoiceArray = await _context.CustInvoice.ToListAsync();
			List<Report.Models.PayType> paytype = await _context.PayTypeContext.ToListAsync();
			int counter = 0;
			
			foreach (Report.Models.CustInvoice rawInvoice in rawCustInvoiceArray) {
				
				// Processed Customer
				P_CustInvoice procInvoice = _context.P_InvoiceContext.FirstOrDefault(pc => pc.InvoiceID == rawInvoice.InvID) ?? null;
				CustInvoiceItem rawCustInvoiceItem = _context.CustInvoiceItem.FirstOrDefault( a => a.Item_InvID == rawInvoice.InvID ) ?? null ;
				bool addInvoice = false;
				bool updateInvoice = false;
				// Check Update or Add
				if (procInvoice == null) {
					addInvoice = true;
					procInvoice = new P_CustInvoice();
				} else {
					updateInvoice = true;					
				}
				// addInvoice || updateInvoice
				// If update needed
				if (addInvoice ) {
					
					procInvoice.RawID = rawInvoice.ID;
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
						
					if (resultCustomer != null) {
						NPWP = resultCustomer.NPWP; // Get First	
					}

					procInvoice.CustomerID =  rawInvoice.ip_PartyID;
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
					if (procInvoice.TermName.ToUpper().Contains("LC")) { 
						CustInvoiceItem itemWithNote =  _context.CustInvoiceItem.FirstOrDefault(pc => (pc.Item_InvID == procInvoice.InvoiceID) && (pc.ItemText_Content != null)) ?? null;
						if (itemWithNote != null)
						{
							procInvoice.ItemNote = itemWithNote.ItemText_Content;
						}
						else {
							procInvoice.ItemNote = "Parsing Fault";
						
						}
					}
					
					
					// DateTime Calculated -> DueDate
					// Default: null
					// string? =/= string 
					procInvoice.DueDateCalc = DataProcessing.calculateDueDate(DataProcessing._connectionString, procInvoice.InvoiceDate.Value, procInvoice.TermCode.ToString());
				}
				
				if (addInvoice) {
					_context.P_InvoiceContext.Add(procInvoice);
					// Update processDateTime == to localLastChange
					// _context.CustMaster.Update(rawCust);						
				} else if (updateInvoice) {
					// _context.P_CustInvoiceContext.Update(procCust);
					// // Update processDateTime == to localLastChange
					// _context.CustMaster.Update(rawCust);
				}

			}
			_context.SaveChanges();

					
			return 200;
			
		}
	
		
		public static async Task<int> processCustInvoiceItem (ReportContext context) {
			// Slim down - CustInvoiceItem
			ReportContext _context = context;
			
			// List<CustInvoiceItem>
			List<Report.Models.CustInvoiceItem> rawInvoiceItem = await _context.CustInvoiceItem.ToListAsync();
			
			int counter = 0;
			
			foreach (CustInvoiceItem rawItem in rawInvoiceItem) {
				// Processed InvoiceItem
				P_CustInvoiceItem procItem = _context.P_InvoiceItemContext.FirstOrDefault(pc => pc.RawID == rawItem.ID) ?? null;
				
				bool addItem = false;
				bool updateItem = false;

				if (procItem == null) {
					addItem = true;
					procItem = new P_CustInvoiceItem();
				} else {
					// if Update
					updateItem = true;
				}
				
				// Only Add no Update
				if (addItem) {
					
					procItem.RawID = rawItem.ID ?? default(int);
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
				
				if (addItem) {
					_context.P_InvoiceItemContext.Add(procItem);
					// Update processDateTime == to localLastChange
					// _context.CustMaster.Update(rawCust);						
				} else if (updateItem) {
					// _context.P_CustInvoiceContext.Update(procCust);
					// // Update processDateTime == to localLastChange
					// _context.CustMaster.Update(rawCust);
				}

			}
			_context.SaveChanges();

					
			return 200;
		}
	
		// Calculate DueDate using 
		public static DateTime? calculateDueDate(string _cred, DateTime invDate, string TermCode)  {
			DateTime? result = null;
			using (SqlConnection conn = new SqlConnection(connectionString: _cred)) {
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


				Console.WriteLine(result);
				conn.Close();
			}
			
			return result;
		}

		
	}
}


// Create TaskResult Class
// Which can be used to store result of a task
// This way Task can be generalized