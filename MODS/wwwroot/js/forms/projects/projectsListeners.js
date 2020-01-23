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
        if (typeof EngineId === "undefined" || EngineId === "") {

        }
        else {
            GenerateTrhTable(EngineId);
        }
    })

    // Engine info
    var tableJson = {
        sql_table: "eng",
        table_element: "projViewTable",
        on_click_event: GenerateTrhTable,
        callBack: AddEngineColumns
    }
    GetTableDataJson(tableJson);
    // Set dd to first option
    projDd.selectedIndex = 0;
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
    var testRecHistParams = GetTableDataJson(tableJson);
    // AJAX to set HTTP context values for engine and project for when linking to TestRecords
    var params = {
        engNum: "EngNum",
        project: "Project"
    }

    var cellVal = rows[i].cells[columnId].textContent.toLowerCase();
    SetHttpContextValues(params);

    setTimeout(function () {
        AccordionResize(1);
    }, 150);
}

function SetTarget(EngineId) {
    // AJAX call so on click of new button the target is auto-filled and actioned
    var baseUrl = "/Services/EngineTestRecord/EngineTestRecordForm"
    if (EngineId) {
        baseUrl = baseUrl + "/" + EngineId
    }
}

function SetHttpContextValues(params) {
    var engNum = params.engNum;
    var project = params.project;
    if (engNum && project) {
        var pathname = window.location.pathname;
        var handler = "?handler=SetEngProj";
        var actionpath = pathname + handler;
        $.ajax({
            dataType: 'json',
            url: actionpath,
            type: 'POST',
            headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
            data: {
                engNum: params.engNum,
                project: params.project
            },
            //success: function () {
            //    //window.open("/Services/EngineConfiguration/EngineConfigurationForm/upd/" + data);
            //},
            //error: function () {
            //    alert("AJAX Request Failed");
            //}
        });
    }
};
