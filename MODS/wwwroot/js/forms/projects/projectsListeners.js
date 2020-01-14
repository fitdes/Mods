// Constants
const projectDropDown = "project_project_dropDown";
var firstLoad = false;
window.accordionMenuMemory = new Object();

function projectsListeners() {
    
    // Elements
    var projDd = document.getElementById(projectDropDown);
    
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
    
    // Filter engine table
    $(projDd).on("change", function () {        
        if (projDd.selectedIndex === 0) {
            ResetTableFilter("projViewTable");
        }
        else {            
            var selection = projDd.options[projDd.selectedIndex].text;
            var filtParams = {
                match_low: selection,
                match_column: 4,
                match_chars: 3,
                table: "projViewTable"
            }
            //FilterTable(selection, 4, "", 3);
            FilterTableJson(filtParams);
        }
        if (!window.accordionMenuMemory[0]) {
            window.accordionMenuMemory[0] = !window.accordionMenuMemory[0];
            accordionMenu(0);
            firstLoad = true;
        }
        if (window.accordionMenuMemory[0]) {
            accordionMenuResize(0);
        }        
    });

    // Engine info
    var tableJson = {
        sql_table: "eng",
        table_element: "projViewTable",
        on_click_event: FilterTrhTable,
        callBack: AddEngineColumns
    }
    GetTableDataJson(tableJson, trhTable);
    //GetTableData("eng", "projViewTable", FilterTrhTable, AddEngineColumns);
    //var trhJson = {
    //    sql_table: "trh",
    //    table_element: "testRecHistViewTable"
    //}
    //GetTableDataJson(trhJson);
    //GetTableData("trh", "testRecHistViewTable"); // tableTestRecord, AddEngineColumns);
    // Set dd to first option
    projDd.selectedIndex = 0;

    // Short delay to allow table to load
    //setTimeout(function () { AddEngineColumns(); }, 250);
    
}

function trhTable() {
    var trhJson = {
        sql_table: "trh",
        table_element: "testRecHistViewTable"
    }
    GetTableDataJson(trhJson);
}