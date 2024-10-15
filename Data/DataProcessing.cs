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

namespace Report.Data {
	
	// A singleton
	public class DataProcessing {
		
		public static async Task<int> processCustMaster (ReportContext context2) {
			// Slim down - CustMaster
			ReportContext _context = context2;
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
					
					procCust.CreationDate = rawCust.CreationDateTime;
					procCust.DateModified = rawCust.LastchangeDate;
					
					
					
					procCust.processDateTime = rawCust.localLastChange;
					
					
					rawCust.processDateTime = rawCust.localLastChange;
					
					

					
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

			}
			_context.SaveChanges();

					
			return 200;

		}	
	
		// Process Raw Invoice into
		// P_CustInvoice
		public static async Task<int> processCustInvoice (ReportContext context) {
			// Slim down - CustInvoice
			ReportContext _context = context;
			// _context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");

			
			
			// No Update -> only Add
			List<Report.Models.CustInvoice> rawCustInvoiceArray =  _context.CustInvoice
																		   .Where(c => c.localLastChange.Value != c.processDateTime.Value) 
																		   .ToList();
			
			int counter = 0;
			
			foreach (Report.Models.CustInvoice rawInvoice in rawCustInvoiceArray) {
				
				// Processed Customer
				P_CustInvoice procInvoice = _context.P_CustInvoiceContext.FirstOrDefault(pc => pc.InvoiceID == rawInvoice.InvID) ?? null;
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
					List<string> NPWPArray = _context.P_CustMasterContext
													 .Select(c => c.NPWP)
													 .Where(c => c.CompanyCode == rawCust.ip_PartyID)
													 .ToList();
													 
					string NPWP = "00.000.000.0-000.000"; // Default Value
					if (NPWPArray.Count > 0) {
						NPWP = NPWPArray[0]; // Get First						
					}
					
					procInvoice.NPWP = NPWP;
					
					procInvoice.CurrencyCode = rawInvoice.CurrencyCode;
					
					// Currently search on CustInvoice
					// Later : Update to Use tbTermHd n tbTermDt
					// 		   for termText n DueDate
					procInvoice.TermCode = rawInvoice.cdt_PaymentTermsCode; //??
					procInvoice.TermName = rawInvoice.cdt_PaymentTermsCodeText;
					procInvoice.DueDate = rawInvoice.cdt_FullPaymentEndDate;
					
					procInvoice.Remit = null;
					
					// Net, Gross n Tax
					procInvoice.TotalNetAmount = rawInvoice.TotalNetAmount;
					procInvoice.TotalTaxAmount = rawInvoice.TotalTaxAmount;
					procInvoice.TotalGrossAmount = rawInvoice.TotalGrossAmount;
					
					procInvoice.fgPrint = 0;
					
					
					procInvoice.PLFinalDest = "Gudang " + rawInvoice.ip_FormattedName;
					procInvoice.PLFinalDestAdress = rawInvoice.ip_FormattedPostalAddressDescription;
					
					procInvoice.PLTKIng = "Gudang " + rawInvoice.ip3_FormattedName;
					procInvoice.PLTKIngAddress = rawInvoice.ip3_FormattedPostalAddressDescription;
					
					
					procInvoice.processDateTime = DateTime.Now;
					
					
					
					if (addInvoice) {
						_context.P_CustInvoiceContext.Add(procInvoice);
						// Update processDateTime == to localLastChange
						// _context.CustMaster.Update(rawCust);						
					} else if (updateInvoice) {
						// _context.P_CustInvoiceContext.Update(procCust);
						// // Update processDateTime == to localLastChange
						// _context.CustMaster.Update(rawCust);
					}

						
				}

			}
			_context.SaveChanges();

					
			return 200;
			
		}
	}
}