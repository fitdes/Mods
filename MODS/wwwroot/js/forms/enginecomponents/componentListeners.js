
window.accordionMenuMemory = new Object();

function componentListeners(componentArray) {

    // Accordion menus
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            window.accordionMenuMemory[j] = !window.accordionMenuMemory[j];
            accordionMenu(j);
        });
    }

    for (var i = 0; i < componentArray.length; i++) {
        component = componentArray[i];

        // Generate table
        var tableJson = {
            table_element: component + "_viewTable",
            callBack: AddComponentColumns,
            sql_table: component
        }
        GetTableDataJson(tableJson);
    }
}

function AccordionResize(n) {
    if (!window.accordionMenuMemory[n]) {
        window.accordionMenuMemory[n] = !window.accordionMenuMemory[n];
        accordionMenu(n);
    }
    if (window.accordionMenuMemory[n]) {
        accordionMenuResize(n);
    }
}

function AddComponentColumns(params) {
    //var tableId = component + "_viewTable";
    var tableId = params.table_element;
    var component = params.sql_table;
    var componentLink = "<td><a class='formTableLink' href='/Services/EngineComponents/New" + component + "/New" + component + "/";
    var copyLinkString = "'>Copy</a></td>";
    var correctLinkString = "'>Correct</a></td>";
    $("#" + tableId).find('tr').each(function () {
        var trow = $(this);
        if (trow.index() === 0) {
            trow.prepend('<th>' + "Correct" + '</th>');
            if (tableId != "oil_viewTable" && tableId != "coolant_viewTable") { // No concession for copying Oil or Coolant
                trow.prepend('<th>' + "Copy" + '</th>');
            }
        } else {
            var myId = trow[0].className.match(/id_\d+/);
            var copyId = trow[0].className.match(/typeId_\d+/);
            if (myId) {
                myId = myId[0].substring(3, myId[0].length);
                trow.prepend(componentLink + "edt/" + myId + correctLinkString);
            }
            else {
                trow.prepend(componentLink + "edt/0" + correctLinkString);
            }
            if (copyId) {
                copyId = copyId[0].substring(7, copyId[0].length);
                trow.prepend(componentLink + "upd/" + copyId + copyLinkString);
            }
        }
    });
}