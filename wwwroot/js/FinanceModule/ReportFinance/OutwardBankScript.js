if (document.getElementById("selectAllCheckBox")) {
  document
    .getElementById("selectAllCheckBox")
    .addEventListener("change", function () {
      const label = document.getElementById("checkBoxSelectAllLabel");
      let tbody = document.getElementById("outwardBankTableBody");
      if (this.checked) {
        label.setAttribute("title", "Deselect All");
        tbody.querySelectorAll(".printCheckbox").forEach((checkbox) => {
          checkbox.checked = true;
        });
      } else {
        label.setAttribute("title", "Select All");
        tbody.querySelectorAll(".printCheckbox").forEach((checkbox) => {
          checkbox.checked = false;
        });
      }

        let anyChecked = tbody.querySelectorAll(".printCheckbox:checked").length > 0;

        if (anyChecked) {
          document.getElementById("printSelectedBtn").disabled = false;
        } else {
          document.getElementById("printSelectedBtn").disabled = true;
        }
    });
}

if (document.getElementById("outwardBankTableBody")) {
  // Delegation
  document
    .getElementById("outwardBankTableBody")
    .addEventListener("change", function (e) {
      if (e.target.classList.contains("printCheckbox")) {
        console.log("a checkbox event is fired");
        let tbody = document.getElementById("outwardBankTableBody");
        let anyChecked = tbody.querySelectorAll(".printCheckbox:checked").length > 0;

        if (anyChecked) {
          document.getElementById("printSelectedBtn").disabled = false;
        } else {
          document.getElementById("printSelectedBtn").disabled = true;
        }
      }
    });
  // Event Click Print Selected
  document
    .getElementById("printSelectedBtn")
    .addEventListener("click", async function (event) {
      let tbody = document.getElementById("outwardBankTableBody");
      let selectedId = Array.from(
        tbody.querySelectorAll(".printCheckbox:checked")
      ).map((checkBox) => {

        const row = checkBox.closest('tr');
        checkBox
          .closest("tr")
          .querySelector(".rowclean.OutwardTransferID_V")
          .textContent.trim();
        return {
          id: row.querySelector(".rowclean.OutwardTransferID_V").textContent.trim(),
          postingDate: row.querySelector(".rowclean.OutwardPostindDate_V").textContent.trim(),

        }
      });

      let vParam = selectedId;

      if (vParam.length >= 1) {
        let oFetchResult = await fPostUpdateInvoiceReceipt(
          uPostExportMassReport,
          vParam
        );

        // console.log(typeof(oFetchResult.status));
        if (oFetchResult.status == 200) {
          fDownloadBlob(oFetchResult);
          alert("File Downloaded !");
        } else {
          // console.log(oFetchResult);
          alert(`Export Failed :  ${oFetchResult.error}`);
        }
      }
      console.log(`Selected ID ${selectedId.join(",")}`);
    });
}

class OutwardBankItem {
  constructor(ID, OutwardBankID, Desc) {
    this.ID = ID;
    this.OutwardBankID = OutwardBankID;
    this.Description = Desc;
  }
}

//Listen for button ID = SaveOutwardItem
document
  .getElementById("SaveOutwardItem")
  .addEventListener("click", (event) => {
    saveOutwardItem(event);
  });

//Update function for Outward -> from #modalOutwardBankTableBody
function saveOutwardItem(event) {
  let listItem = [];
  $("#modalOutwardBankTableBody")
    .find("tr")
    .each(function (index, outwardItemRow) {
      let itemID = $(outwardItemRow).find(".OutwardTransferID_V").text().trim();
      let itemDesc = $(outwardItemRow)
        .find("td.DescriptionCol")
        .find("input")
        .val();
      let ID = $(outwardItemRow).find(".ID_V").val();

      let BankItem = new OutwardBankItem(ID, itemID, itemDesc);

      listItem.push(BankItem);
    });

  console.log(listItem);

  //Temporary Solution -> needs to be maintain
  //fPatchData("https://localhost:5001/api/v2/finance/outwarditem/", listItem);
  console.log("/api/v2/finance/outwarditem/");
  fPatchData("/api/v2/finance/outwarditem/", listItem);
}

//General patch data function
const fPatchData = (uPatchUrl, vUpdatedData) => {
  try {
    if (vUpdatedData.length == 0) {
      alert(`No data need to be updated.`);
    } else {
      try {
        fetch(uPatchUrl, {
          method: "PATCH",
          headers: {
            "Content-Type": "application/json",
          },
          body: JSON.stringify(vUpdatedData),
        }).then((response) => {
          if (response.status == 200) {
            alert("Data is updated");
          } else if (response.status == 207) {
            alert("Some data is NOT updated");
          } else {
            alert(`[${response.status}] Problem in updating data`);
          }
        });
      } catch (error) {
        alert(`Error occured : ${error}`);
      }
    }
  } catch (error) {
    alert(`Error occured : ${error}`);
  }
};

const fPostUpdateInvoiceReceipt = async (uPostInvoiceUpdateReceipt, vParam) => {
  let uPostUpdateInvoiceReceipt = uPostInvoiceUpdateReceipt;
  let fetchResult = new Object();
  fetchResult.status = 0;
  fetchResult.statusText = null;
  fetchResult.filename = "report.pdf"; // Default Filename
  fetchResult.data = null; // Blob data
  fetchResult.error = "default error";

  try {
    let response = await fetch(uPostUpdateInvoiceReceipt, {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(vParam),
    });

    fetchResult.status = response.status;
    fetchResult.statusText = response.statusText;

    if (response.ok) {
      fetchResult.filename = response.headers.get("X-Report-FileName");
      try {
        fetchResult.data = await response.blob();
      } catch (err) {
        console.error(`error : ${err}`);
      }
    } else if (response.status == 400) {
      try {
        let vTemp = await response.json();
        fetchResult.error = vTemp.message;
      } catch (err) {
        fetchResult.error = err;
      }
    }
  } catch (error) {
    console.error(`error : ${error}`);
  }
  return fetchResult;
};

const fDownloadBlob = (vFetchResult) => {
  console.log("in download blov");
  let tempUrl = URL.createObjectURL(vFetchResult.data);
  let $anchorElm = $("<a>", {
    href: tempUrl,
    download: vFetchResult.filename,
  });

  $("body").append($anchorElm);
  $($anchorElm)[0].click();
  $($anchorElm).remove();

  URL.revokeObjectURL(tempUrl);
};
