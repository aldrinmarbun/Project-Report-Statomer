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

            Task<HttpResponseMessage> getResponseTask = client.GetAsync(url);
            getResponseTask.Wait();

            HttpResponseMessage response = getResponseTask.Result;

            int attemptCount = 1;
            // Retry 3x

            while ((attemptCount <= retry) && (!response.IsSuccessStatusCode))
            {
                getResponseTask = client.GetAsync(url);
                getResponseTask.Wait();

                attemptCount++;
            }


            if (!response.IsSuccessStatusCode)
            {
                throw new Exception("Failed to fetch data from OData service.");
            }

            Task<string> responseContentTask = response.Content.ReadAsStringAsync();
            responseContentTask.Wait();

            string rawJson = responseContentTask.Result;
            JObject parsedJson = JObject.Parse(rawJson);
            JArray resultsArray = (JArray)parsedJson["d"]["results"];

            return resultsArray;
        }





    }
}
