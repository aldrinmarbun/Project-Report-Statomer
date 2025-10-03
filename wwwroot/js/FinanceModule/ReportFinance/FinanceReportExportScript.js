/*
  ============================================================
  ChangeLog FinanceReportExportScript.js
  ============================================================

  v1.0.0 (2025-05-05) [linkv12]
  - Initial release.

  ============================================================
*/

/*
  ============================================================
  TODO List
  ============================================================
  
  1. 🚧 WIP  : 

  ============================================================
*/

/*
  ============================================================
    CLASS 
  ============================================================

*/

class PostReportFinanceDTO{
    constructor (isSyncSap, startDate, endDate, paymentStatus, partialDate) {
        this.isSyncSap = isSyncSap;
        this.startDate = startDate;
        this.endDate = endDate;
        this.paymentStatus = paymentStatus;
        this.partialDate = partialDate;
    }
}

/*
  ============================================================
    END OF CLASS 
  ============================================================
*/

// let nExportToast = $('#exportReportToast');

// $('#closeToast').on('click', function(event) {
//     nExportToast.hide();
// });

$("#exportFinRptBtn").on('click', async function(event) {
    fToggleButtonAvailability(event.target);
    // nExportToast.show();

    

    let vSyncSAP = $('input[name="sapSyncInput"]:checked').val() == "yes" ? true : false;
    let vDateStart = $('#dReportStart').val();
    let vDateEnd = $('#dReportEnd').val();
    let vPaymentStatus =  $('input[name="paymentStatus"]:checked').val();
    let vPartialDate = vPaymentStatus == "Partial" ? $('#dReportPartial').val() : null;

    // let oFetchInvoiceNumbers = await fGetInvoiceNumberDate(uGetInvoiceNumbers, vDateStart, vDateEnd);

    let vParam = new PostReportFinanceDTO(vSyncSAP, vDateStart, vDateEnd, vPaymentStatus, vPartialDate);

    let oFetchResult = await fPostUpdateInvoiceReceipt(uPostExportFinanceReport,vParam);

    // console.log(typeof(oFetchResult.status));
    if (oFetchResult.status == 200) {
        fDownloadBlob(oFetchResult);
        alert("File Downloaded !");
    } else {
        // console.log(oFetchResult);
        alert(`Export Failed :  ${oFetchResult.error}`);
    }

    console.log(vParam);
    

    fToggleButtonAvailability(event.target);
});


// Export Receipt Date
$("#exportFinRptReceiptDateBtn").on('click', async function(event) {
    fToggleButtonAvailability(event.target);
    // nExportToast.show();

    

    let vSyncSAP = $('input[name="sapSyncInput"]:checked').val() == "yes" ? true : false;
    let vDateStart = $('#dReportStart').val();
    let vDateEnd = $('#dReportEnd').val();
    let vPaymentStatus =  $('input[name="paymentStatus"]:checked').val();
    let vPartialDate = vPaymentStatus == "Partial" ? $('#dReportPartial').val() : null;

    // let oFetchInvoiceNumbers = await fGetInvoiceNumberDate(uGetInvoiceNumbers, vDateStart, vDateEnd);

    let vParam = new PostReportFinanceDTO(vSyncSAP, vDateStart, vDateEnd, vPaymentStatus, vPartialDate);

    let oFetchResult = await fPostUpdateInvoiceReceipt(uPostExportFinanceReportReceipt,vParam);

    // console.log(typeof(oFetchResult.status));
    if (oFetchResult.status == 200) {
        fDownloadBlob(oFetchResult);
        alert("File Downloaded !");
    } else {
        // console.log(oFetchResult);
        alert(`Export Failed :  ${oFetchResult.error}`);
    }

    console.log(vParam);
    

    fToggleButtonAvailability(event.target);
});




/*
  ============================================================
  Quality of Life
  ============================================================
*/


// $("#exportFormPadding").height($("#syncSAPDom").innerHeight());

$('input[name="paymentStatus"]').on('change',  function(event) {
    console.log("on Change");
    let vPaymentStatus =  $('input[name="paymentStatus"]:checked').val();
    if (vPaymentStatus === "Partial") {
        // Show  partialDateDiv
        // Hide  exportFormPadding
        fToggleElement($("#exportFormPadding"), 'hidden-form');
        fToggleElement($("#partialDateDiv"), 'hidden-form');
    } else {
        fToggleElement($("#exportFormPadding"), 'hidden-form');
        fToggleElement($("#partialDateDiv"), 'hidden-form');
    }

});

const fToggleElement = (nElement, vClassName) => { 
    $(nElement).toggleClass(vClassName);
};



/*
    Generic Function
*/

const fPostUpdateInvoiceReceipt = async (uPostInvoiceUpdateReceipt, vParam) =>  {
    let uPostUpdateInvoiceReceipt = uPostInvoiceUpdateReceipt;
    let fetchResult = new Object();
    fetchResult.status = 0;
    fetchResult.statusText = null;
    fetchResult.filename = 'report.xlsx';               // Default Filename
    fetchResult.data = null;                            // Blob data
    fetchResult.error = 'default error';

    try {
        let response = await fetch(uPostUpdateInvoiceReceipt,{
            method: 'POST',
            headers: {
                'Content-Type': 'application/json' 
            },
            body: JSON.stringify(vParam)
        });
        
        fetchResult.status = response.status;
        fetchResult.statusText = response.statusText; 

        if (response.ok) {
            fetchResult.filename = response.headers.get('X-Report-FileName');
            try {
                fetchResult.data = await response.blob();
            } catch (err){
                
                console.error(`error : ${err}`);
            }
        } else if (response.status == 400) {

            try {
                let vTemp = await response.json();
                fetchResult.error = vTemp.err;
            } catch (err) {
                fetchResult.error = err;
            }
        }

    }
    catch (error) {
        console.error(`error : ${error}`);
    }
    return fetchResult;


};

const fDownloadBlob = (vFetchResult) => {

    console.log("in download blov");
    let tempUrl = URL.createObjectURL(vFetchResult.data);
    let $anchorElm = $('<a>', {
        href: tempUrl,
        download: vFetchResult.filename,
    });

    $('body').append($anchorElm);
    $($anchorElm)[0].click();
    $($anchorElm).remove();

    URL.revokeObjectURL(tempUrl);

};

const fGetInvoiceNumberDate = async (uInvoice, vDateStart, vDateEnd) => {

    let uGetInvoiceNumberInterval = uInvoice + `?startDate=${vDateStart}&endDate=${vDateEnd}`;

    let fetchResult = new Object();
    fetchResult.status = 0;
    fetchResult.statusText = null;
    fetchResult.data = null;


    try {
        let response = await fetch(uGetInvoiceNumberInterval);
        fetchResult.status = response.status;
        fetchResult.statusText = response.statusText; 

        let data = null;
        try {
            fetchResult.data = await response.json();
        } catch (err){
            console.error(`error : ${err}`);
        }
    }
    catch (error) {
        console.error(`error : ${error}`);
    }
    return fetchResult;
};


// Toggling a button avaibility -- or any input element really
const fToggleButtonAvailability = (nButton) => {
    let $isDisabled = $(nButton).prop('disabled');
    $(nButton).prop('disabled', !$isDisabled);
};