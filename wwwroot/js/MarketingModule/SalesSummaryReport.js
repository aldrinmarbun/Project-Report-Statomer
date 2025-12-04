// Bravura for Standard Toyo Polymer
// Author: Mahfi<mahfi@bravura.co.id>
// Date  : 5 Dec 2025

// Used for Feature request on Issue #18: Sync feature for Summary Sales Report
// Need to Implement similar feature to Finance Report for Sales Summary, since our app data might be stale.


/*
  ============================================================
  ChangeLog SalesSummaryReport.js
  ============================================================
  
  v1.0.0 (2025-12-05) [Mahfi]
  - 🌱 Initial Implementation

  ============================================================
*/

/*
  ============================================================
    CLASS 
  ============================================================

*/
class PostSyncInvoiceForSalesReportDTO {
    constructor (StarDate, EndDate) {
        this.StarDate = StarDate;
        this.EndDate = EndDate;
    }
}

/*
  ============================================================
    END OF CLASS 
  ============================================================
*/

/* 
  ======================================================
    VARIABLE DECLARATION
  ======================================================  
*/

const postReSyncEndPoint = '/api/v2/invoice/SyncForSalesReport';

/* 
  ======================================================
    Function
  ======================================================  
*/

// Init
// Grab the Node required
document.addEventListener('DOMContentLoaded', () => {
    
});

const submitReportForm = async () => {
    // Get the date 
    const FromDate = document.getElementById('FromDate').value;
    const ToDate = document.getElementById('ToDate').value;

    // Check Date Validity
    // If Invalid here alert and call return;

    // Get is Sync SAP
    const syncSAPSelectNode = document.getElementById("SyncSap");
    const isSyncSap = syncSAPSelectNode.value == 'yes' ? true : false;

    // if Not Sync SAP 
    if (!isSyncSap) {
        // Just use Legacy Redirect
        redirectToNewTab_LEGACY();
    } 

    // Else 
    const pDTO = new PostSyncInvoiceForSalesReportDTO(FromDate, ToDate);
    // Call the API postReSyncEndPoint
    const res = await fPostReSyncInvoice(pDTO);
    // On 200 call Legacy Redirect Still
    if (res.statusCode == 200) {
        alert("Invoice Data(s) is updated");

        // Redirect after 2000 ms
        setTimeout(() => {
            redirectToNewTab_LEGACY();
        }, 2000);
    } else if (res.error != null ) {
        alert(`[${res.statusCode}] error : ${res.error}`);
        // No Redirect since it failed
    }
    // Else 

    // Alert user on error by taking response. 
};


const fPostReSyncInvoice = async (PostSyncDTO) => {
    let returnValue = null;
    try {
        const response = await fetch(postReSyncEndPoint, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(PostSyncDTO),
        })
        const data = await response.json();

        if (response.status == 200) {
            return {statusCode : 200, message : data.message, error: null};
        } else if (data.error) {
            // there is property error is response
            return {statusCode : response.status, message : null, error: data.error};
        } else {
            // if not 200 or 400 than I dont know just pass it all
            return {statusCode : response.status, message : data.message, error: data.error};

        }
        
        // .then((response) => {
        //     if (response.status == 200) {
        //         alert("Invoice Data(s) is updated");
        //     } else if (response.status == 400) {
        //         alert("Invalid Date selection");
        //     } else {
        //         alert(`[${response.status}] Problem in updating data`);
        //     }
        // });
    } catch (error) {
        alert(`Error occured : ${error}`);
    }

    return returnValue;
}

/*  
  ======================================================
        General Helper function
  ======================================================
*/  


// LEGACY 
function redirectToNewTab_LEGACY() {
    const FromDate = document.getElementById('FromDate').value
    const ToDate = document.getElementById('ToDate').value
    const Curr = document.getElementById('Curr').value

    if (FromDate && FromDate !== "") {
        const url = '/PreviewSalesNew/' + Curr + '/' + FromDate + '/' + ToDate;
        window.open(url, '_blank');
    }
}