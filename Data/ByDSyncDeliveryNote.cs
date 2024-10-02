

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Newtonsoft.Json.Linq;
using System.ServiceModel;
using System.Text;

// Auth n URI
using Report.Miscs;
using Report.Models; // ORM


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



namespace Report.Data

{
    public class ByDSyncDeliveryNote
    {

        public static string UpdateDeliveryNoteVer2(ReportContext reportContext, DateOnly tanggalDariString, DateOnly tanggalSampaiString) {


			Parameters param = new Parameters();
			Utils utils = new Utils();
		   
			string auth = Convert.ToBase64String(Encoding.ASCII.GetBytes(param.securityWorkcenter["Username"] + ":" + param.securityWorkcenter["Password"]));	

			// New Http Client
			HttpClient client = new HttpClient();
			// Set Auth
			client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue ("Basic", auth);
			
			// Request Template => URI + Filter
			string requestTempalate = param.uriAPI["DeliveryNote"] + "&$expand=LogisticPackage,GoodsTagAssignment,ProductRecipientParty,FreightForwarderParty,ShipToLocation,VendorParty,ShippingPeriod,ArrivalPeriod,ShipFromLocation," +
                        "Item,BuyerParty,ProductRecipientParty/PRPDisplayName,FreightForwarderParty/FFPDisplayName,ShipToLocation/STLFormattedAddress,VendorParty/VPDisplayName,ShipFromLocation/SFLDisplayName," +
                        "BuyerParty/BuyerPartyPostalAddress,BuyerParty/BuyerPartyFormattedAddress,Item/ItemDeliveryQuantity,Item/ItemBusinessTransactionDocumentReference,Item/ItemSellerParty,Item/ItemBuyerParty," +
                        "Item/ItemLogisticsRequestResponsibleParty,Item/ItemMaterial,Item/ItemText,Item/ItemSellerParty/ItemSellerPartyName,Item/ItemBuyerParty/ItemBuyerPartyName," +
                        "Item/ItemLogisticsRequestResponsibleParty/ItemLogisticRequestDisplayName,Item/ItemMaterial/ItemMaterialDeliveryQuantity" +
                        "&$filter=ShippingPeriod/StartDateTime ge datetimeoffset'{2}' and ShippingPeriod/StartDateTime le datetimeoffset'{3}'&$top={0}&$skip={1}";

			// Dispose Parameter Instance
			param = null;

			int top = 100;
			int skip = 0;
		   
			// Date = Current date for update
			DateTime currentDate = DateTime.Now;

            // Container
            List<CustInvoice> db = new List<CustInvoice>();


            // Starting loop condition
			// Loop termination parameter
            bool loopStatus = true;


			while (loopStatus) {
                string URITarget = String.Format(requestTempalate, top, skip,
                              tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ssZ"),
                              tanggalSampaiString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ssZ"));

                // Fetch
                Task<HttpResponseMessage> responseTask = client.GetAsync(URITarget);
                responseTask.Wait();

                // Get Async Task Result
                HttpResponseMessage responseResult = responseTask.Result;


                // If fetch failed throw exception
                if (!responseResult.IsSuccessStatusCode)
                {
                    loopStatus = false;
                    throw new Exception("Failed to fetch data from OData service.");
                }


                // Read response content as String Async
                Task<String> httpMessageTask = responseResult.Content.ReadAsStringAsync();
                httpMessageTask.Wait();


                // Get Json
				// NULL is Possible 
                JObject jsonResponse = JObject.Parse(httpMessageTask.Result);
                JArray jsonResponseArray = (JArray)(jsonResponse["d"]["results"]);

				// Termination Check
				// If fetch response < 100
				// Then it is the end of fetching process
				if (jsonResponseArray.Count < 100) {
					loopStatus = false;			
				}
				
				foreach (JObject currentData in jsonResponseArray) {
					
                    List<Dictionary<string, object>> itemArray = new List<Dictionary<string, object>>();

                    // Important to Determine
                    // Update or Add new Entry
                    string? ObjectID = currentData.Value<JToken>("ObjectID")?.ToString();
                    DateTime? ChangeDate = currentData.Value<DateTime?>("LastChangeDateTime");

                    // true   -> need updating
                    // false  -> skip
                    bool change = ChangeDate.Value.Day == currentDate.Day;
                    change = change && (ChangeDate.Value.Month == currentDate.Month);
                    change = change && (ChangeDate.Value.Year == currentDate.Year);
                    change = !change;
					
					
					// DeliveryNoteItem -> (Item [] > 0 & < 3 -> ItemMaterial > 0 & < 10)
					// Impementation -> currentDeliveryNote 			| instance for ORM
					//     			 -> deliveryNoteItemArray 			| Array of DeliveryNoteItem -> form currentData [Connected by Line-ID DeliveryNote ID + Item ID] [currentDeliveryNote is The parent]
					//				 -> deliveryNoteMaterialDetailArray	| Array of Material for DeliveryNoteItem -> [Connected by Line-ID DeliveryNote ID + Item ID] [an Item in deliveryNoteItemArray is the parent]
                    DeliveryNote currentDeliveryNote = reportContext.DeliveryNote.SingleOrDefault(c => c.Object_ID == ObjectID);
					List<DeliveryNoteItem> deliveryNoteItemArray = new List<DeliveryNoteItem>();
					List<DeliveryNoteMaterialDetail> deliveryNoteMaterialDetailArray = new List<DeliveryNoteMaterialDetail>();
					
					
                    // Check whether it is a new entry or updating
                    // existing entry
                    bool newEntry = false;
                    if (currentDeliveryNote == null) {
                        currentDeliveryNote = new DeliveryNote();
						
						// Give ObjectID to A new Instance
						currentDeliveryNote.Object_ID = ObjectID;
						
                        newEntry = true;
                    }


                    // Update or Input new Data into
                    // currentDeliveryNote -> Data Exist and Not Change -|-> Skip
                    // New Data -> Input , Parse n Add using Context
                    if (newEntry || change) {
						// Change LastChangeDateTime in DeliveryNote -> new or existing
						currentDeliveryNote.LastChangeDateTime = ChangeDate;
						// Change or Add NoteID attributes to DeliveryNote Instance
						currentDeliveryNote.NoteID = currentData.Value<JToken>("ID")?.ToString();
						// Change or Add DataOriginTypeCode to DeliveryNote Instance
						currentDeliveryNote.DataOriginTypeCode = currentData.Value<JToken>("DataOriginTypeCode")?.ToString();
						// Change or Add DataOriginTypeCodeText
						currentDeliveryNote.DataOriginTypeCodeText = currentData.Value<JToken>("DataOriginTypeCodeText")?.ToString();
						
						
						
						
						// etc etc -> done parsing basic info
						// Parsing Item in currentData
						
						
						
                        string? NoteID = currentData.Value<JToken>("ID")?.ToString();
                        string? DataOriginTypeCode = currentData.Value<JToken>("DataOriginTypeCode")?.ToString();
						

                    
                    }



                }


            }
			




            // Dispose
            client.Dispose();
            return "Test";
        }
    }
}
