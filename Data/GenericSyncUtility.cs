using Newtonsoft.Json.Linq;

namespace TaxIdnProject.Data
{
    /// <summary>
    /// GenericSyncUtility : 
    /// <para>
    ///     A Class containing Function to get data from SAP API
    /// </para>
    ///     Using Get[TypeOfReturn][Description] for a function name
    /// </summary>
    public class GenericSyncUtility
    {
        /// <summary>
        /// Retrieves a <see cref="JArray"/> containing data from an SAP OData API.
        /// </summary>
        /// <param name="client">An <see cref="HttpClient"/> with the authentication header already set.</param>
        /// <param name = "url" > The target API URL. All parameter supplied.</param>
        /// <param name="retry">The number of retry attempts in case of failure (default is 3).</param>
        /// <returns>A <see cref="JArray"/> containing the data retrieved from the SAP API.</returns>       
        public static JArray FetchSAPDataJArray(HttpClient client, string url, int retry = 3)
        {

            HttpResponseMessage response = null;
            int attemptCount = 1;

            while (attemptCount <= retry)
            {
                try
                {
                    using (var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5)))
                    {
                        response = client
                            .GetAsync(url, cts.Token)
                            .GetAwaiter()
                            .GetResult();
                    }

                    if (response.IsSuccessStatusCode)
                        break;
                }
                catch (TaskCanceledException)
                {
                    if (attemptCount == retry)
                        throw new Exception("Request timeout after retries.");
                }

                attemptCount++;
                Thread.Sleep(1000); // optional delay
            }

            if (response == null || !response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to fetch data from OData service.");
            }

            string rawJson = response.Content
                .ReadAsStringAsync()
                .GetAwaiter()
                .GetResult();

            //string rawJson = responseContentTask.Result;
            JObject parsedJson = JObject.Parse(rawJson);
            JArray resultsArray = (JArray)parsedJson["d"]["results"];

            return resultsArray;
        }





    }
}
