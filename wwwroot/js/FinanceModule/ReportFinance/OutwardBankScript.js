if (document.getElementById("selectAllCheckBox")) {
  document
    .getElementById("selectAllCheckBox")
    .addEventListener("change", function () {
      const label = document.getElementById("checkBoxSelectAllLabel");

      if (this.checked) {
        label.setAttribute("title", "Deselect All");
      } else {
        label.setAttribute("title", "Select All");
      }
    });
}

if (document.getElementById("outwardBankTableBody")) {
  // Delegation 
  document
    .getElementById("outwardBankTableBody")
    .addEventListener("change", function (e) {
      if (e.target.classList.contains("printCheckbox")) {
        let tbody = document.getElementById("modalOutwardBankTableBody");
        let anyChecked = (anyChecked =
          tbody.querySelectorAll(".printCheckbox:checked").length > 0);

        if (anyChecked) {
            document.getElementById('printSelectedBtn').disabled = false;
        } else {
            document.getElementById('printSelectedBtn').disabled = false;
        }
      }
    });
    // Event Click Print Selected
    document.getElementById('printSelectedBtn').addEventListener('click', function(event) {
        let tbody = document.getElementById("modalOutwardBankTableBody");
        let selectedId = Array.from(tbody.querySelectorAll('.printCheckbox:checked')).map((checkBox)=>{
            return checkBox.closest('tr').querySelector('.rowclean.OutwardTransferID_V').textContent.trim();
        });
        console.log(`Selected ID ${selectedId.join(',')}`);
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
