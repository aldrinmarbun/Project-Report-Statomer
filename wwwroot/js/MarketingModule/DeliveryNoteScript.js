class DeliveryNoteItem {
    constructor(ID, DeliveryNoteID, Note) {
        this.ID = ID;
        this.DeliveryNoteID = DeliveryNoteID;
        this.Description = Note;
    }
}

class DeliveryNote {
    constructor(DeliveryNoteID, Driver, ContainerNo, SealNo, KendaraanNo) {
        this.DeliveryNoteID = DeliveryNoteID;
        this.Driver = Driver;
        this.ContainerNo = ContainerNo;
        this.SealNo = SealNo;
        this.KendaraanNo = KendaraanNo;
    }
}

//Listen for button ID = SaveDeliveryNote
document
    .getElementById("SaveDeliveryNote")
    .addEventListener("click", (event) => {
        saveOutwardItem(event);
        console.log("Edit Save Item");
        saveHeader(event);
        console.log("Edit Save Header");
    });

//Update function for Outward -> from #modalDelivNoteTableBody
function saveOutwardItem(event) {
    let listItem = [];
    $("#modalDelivNoteTableBody")
        .find("tr")
        .each(function (index, DN_ItemRow) {
            let itemID = $(DN_ItemRow).find(".DeliveryNoteID_V").text().trim();
            let itemDesc = $(DN_ItemRow)
                .find("td.DescriptionCol")
                .find("textarea")
                .val();
            let ID = $(DN_ItemRow).find(".ID_V").val();

            let DN_Item = new DeliveryNoteItem(ID, itemID, itemDesc);
            listItem.push(DN_Item);
        });

    //Temporary Solution -> needs to be maintain
    //console.log("/api/v2/DeliveryNoteUpdate/");
    console.log(listItem);
    fPatchData("/api/v2/deliverynote/DeliveryNoteUpdate/", listItem);
}

function saveHeader(event) {
    
    let Driver = document.getElementById("Pengemudi").value;
    let ContainerNo = document.getElementById("ContainerNo").value;
    let DeliveryNoteID = document.getElementById("DeliveryNoteValue").value;
    let SealNo = document.getElementById("SealNo").value;
    let KendaraanNo = document.getElementById("KendaraanNo").value;
    console.log(KendaraanNo);
    let UpdateData = new DeliveryNote(DeliveryNoteID, Driver, ContainerNo, SealNo, KendaraanNo);
    fPatchData("/api/v2/deliverynote/HeaderUpdate/", UpdateData)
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