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

namespace Report.Data {
	
	// A singleton
	public class DataProcessing {

		private static string _connectionString = @"Data Source=DESKTOP-TEST;"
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
                    Console.WriteLine(string.Join(",", sqlCommand.Parameters.Cast<SqlParameter>().ToList().Select(p => $"{p.ParameterName}={p.Value}")));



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
                IXLWorksheet sheet = workBook.Worksheets.Add(sheetName);
                // Column Config
                // CustName
                IXLColumn colA = sheet.Column("A");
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

                    Console.WriteLine("[{0}]", string.Join(", ", productGroupCol[prodGName]));

                    //string prodName = productGroupCol[prodGName][0];
                    string prodNameStart = String.Format("{0}{1}", productGroupCol[prodGName][0], pNameRow);
                    string prodNameEnd = String.Format("{0}{1}", productGroupCol[prodGName][productGroupCol[prodGName].Count - 1], pNameRow);


                    Console.WriteLine(prodGName + ":" + prodNameStart + " " + prodNameEnd);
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
                      decimal TotalAmount)> genericSales = getSalesDetailData(_connectionString, fromDate, toDate);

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
                    Console.WriteLine(string.Format("=SUM({0}{1}:{2}{3})", colPointer, topIndex, colPointer, index - 1));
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
    }
}


// Create TaskResult Class
// Which can be used to store result of a task
// This way Task can be generalized