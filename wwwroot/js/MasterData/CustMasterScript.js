/*
  ============================================================
    CLASS 
  ============================================================

*/
class PatchDTOPCustMaster {
    constructor (companyCode, 
        npwp, address,
        address2, address3,
        phonenumber1, phonenumber2,
        email,bankCode, isOverwritable) {
        this.companyCode = companyCode;
        this.npwp = npwp;
        this.address = address;
        this.address2 = address2;
        this.address3 = address3;
        this.phonenumber1 = phonenumber1;
        this.phonenumber2 = phonenumber2;
        this.email = email;
        this.bankCode=bankCode;
        this.isOverwritable = isOverwritable;
    }
}


/*
  ============================================================
    END OF CLASS 
  ============================================================
*/


$("#bUpdateCustMaster").on('click', function(event) {
    fPatchPCustMaster();


});

const showingModalDetail_PCust = (compCode) => {
    let apiAddress = uGetPCustDetail;
    apiAddress = apiAddress.concat(compCode);
    let ajaxRequest = new XMLHttpRequest();
    ajaxRequest.onreadystatechange = function () {
        if (ajaxRequest.readyState == 4) {
            if (ajaxRequest.status == 200) {
                // console.log(ajaxRequest.responseText);
                respText = ajaxRequest.responseText;
                let messagesArray = JSON.parse(respText);

                // console.log(messagesArray);

                let compCodeModalVal = document.getElementById("compCode_TextModal");
                let compNameModalVal = document.getElementById("compName_TextModal");
                let compNPWPInput     = $("#compNPWP");

                compCodeModalVal.innerHTML = messagesArray.companyCode;
                compNameModalVal.innerHTML = messagesArray.companyName;
                compNPWPInput.val(messagesArray.npwp);
                $("#compAddress1").val(messagesArray.address);
                $("#compAddress2").val(messagesArray.address2);
                $("#compAddress3").val(messagesArray.address3);
                $("#compPhoneAddress").val(messagesArray.phoneNumber1);
                $("#compPhoneAddress2").val(messagesArray.phoneNumber2);
                $("#compEmail").val(messagesArray.email);

                let vBankCode = messagesArray.bankCode;
                

                // Set it to placeholder 
                // In case no value 
                $("#compBankCode").val("*");

                // Check Again if the value is in Select
                $("#compBankCode option").each(function() {
                    if ($(this).val() === vBankCode) {
                        $("#compBankCode").val($(this).val());
                    }
                });


                if (messagesArray.isOverwritable == 'y' || messagesArray.isOverwritable == null){
                    $($("#compIsOverwritable")[0]).prop("checked", true);

                } else {
                    $($("#compIsOverwritable")[0]).prop("checked", false);

                }
            }

        }

    }


    ajaxRequest.open('GET', apiAddress);
    ajaxRequest.send();


}


const fPatchPCustMaster = () => {
    
    let oPatchDTOPCustMaster  = new PatchDTOPCustMaster();
    
    oPatchDTOPCustMaster.companyCode = $("#compCode_TextModal").text();
    oPatchDTOPCustMaster.npwp = fSanitizeUserInput($("#compNPWP").val())    ;  
    oPatchDTOPCustMaster.address = fSanitizeUserInput($("#compAddress1").val());
    oPatchDTOPCustMaster.address2 = fSanitizeUserInput($("#compAddress2").val());
    oPatchDTOPCustMaster.address3 =  fSanitizeUserInput($("#compAddress3").val());
    oPatchDTOPCustMaster.phonenumber1 = fSanitizeUserInput($("#compPhoneAddress").val());
    oPatchDTOPCustMaster.phonenumber2 =  fSanitizeUserInput($("#compPhoneAddress2").val());
    oPatchDTOPCustMaster.email =  fSanitizeUserInput($("#compEmail").val());
    oPatchDTOPCustMaster.bankCode = $("#compBankCode").val() == "*" ? null :  $("#compBankCode").val();

    oPatchDTOPCustMaster.isOverwritable =  $($("#compIsOverwritable")[0]).prop("checked") ? "y" : "n";

    console.log(oPatchDTOPCustMaster);
    fPatchData(uGetPCustDetail,oPatchDTOPCustMaster);



}




// Try sanitize the uset input
// Only allow a-z A-Z 0-9 _.- 
const fSanitizeUserInput = (vUserInput) => {
    return vUserInput.replace(/["'`]/g, '');
}


const fPatchData =  (uPatchUrl, vUpdatedData) => {

    try {
        if (vUpdatedData.length == 0) {
            alert (`No data need to be updated.`)
        } else {
            try {
                fetch(uPatchUrl,{
                    method: 'PATCH',
                    headers: {
                        'Content-Type': 'application/json' 
                    },
                    body: JSON.stringify(vUpdatedData)
                }).then (response => {
                    if (response.status == 200) {
                        alert('Data is updated');
                    } else if (response.status == 207) {
                        alert('Some data is NOT updated');
                    } else {
                        alert(`[${response.status}] Problem in updating data`);
                    }

                })

            } catch (error) {
                alert(`Error occured : ${error}`);

            }


        }    

    } catch (error) {
        alert(`Error occured : ${error}`);

    }


};