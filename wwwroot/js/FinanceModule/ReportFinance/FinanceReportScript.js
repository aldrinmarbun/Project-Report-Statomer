/*
  ============================================================
  ChangeLog FinanceReportScript.js
  ============================================================
  
  v1.0.0 (2025-04-23) [linkv12]
  - Initial release.
  - ✨ feat: Fetching F_DeliveryNote data from internal API

  ============================================================
*/

/*
  ============================================================
  TODO List
  ============================================================
  
  1. 🚧 WIP  : Dynnamically populate deliveryNoteTable
  2. 🚀 feat : Add reset function to reset the page state and variable value
  3. 🐛 fix  : Page state not reset on reload only CTRL+R reset the page state

  ============================================================
*/

const letterTypeElm = $("#letterType");
const dateStartElm = $("#dateStart");
const dateEndElm = $("#dateEnd");

const submitFormElm = $("#submitFormFinanceReport");
const ntBodyDeliveryNote = $("deliveryNoteTableBody");

let currTableMetadata = {
    letterType: null,
    dateStart: null,
    dateEnd: null
};



dateStartElm.on('change', function () {
    let vDateStart = new Date(dateStartElm.val());
    let vDateEnd = new Date(dateEndElm.val());

    if (vDateEnd < vDateStart) {
        dateEndElm.val(dateStartElm.val());
    }

    dateEndElm.attr('min', dateStartElm.val());

    fGetDeliveryNoteDate(uGetDeliveryNoteReport,"1", "2");
});

submitFormElm.on('click', async function () {
    // Date --> YYYY-MM-DD

    console.log("lets gooooo.");
    let vLetterType = letterTypeElm.val();
    let vDateStart = dateStartElm.val();
    let vDateEnd = dateEndElm.val();

    if (vLetterType === "invoice")
    {

    }
    else if (vLetterType === "deliverynote")
    {
        currTableMetadata.letterType = "deliverynote";
        currTableMetadata.dateStart = vDateStart;
        currTableMetadata.dateEnd = vDateEnd;

        console.log("inDelive Note");
        let oFetchResult = await fGetDeliveryNoteDate(uGetDeliveryNoteReport, vDateStart, vDateEnd);
        //console.log(oFetchResult);
        if (oFetchResult.status == 200) {


        } else {
            alert(``)

        }
    }

});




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