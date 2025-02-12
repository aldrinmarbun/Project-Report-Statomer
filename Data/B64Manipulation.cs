namespace TaxIdnProject.Data
{
    public static class B64Manipulation
    {
        public static string EncodeB64BaseToB64URL(string b64String) {

            // Replace [+] to [%2B]
            string b64_BaseChar62 = "+";
            string b64_URLChar62 = "%2B";

            // Replace [/] to [%2F]
            string b64_BaseChar63 = "/";
            string b64_URLChar63 = "%2F";

            // Replace [=] to [%3D]
            string b64_BaseCharPadding = "=";
            string b64_URLCharPadding = "%3D";





            string b64UrlEncoded = b64String.Replace(b64_BaseChar62, b64_URLChar62)
                                            .Replace(b64_BaseChar63, b64_URLChar63)
                                            .Replace(b64_BaseCharPadding, b64_URLCharPadding);



            return b64UrlEncoded;

        }

        public static string DecodeB64URLToB64Base(string b64UrlEncoded) {

            // Replace [+] to [%2B]
            string b64_BaseChar62 = "+";
            string b64_URLChar62 = "%2B";

            // Replace [/] to [%2F]
            string b64_BaseChar63 = "/";
            string b64_URLChar63 = "%2F";

            // Replace [=] to [%3D]
            string b64_BaseCharPadding = "=";
            string b64_URLCharPadding = "%3D";


            string b64String = b64UrlEncoded.Replace(b64_URLChar62, b64_BaseChar62)
                                .Replace(b64_URLChar63, b64_BaseChar63)
                                .Replace(b64_URLCharPadding, b64_BaseCharPadding);

            return b64String;


        }

    }
}
