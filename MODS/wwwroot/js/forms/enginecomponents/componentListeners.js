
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
        //switch (component) {
        //    case "turb":
        //        tableJson.sql_table = "tur";
        //        break;
        //    case "cam":
        //        tableJson.sql_table = "cam";
        //        break;
        //    case "head":
        //        tableJson.sql_table = "hea";
        //        break;
        //    case "piston":
        //        tableJson.sql_table = "pis";
        //        break;
        //    case "injector":
        //        tableJson.sql_table = "inj";
        //        break;
        //    case "oil":
        //        tableJson.sql_table = "oil";
        //        break;
        //    case "coolant":
        //        tableJson.sql_table = "coo";
        //        break;
        //    default:
        //        break;
        //}
        GetTableDataJson(tableJson);
    }
    //setTimeout(function () {
    //    AccordionResize(0);
    //}, 500);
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

function AddComponentColumns(tableId){
    // Copy and Correct columns
    // Services/EngineComponents/NewBoost/NewBoost/
    // Services/EngineComponents/NewCam/NewCam/
    var componentLink = "<td><a class='formTableLink' href='/Services/EngineComponents/New" + component + "/New" + component + "/";
    var copyLinkString = "'>Copy</a></td>";
    var correctLinkString = "'>Correct</a></td>";
    $("#" + tableId).find('tr').each(function () {
        var trow = $(this);
        if (trow.index() === 0) {
            trow.prepend('<th>' + "Copy" + '</th>');
            trow.prepend('<th>' + "Correct" + '</th>');
        } else {
            var myId = trow[0].className.match(/Id_\d+/);
            var copyId;
            if (myId) {
                myId = myId[0].substring(3, myId[0].length)
                trow.prepend(componentLink + "upd/" + myId + copyLinkString);
                trow.prepend(componentLink + "edt/" + myId + correctLinkString);
            }
            else {
                trow.prepend(componentLink + "upd/0" + copyLinkString);
                trow.prepend(componentLink + "edt/0" + correctLinkString);
            }
        }
    });
}