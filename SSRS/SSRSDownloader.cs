using StatomerReportExecutionService;
using System.Net;
using System.ServiceModel;

namespace TaxIdnProject.SSRS
{
    public static class SSRSDownloader
    {
        //const string SSRSUsername = "Yoshi";
        //const string SSRSPassword = "12345678";

        const string SSRSUsername = "Administrator";
        const string SSRSPassword = "P@ssw0rd";


        // Dont change static
        // Prod
        const string SSRSReportExecutionUrl = "http://192.168.10.204:4400/ReportStatomer/ReportExecution2005.asmx?wsdl";

        // Text
        //const string SSRSReportExecutionUrl = "http://localhost:4400/ReportStatomer/ReportExecution2005.asmx?wsdl";

        const string SSRSFolderPath = "DemoReports";
        const string ReportName = "Report1";

        public async static Task<byte[]> GenerateSSRSReport(int demoParam)
        {
            var binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
            binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
            binding.MaxReceivedMessageSize = 10485760; //10MB limit

            //Create the execution service SOAP Client
            var rsExec = new ReportExecutionServiceSoapClient(binding, new EndpointAddress(SSRSReportExecutionUrl));

            //Setup access credentials.
            var clientCredentials = new NetworkCredential(SSRSUsername, SSRSPassword, ".");
            if (rsExec.ClientCredentials != null)
            {
                rsExec.ClientCredentials.Windows.AllowedImpersonationLevel =
                    System.Security.Principal.TokenImpersonationLevel.Impersonation;
                rsExec.ClientCredentials.Windows.ClientCredential = clientCredentials;
            }

            //This handles the problem of "Missing session identifier"
            rsExec.Endpoint.EndpointBehaviors.Add(new ReportingServicesEndpointBehavior());

            await rsExec.LoadReportAsync(null, "/" + SSRSFolderPath + "/" + ReportName, null);

            //TODO: determine parameters
            //Set the parameters asked for by the report
            StatomerReportExecutionService.ParameterValue[] reportParam = new StatomerReportExecutionService.ParameterValue[1];

            reportParam[0] = new StatomerReportExecutionService.ParameterValue();
            reportParam[0].Name = "demoParam";
            reportParam[0].Value = demoParam.ToString();

            await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");

            //run the report
            const string deviceInfo = @"<DeviceInfo><Toolbar>False</Toolbar></DeviceInfo>";
            var response = await rsExec.RenderAsync(new RenderRequest(null, null, "EXCEL", deviceInfo));

            //spit out the result
            var byteResults = response.Result;

            return byteResults;
        }

        public async static Task<byte[]> GenerateSSRSReportV2(string reportPath, Dictionary<string, object> parameters, string exportType="PDF")
        {


            // reportPath -> /folder1/folder2/ReportName
            var binding = new BasicHttpBinding(BasicHttpSecurityMode.TransportCredentialOnly);
            binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Ntlm;
            binding.MaxReceivedMessageSize = 10485760; //10MB limit

            //Create the execution service SOAP Client
            var rsExec = new ReportExecutionServiceSoapClient(binding, new EndpointAddress(SSRSReportExecutionUrl));

            //Setup access credentials.
            var clientCredentials = new NetworkCredential(SSRSUsername, SSRSPassword, ".");
            if (rsExec.ClientCredentials != null)
            {
                rsExec.ClientCredentials.Windows.AllowedImpersonationLevel =
                    System.Security.Principal.TokenImpersonationLevel.Impersonation;
                rsExec.ClientCredentials.Windows.ClientCredential = clientCredentials;
            }

            //This handles the problem of "Missing session identifier"
            rsExec.Endpoint.EndpointBehaviors.Add(new ReportingServicesEndpointBehavior());

            await rsExec.LoadReportAsync(null, reportPath, null);

            //TODO: determine parameters
            //Set the parameters asked for by the report
            StatomerReportExecutionService.ParameterValue[] reportParam = new StatomerReportExecutionService.ParameterValue[parameters.Count];
            List<string> keyList = new List<string>(parameters.Keys);

            for (int i = 0; i < parameters.Count; i++) {
                reportParam[i] = new StatomerReportExecutionService.ParameterValue();
                if (parameters[keyList[i]] == null)
                {
                    reportParam[i].Name = keyList[i];
                    reportParam[i].Value = null;
                }
                else {
                    reportParam[i].Name = keyList[i];
                    reportParam[i].Value = parameters[keyList[i]].ToString();
                }


            }

            //reportParam[0] = new StatomerReportExecutionService.ParameterValue();
            //reportParam[0].Name = "demoParam";
            //reportParam[0].Value = demoParam.ToString();

            await rsExec.SetExecutionParametersAsync(null, null, reportParam, "en-us");

            //run the report
            const string deviceInfo = @"<DeviceInfo><Toolbar>False</Toolbar></DeviceInfo>";
            var response = await rsExec.RenderAsync(new RenderRequest(null, null, exportType, deviceInfo));

            //spit out the result
            var byteResults = response.Result;

            return byteResults;
        }

    }
}
