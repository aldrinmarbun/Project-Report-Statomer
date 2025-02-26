// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
function encodeB64BaseToB64URL(b64String) {

    //// Replace [+] to [%2B]
    //var b64_BaseChar62 = "+";
    //var b64_URLChar62 = "%2B";

    //// Replace [/] to [%2F]
    //var b64_BaseChar63 = "/";
    //var b64_URLChar63 = "%2F";

    //// Replace [=] to [%3D]
    //var b64_BaseCharPadding = "=";
    //var b64_URLCharPadding = "%3D";

    let b64UrlEncoded = b64String.replace(/[+/=]/g, (match) => {
        switch (match) {
            case '+': return '%2B';
            case '/': return '%2F';
            case '=': return '%3D';
        }
    });

    //var b64UrlEncoded = b64String.replace(b64_BaseChar62, b64_URLChar62)
    //    .replace(b64_BaseChar63, b64_URLChar63)
    //    .replace(b64_BaseCharPadding, b64_URLCharPadding);
    


    return b64UrlEncoded;


}


function decodeB64URLToB64Base(b64UrlEncoded) {
    
    //// Replace [+] to [%2B]
    //var b64_BaseChar62 = "+";
    //var b64_URLChar62 = "%2B";

    //// Replace [/] to [%2F]
    //var b64_BaseChar63 = "/";
    //var b64_URLChar63 = "%2F";

    //// Replace [=] to [%3D]
    //var b64_BaseCharPadding = "=";
    //var b64_URLCharPadding = "%3D";




    //var b64String = b64UrlEncoded.replace(b64_URLChar62, b64_BaseChar62)
    //    .replace(b64_URLChar63, b64_BaseChar63)
    //    .replace(b64_URLCharPadding, b64_BaseCharPadding);

    let b64String = b64UrlEncoded.replace(/%2B/g, '+')
                                .replace(/%2F/g, '/')
                                .replace(/%3D/g, '=');


    return b64String;


}