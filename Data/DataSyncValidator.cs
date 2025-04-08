using DocumentFormat.OpenXml.Vml.Office;
using Newtonsoft.Json.Linq;
using Report.Data;
using Report.Miscs;
using Report.Models;
using System.Text;

namespace TaxIdnProject.Data
{
    public class DataSyncValidator
    {


        public static int ValidateInvoiceData(ReportContext context, DateTime startDate, DateTime endDate, int retry = 3) {

            // Zeroing Time
            startDate = startDate.Date + new TimeSpan(0, 0, 0);
            endDate = endDate.Date + new TimeSpan(0, 0, 0);


            //tanggalDariString.ToDateTime(TimeOnly.MinValue).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss")
            string DateFrom = startDate.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");
            string DateTo = endDate.AddDays(1).ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss");


            Parameters param = new Parameters();
            string auth = Convert.ToBase64String(
                                Encoding.ASCII.GetBytes(
                                param.securityWorkcenter["Username"] + ":" +
                                param.securityWorkcenter["Password"]));

            bool changeExist = false;

            using (HttpClient client = new HttpClient()) {
                // Authorization
                client.DefaultRequestHeaders
                      .Authorization = new System.Net.Http.Headers
                                        .AuthenticationHeaderValue
                                        ("Basic", auth);

                // Note 
                // Change le to lt
                // less than or equal -> less than
                string uriAPI =param.uriAPI["InvoiceValidator"];

                int skipEntry = 0;
                int entryAmount = 1968;

                while (entryAmount >= 100) {
                    // Current API
                    string currApiTarget = String.Format(uriAPI, DateFrom, DateTo, skipEntry);
                    Console.WriteLine(currApiTarget);


                    Task<HttpResponseMessage> responseTask = client.GetAsync(currApiTarget);
                    responseTask.Wait();

                    HttpResponseMessage result = responseTask.Result;

                    int tries = 1;

                    // Retry 3x
                    while ((tries <= retry) && (!result.IsSuccessStatusCode))
                    {
                        responseTask = client.GetAsync(currApiTarget);
                        responseTask.Wait();

                        tries++;
                    }

                    // If not Success 
                    // Cry about it
                    if (!result.IsSuccessStatusCode)
                    {
                        throw new Exception("Failed to fetch data from OData service.");
                    }

                    Task<string> message = result.Content.ReadAsStringAsync();
                    message.Wait();

                    string jsonRaw = message.Result;
                    JObject jsonResponse = JObject.Parse(jsonRaw);
                    JArray jsonEnumerableData = (JArray)jsonResponse["d"]["results"];


                    // How much data we fetch
                    entryAmount = jsonEnumerableData.Count;
                    
                    foreach (JObject entryData in jsonEnumerableData)
                    {

                        // Coallesce to ERROR should never Occur
                        string? InvoiceID = entryData.Value<string?>("ID") ?? "ERROR";
                        //string? CancelIdicator = entryData.Value<string?>("CancellationDocumentIndicator") ?? "ERROR";


                        bool isInvoiceExist = context.CustInvoice.Any<CustInvoice>(ci => ci.InvID.Equals(InvoiceID) && ci.CancellationDocumentIndicator.Equals("false"));
                        if (isInvoiceExist) {
                            CustInvoice oldInvoice = context.CustInvoice.SingleOrDefault<CustInvoice>(ci => ci.InvID.Equals(InvoiceID)) ?? null;
                            oldInvoice.CancellationDocumentIndicator = "true";

                            context.CustInvoice.Update(oldInvoice);
                            changeExist = true;
                        }


                    }



                    // Increase it SkipEntry
                    skipEntry += 100;
                }



                if (changeExist) {

                    context.SaveChanges();
                }
            }

            return 0;
        }

    }
}
