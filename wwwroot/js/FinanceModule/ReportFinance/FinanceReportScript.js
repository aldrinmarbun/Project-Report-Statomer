/*
  ============================================================
  ChangeLog FinanceReportScript.js
  ============================================================

  v1.0.7 (2025-05-11) [linkv12]
  - ✨ feat : Short TermName is Used now

  v1.0.6 (2025-05-06) [linkv12]
  - ✨ feat : Filter to table on Customer Name and Invoice No.
                Now Implemented properly

  v1.0.5 (2025-05-05) [linkv12]
  - 🐛 fixed: on Change FP Print Date not
                behaving properly, typo on class name
  - ♻️ ref  : remove Export button

  v1.0.4 (2025-05-02) [linkv12]
  - ✨ feat : Implement Invoice Update using 
                patch to Finance Report
  - 💄 ui    : Improve Finance Report Invoice
                now use proper number format

  v1.0.3 (2025-04-30) [linkv12]
  - ✨ feat : Add Invoice function to Finance Report
                InvoiceDTO and GetInvoices
  
  v1.0.2 (2025-04-25) [linkv12]
  - 🐛 fixed: Update delivery note can't be done on 
                empty receivedDate
  
  v1.0.1 (2025-04-25) [linkv12]
  - ✨ feat : Dynamically populate deliveryNoteTable
  - 🐛 fixed: ntBodyDeliveryNote select the correct tbody now
  - ✨ feat : Add Event for recalculate remark
               and its generic function
  - ✨ feat : Update on deliverynote is now functional
  - ✨ feat : Before Updating the Table for DeliveryNote now, 
                all rows is cleared
  - 🦺 vald : Add toggle to Save and Go button to prevent
                misclick read as multiple input
  - 🦺 saft : Add beforeunload to makesure the page reset
                and used memory is freed up
  - 🐛 fixed: Page state not reset on reload only 
                CTRL+R reset the page state
  - ✨ feat : Add reset function to reset the page state 
                and variable value
  - ✨ feat : Add Header for clarity on which data 
                to be saved or exported
  - 🦺 saft : Add input sanitation for remark Delivery Note

  v1.0.0 (2025-04-23) [linkv12]
  - Initial release.
  - ✨ feat : Fetching F_DeliveryNote data from internal API

  ============================================================
*/

/*
  ============================================================
  TODO List
  ============================================================
  
  1. 🚧 WIP  : [Optional?] Order table content

  ============================================================
*/

/*
  ============================================================
    CLASS 
  ============================================================

*/
class PatchDeliveryNoteDTO {
    constructor (deliveryNoteID, receivedDate, remark) {
        this.deliveryNoteID = deliveryNoteID;
        this.receivedDate = receivedDate;
        this.remark = remark;
    }
}

