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
			_context.Database.ExecuteSqlRaw("SET IDENTITY_INSERT P_CustMaster ON");

			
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
			
			
			
			
			
		}
		
		
		
		
		
		
	
	
	
	
}