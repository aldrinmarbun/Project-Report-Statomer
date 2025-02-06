using System.Text;
//using System.Text.Json;
using Newtonsoft.Json;


namespace TaxIdnProject.Models
{
    public class CustomException
    {

        public int errorCode;
        public string message;
        public string detail;

        public string? backUrl = null;
        public string? requestId = null;

        public string base64Object;

        public CustomException(int errorCode, string stringText, string detail) {
            // Arbiterary
            this.errorCode = errorCode;
            this.message = stringText;
            this.detail = detail;
        }

        public CustomException(int errorCode, string stringText, string detail, string url) {
            // Arbiterary
            this.errorCode = errorCode;
            this.message = stringText;
            this.detail = detail;
            this.backUrl = url;
        }

        public CustomException(string b64) {

            try {
                string b = Encoding.ASCII.GetString(Convert.FromBase64String(b64));
                CustomException e = JsonConvert.DeserializeObject<CustomException>(b); //.Deserialize<CustomException>(b);
                this.errorCode = e.errorCode;
                this.message = e.message;
                this.detail = e.detail;
                this.backUrl = e.backUrl;
                this.requestId = e.requestId;
            } catch {
                this.errorCode = -1;
                this.message = "Malformed Error";
                this.detail = "Caused by misformated parameter.";
            }
            

        
        }

        public CustomException() { }


        public string getSerializedB64() {
            CustomException ee = new CustomException();

            ee.message = this.message;
            ee.detail = this.detail;
            ee.errorCode = this.errorCode;
            ee.backUrl = this.backUrl;
            ee.requestId = this.requestId;

            return Convert.ToBase64String(Encoding.ASCII.GetBytes(JsonConvert.SerializeObject(ee)));
        }

    }
}