class PatchInvoicesDTO  {
    constructor (   InvoiceNumber,
                    ReceiptPODate, 
                    InvoiceFPPrintDate,
                    InvoiceSentEmailDate,
                    InvoiceConfirmedSentEmailDate,
                    InvoiceSentLetterDate,
                    Remark
                ){
        
        this.InvoiceNumber = InvoiceNumber;
        this.ReceiptPODate = ReceiptPODate;
        this.InvoiceFPPrintDate = InvoiceFPPrintDate;
        this.InvoiceSentEmailDate = InvoiceSentEmailDate;
        this.InvoiceConfirmedSentEmailDate = InvoiceConfirmedSentEmailDate;
        this.InvoiceSentLetterDate = InvoiceSentLetterDate;
        this.Remark = Remark;
 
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


const letterTypeElm = $("#letterType");
const dateStartElm = $("#dateStart");
const dateEndElm = $("#dateEnd");

const defDateStart = dateStartElm.val();
const defDateEnd = dateEndElm.val();

const submitFormElm = $("#submitFormFinanceReport");

const nDeliveyNoteTable = $("#deliveryNoteTable");
const ntBodyDeliveryNote = $("#deliveryNoteTableBody");

const nInvoiceTable  = $("#invoiceTable");
const nInvoiceTableBody = $("#invoiceTableBody");


//  This is for the description
//  So user will know which data will be saved and exported
const nDescriptionHeader = $('#descriptionHeader');
const nDescriptionLetterType = $('#letterTypeHeader');
const nDescriptionInterval = $('#formatedDateHeader');

const nSaveBtn = $("#saveBtn");

let currFilterMetaData = {
    invoiceNo:  "",
    custName:   ""
}

let currTableMetadata = {
    letterType: null,
    dateStart: null,
    dateEnd: null
};

// Ehh, list all of the url ever used
let currURLsAllocation = [];


dateStartElm.on('change', function () {
    let vDateStart = new Date(dateStartElm.val());
    let vDateEnd = new Date(dateEndElm.val());

    if (vDateEnd < vDateStart) {
        dateEndElm.val(dateStartElm.val());
    }

    dateEndElm.attr('min', dateStartElm.val());
});


submitFormElm.on('click', async function (event) {


    // Disable it
    fToggleButtonAvailability(event.target);
    // Date --> YYYY-MM-DD
    
    //console.log("lets gooooo.");
    let vLetterType = letterTypeElm.val();
    let vDateStart = dateStartElm.val();
    let vDateEnd = dateEndElm.val();


    $("#submitClearFilter").click();
    // Hide header and table
    fHideOnSaveBtnClick();
    
    

    // $('#descriptionHeader').toggleClass('hidden');

    if (vLetterType === "invoice")
    {
        fSetHeaderValue('@ Invoice', vDateStart,vDateEnd);
        fshowElement(nDescriptionHeader);
        fshowElement(nDescriptionLetterType);
        fHideElement($('#deliveryNoteFilter'));
        fHideElement($("#paddingHeader"));

        currTableMetadata.letterType = "invoice";
        currTableMetadata.dateStart = vDateStart;
        currTableMetadata.dateEnd = vDateEnd;


        //console.log("in Invoice");
        let oFetchResult = await fGetInvoiceDate(uGetInvoiceReport, vDateStart, vDateEnd);
        oFetchResult.data = oFetchResult.data ?? [];
        if (oFetchResult.status == 200 && oFetchResult.data.length > 0) {
            fPopulateInvoiceTableBody(nInvoiceTableBody, oFetchResult.data);
            // Show last
            fshowElement(nInvoiceTable);
        } else if (oFetchResult.status == 200 && oFetchResult.data.length == 0) {
            alert(`No Invoice Data for  [${vDateStart}] to [${vDateEnd}]`);
        } else {
            alert(`Something went wrong : [${oFetchResult.status}] ${oFetchResult.statusText}`);
        }



    }
    else if (vLetterType === "deliverynote")
    {
        fSetHeaderValue('@ Delivery Note', vDateStart,vDateEnd);
        fshowElement(nDescriptionHeader);
        fshowElement(nDescriptionLetterType);
        fshowElement($('#deliveryNoteFilter'));
        fHideElement($("#paddingHeader"));
        
        currTableMetadata.letterType = "deliverynote";
        currTableMetadata.dateStart = vDateStart;
        currTableMetadata.dateEnd = vDateEnd;

        //console.log("inDelive Note");
        let oFetchResult = await fGetDeliveryNoteDate(uGetDeliveryNoteReport, vDateStart, vDateEnd);
        oFetchResult.data = oFetchResult.data ?? [];
        //console.log(oFetchResult);
        if (oFetchResult.status == 200 && oFetchResult.data.length > 0) {
            fPopulateDeliveryNoteTableBody(ntBodyDeliveryNote, oFetchResult.data);
            fshowElement(nDeliveyNoteTable);
        } else if (oFetchResult.status == 200 && oFetchResult.data.length == 0) {
            alert(`No Delivery Note Data for  [${vDateStart}] to [${vDateEnd}]`);
        } else {
            alert(`Something went wrong : [${oFetchResult.status}] ${oFetchResult.statusText}`);
        }

        
    }

    // Enable it again
    fToggleButtonAvailability(event.target);

});


nSaveBtn.on('click', function (event) {
    console.log("Save button clicked!");

    fToggleButtonAvailability(event.target);


    let uPatchDeliveryNoteURL = uPatchDeliveryNote;

    if (currTableMetadata.letterType != null) {
        //invoice  -- deliverynote
        if (currTableMetadata.letterType == "invoice") {
            let vChanged = fGetUpdatedInvoice(nInvoiceTableBody);

            //console.log(vChanged);
            fPatchData(uPatchInvoice, vChanged);

        } else if (currTableMetadata.letterType == "deliverynote") {
            
            let vChanged = fGetUpdatedDeliveryNote(ntBodyDeliveryNote);
            fPatchData(uPatchDeliveryNoteURL,  vChanged);
        } else {
            alert(`Something went wrong.`);

        }

    } else {
        alert(`Please click go.`);
    }

    fToggleButtonAvailability(event.target);
});

/*
  ============================================================
    DeliveryNote
  ============================================================
*/
const fGetDeliveryNoteDate = async (uDeliveryNote, vDateStart, vDateEnd) => {

    let uGetDeliveryNoteIterval = uDeliveryNote + `?startDate=${vDateStart}&endDate=${vDateEnd}`;

    let fetchResult = new Object();
    fetchResult.status = 0;
    fetchResult.statusText = null;
    fetchResult.data = null;


    try {
        let response = await fetch(uGetDeliveryNoteIterval);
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
const fPopulateDeliveryNoteTableBody = (nTableBody, vData) => {

    //
    fDeleteDeliveryNoteRows(nTableBody);
    // 
    vData.forEach(vDeliveryNote => {
        try {
            fAddDeliveyNoteRow(nTableBody, vDeliveryNote);

        } catch (error) {
            console.error(`[Error] ${vDeliveryNote.deliveryNoteID}, cause ${error}`)
        }

    });
};
const fAddDeliveyNoteRow = (nTableBody, vData) => { 
    try {
        let trow = $('<tr></tr>');
        
        let custCode = $('<td class="invoiceNumColumn"></td>').text(vData.invoiceID);
        let custName = $('<td class="customerNameColumn"></td>').text(vData.customerName);
        let delivNoteNo = $('<td class="deliveryNoteNum"></td>').text(vData.deliveryNoteID);

        

        let vDeliveryDateString = vData.deliveryDate;
        vDeliveryDateString = vDeliveryDateString == null || vDeliveryDateString == undefined
                      ? ""
                      : vData.deliveryDate.substring(0, vData.deliveryDate.indexOf("T"));

        
        
        let deliveryDateColumn =  $('<td class="colDeliveryDate"></td>');
        let deliveryDateInput = $(`<input disabled type="date" class="deliveryDate" value="${vDeliveryDateString}">`);
        deliveryDateColumn.append(deliveryDateInput); 


        let transporterCode = $('<td></td>').text(
            (typeof vData.transporterCode !== 'string' || !vData.transporterCode ) 
            ? '' 
            : vData.transporterCode.substring(0,3)
        
        );
        
        let vReceivedDateString = vData.receiveDate;
        vReceivedDateString = vReceivedDateString == null || vReceivedDateString == undefined
                      ? ""
                      : vData.receiveDate.substring(0, vData.receiveDate.indexOf("T"));

        
        
        let receivedDateColumn =  $('<td class="colReceivedDate .column-no-padding"></td>');
        let receivedDateInput = $(`<input type="date" class="receivedDate" value="${vReceivedDateString}">`);
        receivedDateColumn.append(receivedDateInput); 

        
        let vInterval = fCalculateIntervalinDays(vDeliveryDateString, vReceivedDateString);
        vInterval = vInterval == null ? '' : vInterval;
        let deliveryInteval = $('<td class="deliveryInterval"></td>').text(vInterval);

        let remarkCol = $('<td class="colRemark"></td>');
        let vRemark = vData.remark;
        vRemark = vRemark == null || vRemark == undefined
                      ? ''
                      : vRemark;

        let remarkInput = $(`<input type="text" class="remarkInput" value="${vRemark}">`);
        remarkCol.append(remarkInput);
        let isUpdateCol = $('<td class="colIsUpdate hidden-column"></td>').text(0);

        // Adding dynamic calculaiton
        receivedDateInput.on('change', function(event) {
            fReceivedDateChangeHandler(event.target);

        });
        
        remarkInput.on('change', function(event) {
            fRemarkChangeHandler(event.target);
        });

        trow.append(delivNoteNo, custCode, custName,  
                    deliveryDateColumn, transporterCode, receivedDateColumn, 
                    deliveryInteval, remarkCol, isUpdateCol);
        nTableBody.append(trow);


    }
    catch (error) {
        throw error;
    }
};
const fDeleteDeliveryNoteRows = (nTableBody) => { 
    // Remove EventListener
    $(nTableBody).off('change', 'input.remarkInput').off('change', 'input.receivedDate');
    // Remove All Rows
    $(nTableBody).empty();

};
const fReceivedDateChangeHandler = (nReceivedDateInput) => {
    let $row = $(nReceivedDateInput).closest('td').closest('tr');
    
    let vReceivedDateString = $(nReceivedDateInput).val();
    let vDeliveryDateString = $row.find('td.colDeliveryDate').find('input.deliveryDate').val();

    // Manipulation
    $row.find('td.colIsUpdate').text(1);
    $row.find('td.deliveryInterval').text(fCalculateIntervalinDays(vDeliveryDateString, vReceivedDateString));

};

const fRemarkChangeHandler = (nRemark) => {
    let $nRemark = $(nRemark);
    $nRemark.val(fSanitizeUserInput($nRemark.val()));

    let $row = $(nRemark).closest('td').closest('tr');
    $row.find('td.colIsUpdate').text(1);
};

const fGetUpdatedDeliveryNote = (nTableBody) => {
    let results = [];
    let $nTableBody = $(nTableBody);
    
    $nTableBody.find('tr').each(function (index, element) {

        let $isUpdate = $(this).find('td.colIsUpdate').text().trim() == "1";
        if ($isUpdate) {
            let vDeliveryNoteID = $(this).find('td.deliveryNoteNum').text().trim();
            let vReceivedDate = $(this).find('td.colReceivedDate').find('input.receivedDate').val();
            let vRemark = $(this).find('td.colRemark').find('input.remarkInput').val();

            vReceivedDate = vReceivedDate == "" ? null : vReceivedDate;

            let vContainer = new PatchDeliveryNoteDTO(vDeliveryNoteID, vReceivedDate, vRemark);
            //console.log(vContainer);
            results.push(vContainer);
        }
    });

    return results;
};


/*
  ============================================================
    END OF DeliveryNote
  ============================================================
*/
/*
  ============================================================
    Invoice
  ============================================================
*/
const fGetInvoiceDate = async (uInvoice, vDateStart, vDateEnd) => {

    let uGetInvoiceIterval = uInvoice + `?startDate=${vDateStart}&endDate=${vDateEnd}`;

    let fetchResult = new Object();
    fetchResult.status = 0;
    fetchResult.statusText = null;
    fetchResult.data = null;


    try {
        let response = await fetch(uGetInvoiceIterval);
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

const fPopulateInvoiceTableBody = (nTableBody, vData) => {

    //
    fDeleteInvoiceRows(nTableBody);
    // 
    vData.forEach(vInvoice => {
        try {
            fAddInvoiceRow(nTableBody, vInvoice);

        } catch (error) {
            console.error(`[Error] ${vInvoice.invoiceNumber}, cause ${error}`)
        }

    });
};

const fAddInvoiceRow = (nTableBody, vData) => { 
    try {

        let vNumFormat = new Intl.NumberFormat("de-DE", 
                { maximumFractionDigits: 2, minimumFractionDigits: 2 });
        let trow = $('<tr></tr>');
        
        let invoiceNumColumn = $('<td class="invoiceNumColumn"></td>').text(vData.invoiceNumber);
        let custNameColumn = $('<td class="customerNameColumn"></td>').text(vData.customerName);
        

        let invoiceDateColumn = $('<td class="invoiceDateCol"></td>')
                    .append($(`<input class="invoiceDateInput" type="date" disabled` 
                            + ` value="${fTranslateAPIDate(vData.invoiceDate)}">`));    

        let invoicePrintDateColumn = $('<td class="invoicePrintDateCol"></td>')
                    .append($(`<input class="invoicePrintDateInput" type="date" disabled` 
                            + ` value="${fTranslateAPIDate(vData.invoicePrintDate)}">`));

        // Change to term name later 
        let invoiceTermColumn = $(`<td title="${vData.termCode}"></td>`).text(vData.termName);

        let invoiceDueDateColumn = $('<td class="invoiceDueDateCol"></td>')
                    .append($(`<input class="invoiceDueDateInput" type="date" disabled` 
                            + ` value="${fTranslateAPIDate(vData.invoiceDueDate)}">`));

        let invoiceCurrColumn = $('<td></td>').text(vData.currencyCode);
        
        // Reverse Excange Rate
        let exchangeRate = (vData.exchangeRate <= 0 || vData.exchangeRate == null || vData.exchangeRate == undefined)
                         ? vNumFormat.format(0)
                         : vNumFormat.format(parseFloat((1/vData.exchangeRate)));

        let invoiceRateColumn = $('<td class="hidden-column"></td>').text(exchangeRate);                    

        let invoiceAmountColumn = $('<td style="text-align: right;"></td>').text(vNumFormat.format(parseFloat(vData.amount)));
        

        // [INPUT]
        let receiptPODateColum = $('<td class="receiptPODateCol"></td>')
                    .append($(`<input class="receiptPODateInput" type="date"` 
                            + ` value="${fTranslateAPIDate(vData.receiptPODate)}">`));

        let invoiceFPPrintDateColumn = $('<td class="invoiceFPPrintDateCol"></td>')
                    .append($(`<input class="invoiceFPPrintDateInput" type="date"` 
                            + ` value="${fTranslateAPIDate(vData.invoiceFPPrintDate)}">`));

        let invoiceSentEmailDateColumn = $('<td class="invoiceSentEmailDateCol"></td>')
                    .append($(`<input class="invoiceSentEmailDateInput" type="date"` 
                            + ` value="${fTranslateAPIDate(vData.invoiceSentEmailDate)}">`));

        let invoiceConfirmedSentEmailDateColumn = $('<td class="invoiceConfirmedSentEmailDateCol"></td>')
                    .append($(`<input class="invoiceConfirmedSentEmailDateInput" type="date"` 
                            + ` value="${fTranslateAPIDate(vData.invoiceConfirmedSentEmailDate)}">`));

        let invoiceSentLetterDateColumn = $('<td class="invoiceSentLetterDateCol"></td>')
                    .append($(`<input class="invoiceSentLetterDateInput" type="date"` 
                            + ` value="${fTranslateAPIDate(vData.invoiceSentLetterDate)}">`));

        let invoiceRemarkColumn = $('<td class="invoiceRemarkCol"></td>')
                    .append($(`<input type="text" class="invoiceRemarkInput"`
                            + ` value="${fRemarkSafety(vData.remark)}">`));
        


        // CALC_Interval_INVPrint - [CALC]  ==> PHSY_CUSTSENTDate - INV_PRINTDate                    
        let invoicePrintUntilSentColumn = $('<td class="invoicePrintUntilSentCol"></td>')
                        .text(fCalculateIntervalinDays(
                                $(invoicePrintDateColumn).find(".invoicePrintDateInput").val(),
                                $(invoiceSentLetterDateColumn).find(".invoiceSentLetterDateInput").val()    
                        ));
        
        // CALC_Interval_FPPrint] - [CALC] ==> FP_PrintDate - INV_PRINTDate
        let invoiceFPUntilSentColumn = $('<td class="invoiceFPPrintUntilSentCol"></td>')
            .text(fCalculateIntervalinDays(
                    $(invoiceFPPrintDateColumn).find(".invoiceFPPrintDateInput").val(),
                    $(invoiceSentLetterDateColumn).find(".invoiceSentLetterDateInput").val()    
            ));

        let invoiceIsUpdateColumn = $('<td class="colIsUpdate hidden-column"></td>').text(0);



        
        // Adding dynamic calculation
        // console.log($(invoiceFPPrintDateColumn));
        $(invoiceFPPrintDateColumn).find(".invoiceFPPrintDateInput").on('change', function(event) {

            // console.log("On Change FP Print Date");
            fGenericInvoiceCallbackHandler(event.target);
            let $currRow = $(event.target).closest('td').closest('tr'); 

            let vStartInvoiceFPPrintDate = $(event.target).val(); 
            let vEndDate = $currRow.find(".invoiceSentLetterDateCol").find(".invoiceSentLetterDateInput").val();

            // console.log(vStartInvoiceFPPrintDate, vEndDate);
            fAssignIntervalText($currRow.find('.invoiceFPPrintUntilSentCol'), 
                vStartInvoiceFPPrintDate, vEndDate);
        });

        $(invoiceSentEmailDateColumn).find(".invoiceSentEmailDateInput").on('change', function(event) {
            fGenericInvoiceCallbackHandler(event.target);
        });

        $(invoiceConfirmedSentEmailDateColumn).find(".invoiceConfirmedSentEmailDateInput").on('change', function(event) {
            fGenericInvoiceCallbackHandler(event.target);
        });


        $(invoiceSentLetterDateColumn).find(".invoiceSentLetterDateInput").on('change', function(event) {
            fGenericInvoiceCallbackHandler(event.target);

            let $currRow = $(event.target).closest('td').closest('tr'); 
            let vStartInvoicePrintDate = $currRow.find(".invoicePrintDateCol").find(".invoicePrintDateInput").val();
            let vStartInvoiceFPPrintDate = $currRow.find(".invoiceFPPrintDateCol").find(".invoiceFPPrintDateInput").val();

            let vEndDate = $(event.target).val();   
            
            fAssignIntervalText($currRow.find('.invoicePrintUntilSentCol'), vStartInvoicePrintDate, vEndDate);
            fAssignIntervalText($currRow.find('.invoiceFPPrintUntilSentCol'), vStartInvoiceFPPrintDate, vEndDate);

        });

        $(receiptPODateColum).find('.receiptPODateInput')
            .on('change', function(event) {
                fGenericInvoiceCallbackHandler(event.target);
            });
        

        // will loop couple of times at most -> 2x
        invoiceRemarkColumn.find('.invoiceRemarkInput')
            .on('change',null,null , function(event) {
                fGenericInvoiceCallbackHandler(event.target);
                $(event.target).val(fSanitizeUserInput($(event.target).val()))
        });

        trow.append(invoiceNumColumn, custNameColumn, invoiceDateColumn,  
                    invoicePrintDateColumn, invoiceTermColumn, invoiceDueDateColumn, 
                    invoiceCurrColumn, invoiceRateColumn, invoiceAmountColumn, receiptPODateColum,
                    invoiceFPPrintDateColumn, invoiceSentEmailDateColumn, invoiceConfirmedSentEmailDateColumn,
                    invoiceSentLetterDateColumn,  invoicePrintUntilSentColumn,
                    invoiceFPUntilSentColumn, invoiceRemarkColumn, invoiceIsUpdateColumn
                );
        nTableBody.append(trow);
    }
    catch (error) {
        throw error;
    }
};

const fGenericInvoiceCallbackHandler = (oEventEmmiter) => {
    let $currRow = $(oEventEmmiter).closest('td').closest('tr');
    $currRow.find('td.colIsUpdate').text(1);
};

const fAssignIntervalText = (nTarget, vStartDate, vEndingDate) => {
    // Text
    nTarget.text(fCalculateIntervalinDays(vStartDate, vEndingDate));
};

const fDeleteInvoiceRows = (nTableBody) => { 
    // Remove EventListener
    $(nTableBody)
        .off('change', 'input.invoiceFPPrintDateInput')
        .off('change', 'input.invoiceSentEmailDateInput')
        .off('change', 'input.invoiceConfirmedSentEmailDateInput')
        .off('change', 'input.invoiceSentLetterDateInput')
        .off('change', 'input.invoiceRemarkInput');
    // Remove All Rows
    $(nTableBody).empty();

};

const fGetUpdatedInvoice = (nTableBody) => {
    let results = [];
    let $nTableBody = $(nTableBody);
    
    $nTableBody.find('tr').each(function (index, element) {

        let $isUpdate = $(this).find('td.colIsUpdate').text().trim() == "1";
        if ($isUpdate) {

            // this.InvoiceNumber = InvoiceNumber;
            // this.InvoiceFPPrintDate = InvoiceFPPrintDate;
            // this.InvoiceSentEmailDate = InvoiceSentEmailDate;
            // this.InvoiceConfirmedSentEmailDate = InvoiceConfirmedSentEmailDate;
            // this.InvoiceSentLetterDate = InvoiceSentLetterDate;
            // this.Remark = Remark;
     

            let vInvoiceNumber = $(this).find('td.invoiceNumColumn').text().trim();
            let vReceiptPODate = $(this).find('td.receiptPODateCol').find('input.receiptPODateInput').val();
            let vInvoiceFPPrintDate = $(this).find('td.invoiceFPPrintDateCol')
                                             .find('input.invoiceFPPrintDateInput').val();
            let vInvoiceSentEmailDate = $(this).find('td.invoiceSentEmailDateCol').find('input.invoiceSentEmailDateInput').val();
            let vInvoiceConfirmedSentEmailDate = $(this).find('td.invoiceConfirmedSentEmailDateCol')
                                                        .find('input.invoiceConfirmedSentEmailDateInput').val();
            let vInvoiceSentLetterDate = $(this).find('td.invoiceSentLetterDateCol')
                                                .find('input.invoiceSentLetterDateInput').val();
            let vRemark = $(this).find('td.invoiceRemarkCol').find('input.invoiceRemarkInput').val();

            // Fix
            vReceiptPODate = vReceiptPODate == "" ? null : vReceiptPODate;
            vInvoiceFPPrintDate = vInvoiceFPPrintDate == "" ? null : vInvoiceFPPrintDate;
            vInvoiceSentEmailDate = vInvoiceSentEmailDate == "" ? null : vInvoiceSentEmailDate;
            vInvoiceConfirmedSentEmailDate = vInvoiceConfirmedSentEmailDate == "" ? null : vInvoiceConfirmedSentEmailDate;
            vInvoiceSentLetterDate = vInvoiceSentLetterDate == "" ? null : vInvoiceSentLetterDate;


            let vContainer = new PatchInvoicesDTO(
                vInvoiceNumber,             vReceiptPODate,             
                vInvoiceFPPrintDate,        vInvoiceSentEmailDate,      
                vInvoiceConfirmedSentEmailDate, 
                vInvoiceSentLetterDate,     
                vRemark
            );
            // console.log(vContainer);
            results.push(vContainer);
        }
    });

    return results;
};

/*  
    ======================================================
        Filter
    ======================================================
*/ 

let previousFilter = {
    DeliveryNo : null,
    InvoiceNo : null,
    CustName : null
}


$("#submitFilter").on('click', function(event) {
    let vDeliveryNo = fSanitizeUserInput($('#deliveryNoFilter').val());
    let vInvoiceNo = fSanitizeUserInput($('#invoiceNoFilter').val());
    let vCustName  = fSanitizeUserInput($('#custNameFilter').val()); 

    
    let currFilter = {
        DeliveryNo : vDeliveryNo,
        InvoiceNo : vInvoiceNo,
        CustName : vCustName
    }


    if  (!fIsObjectEquals(currFilter, previousFilter)) {
        fClearFilter();

        previousFilter = currFilter;
        currFilterMetaData.invoiceNo = vInvoiceNo;
        currFilterMetaData.custName = vCustName;
        currFilterMetaData.deliveryNo = vDeliveryNo;
        
        //console.log(currTableMetadata.letterType, vInvoiceNo.toUpperCase(), vCustName.toUpperCase());
        fFilterTable(currTableMetadata.letterType, vDeliveryNo.toUpperCase(), vInvoiceNo.toUpperCase(), vCustName.toUpperCase());

    } else {
        if (Object.keys(currFilter).every(k => currFilter[k] == null 
                                            || currFilter[k] == '' 
                                            || currFilter[k] == undefined)) {
        
        $("#submitClearFilter").click();                                            
        }

    }

});

$("#submitClearFilter").on('click', function(event){


    previousFilter = {
        DeliveryNo : null,
        InvoiceNo : null,
        CustName : null
    }


    $('#deliveryNoFilter').val("");
    $('#invoiceNoFilter').val("");
    $('#custNameFilter').val("");

    currFilterMetaData = {
        invoiceNo:  "",
        custName:   "",
        deliveryNo: ""
    }

    fClearFilter();


}); 

$('#invoiceNoFilter').on('change', function(event) {
    let vCleanInput = fSanitizeUserInput($(this).val());

    if (vCleanInput == $(this).val()) {
        $(this).val(vCleanInput);
    }
});

$('#custNameFilter').on('change', function(event) {
    let vCleanInput = fSanitizeUserInput($(this).val());

    if (vCleanInput == $(this).val()) {
        $(this).val(vCleanInput);
    }
});  

const fFilterTable = (vTableName, vDeliveryNoteFilter, vInvoiceNoFilter, vCustomerNameFilter) => {
    if (vTableName === "invoice" || vTableName === "deliverynote") {
        let vTableBody = vTableName === "invoice" ? $('#invoiceTableBody') : $('#deliveryNoteTableBody');
        let vColTranslattion = {
            InvoiceNo: "invoiceNumColumn",
            CustomerName: "customerNameColumn"
        };

        let vTableRows = $(vTableBody).find("tr");

        //console.log(vTableRows);
        vTableRows.each(function(index, tr){
            
            let vCurrInvoice = $(tr).find(`td.${vColTranslattion.InvoiceNo}`).text().toUpperCase();
            let vCurrCustName = $(tr).find(`td.${vColTranslattion.CustomerName}`).text().toUpperCase();
            
            
            
            let isValidRow = true ;
            isValidRow &= (vCustomerNameFilter == "") ? true : vCurrCustName.includes(vCustomerNameFilter);
            isValidRow &= (vInvoiceNoFilter == "") ? true : vCurrInvoice.includes(vInvoiceNoFilter);

            if (vTableName  === "deliverynote") {
                let vCurrDeliveyNo = $(tr).find(`td.deliveryNoteNum`).text().toUpperCase();
                isValidRow &= (vDeliveryNoteFilter == "") ? true : vCurrDeliveyNo.includes(vDeliveryNoteFilter);
            }

            if (!isValidRow) {
                //console.log(vCurrCustName, vCurrInvoice)    ;
                $(tr).addClass('hidden-row');
            }
        });
    }
};

const fClearFilter  = ()  =>  {
    $('#invoiceTableBody').find('tr.hidden-row').each(function(index, tr){
        $(tr).removeClass('hidden-row');
    });
    $('#deliveryNoteTableBody').find('tr.hidden-row').each(function(index, tr){
        $(tr).removeClass('hidden-row');
    });
};

/*  
    ======================================================
        General Helper function
    ======================================================
*/  

const fIsObjectEquals = (obja, objb) => {

    let aKeys = Object.keys(obja);
    let bKeys = Object.keys(objb);

    if (bKeys.length != aKeys.length) {
        return false;
    } else {
        return aKeys.every(k => obja[k] == objb[k]);
        
    }
    
} 

// Try sanitize the uset input
// Only allow a-z A-Z 0-9 _.- 
const fSanitizeUserInput = (vUserInput) => {
    return vUserInput.replace(/['"`<>]/g, '');
}

// Headers 
const fSetHeaderValue = (vLetterType, vDateStart, vDateEnd) => {
    nDescriptionLetterType.text(vLetterType);
    let vDateRange = `${fFormatedDate(vDateStart)} - ${fFormatedDate(vDateEnd)}`;
    nDescriptionInterval.text(vDateRange);
};

// Only usable on class .hidden  in FinanceReportStyle.css
const fshowElement = (nNode) => {
    let $nNode = $(nNode);
    $nNode.removeClass('hidden');
};
const fHideElement = (nNode) => {
    let $nNode = $(nNode);
    if (!$nNode.hasClass('hidden')) {
        $nNode.addClass('hidden');
    }
};

// Hide all ppreviously shown element
// Header and table
const fHideOnSaveBtnClick = ()  => {
    fHideElement(nDeliveyNoteTable);
    fHideElement(nInvoiceTable);
    fHideElement(nDescriptionHeader);
    fHideElement(nDescriptionLetterType);
};

// Toggling a button avaibility -- or any input element really
const fToggleButtonAvailability = (nButton) => {
    let $isDisabled = $(nButton).prop('disabled');
    $(nButton).prop('disabled', !$isDisabled);
};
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
const fCalculateIntervalinDays = (vDateStart, vDateEnd) => {
    let oneDayinMilis = 24 * 60 * 60 * 1000;

    if (!((vDateStart == "" || vDateStart == null || vDateStart == undefined) || 
          (vDateEnd == "" || vDateEnd == null || vDateEnd == undefined))    
    ) {
        try {
            let vStartingDate = new Date(vDateStart);
            let vEndingDate = new Date(vDateEnd);
        
            if (vEndingDate < vStartingDate) {
                return null;
            } else {
                return Math.round(Math.abs((vStartingDate - vEndingDate) / oneDayinMilis));
            }
        } catch {
            return null;
        }

    } else {
        return null;
    }
    

};
// Page reset 
const fResetPage = () => {


    // Reset this one
    currTableMetadata = {
        letterType: null,
        dateStart: null,
        dateEnd: null
    };

    currFilterMetaData = {
        invoiceNo:  "",
        custName:   "",
        deliveryNo: ""
    }
    // Hide the table
    fHideElement(nInvoiceTable);
    fHideElement(nDeliveyNoteTable);

    // Reset it to default
    dateStartElm.val(defDateStart);
    dateEndElm.val(defDateEnd);
    dateEndElm.attr('min', dateStartElm.val());

};

// ISO 8601 # YYYY-MM-DD
const fFormatedDate = (vDateString) =>  {


    // Custom format: 'Month Date, Year' (e.g., "April 25, 2025")
    return formattedDate = (new Date(vDateString)).toLocaleDateString('en-US', {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    });

}

const fTranslateAPIDate = (vDateString) => {
    return  (vDateString == null || vDateString == undefined)
                ? ""
                : vDateString.substring(0, vDateString.indexOf("T"));

};

const fRemarkSafety = (vRemark) => {
    return (vRemark == null || vRemark == undefined)
        ? ''
        : fSanitizeUserInput(vRemark);

};

// Clearing up and reseting the page
window.onbeforeunload = () => {
    // Free up all url
    // cuz im paranoid like that
    currURLsAllocation.forEach((vUrl) => {
        window.URL.revokeObjectURL(vUrl);
    });

    // Reset the page state
    fResetPage();
};