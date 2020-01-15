// Constants
const projectDropDown = "project_project_dropDown";
const historyDropDown = "projects_testRecordHistory_dropDown";
var firstLoad = false;
window.accordionMenuMemory = new Object();

function projectsListeners() {
    
    // Elements
     projDd = document.getElementById(projectDropDown);
     histDd = document.getElementById(historyDropDown);
    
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
            FilterTableJson(filtParams);
        }
        AccordionResize(0);
    });

    // Test history table
    $(histDd).on("change", function () {
        if (EngineId != "" || typeof EngineId != "undefined"){
           // var selection = histDd.options[histDd.selectedIndex].text;
            GenerateTrhTable(engId);
        }
    })

    // Engine info
    var tableJson = {
        sql_table: "eng",
        table_element: "projViewTable",
        on_click_event: GenerateTrhTable,
        callBack: AddEngineColumns
    }
    GetTableDataJson(tableJson);//, trhTable);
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


function AccordionResize(n) {
    if (!window.accordionMenuMemory[n]) {
        window.accordionMenuMemory[n] = !window.accordionMenuMemory[n];
        accordionMenu(n);
        firstLoad = true;
    }
    if (window.accordionMenuMemory[n]) {
        accordionMenuResize(n);
    }
}

function GenerateTrhTable(engId) {
    EngineId = engId;
    var selection = histDd.options[histDd.selectedIndex].text;
    var tableJson = {
        table_element: "testRecHistViewTable",
        engine_id: EngineId
    }
    switch (selection) {
        case "Oil Service":
            tableJson.sql_table = "osv";
            break;
        case "Engine Health Checks":
            tableJson.sql_table = "ehc";
            break;
        case "Oil Samples":
            tableJson.sql_table = "osp";
            break;
        default: //  "Test Records Only":
            tableJson.sql_table = "trh";
            break;
    }
    GetTableDataJson(tableJson);
    setTimeout(function () {
        FilterTrhTable(EngineId);
        AccordionResize(1);
    }, 50);
}

function FilterTrhTable(engId) {
    var filtParams = { match_low: engId, table: "testRecHistViewTable" };
    FilterTableJson(filtParams);
    var test = 1;
}