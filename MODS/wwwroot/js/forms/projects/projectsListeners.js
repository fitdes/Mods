// Constants
const projectDropDown = "project_project_dropDown";
const historyDropDown = "projects_testRecordHistory_dropDown";
var firstLoad = false;
window.accordionMenuMemory = new Object();

function projectsListeners(params) {
    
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
            ResetTableFilter("engine_viewTable");
        }
        else {
            var selection = projDd.options[projDd.selectedIndex].text;
            var filtParams = {
                match_low: selection,
                match_column: 4,
                match_chars: 3,
                table: "engine_viewTable"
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
        sql_table: "engine",
        table_element: "engine_viewTable",
        on_click_event: GenerateTrhTable,
        callBack: AddEngineColumns,
        project: params.ProjectVal,
        engNum: params.EngineVal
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
            tableJson.sql_table = "oil_service";
            break;
        case "Engine Health Checks":
            tableJson.sql_table = "engine_health_checks";
            break;
        case "Oil Samples":
            tableJson.sql_table = "oil_samples";
            break;
        default: //  "Test Records Only":
            tableJson.sql_table = "test_record_history";
            break;
    }
    GetTableDataJson(tableJson);
    $("#projects_testrecordhistory").css("display", "inherit");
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

function AddEngineColumns(params) {
    var tableId = params.table_element;
    iter = 0;
    var linkString1 = "<td><a class='formTableLink' href='/Services/EngineConfiguration/EngineConfigurationForm/";
    var linkString2edit = "'>Correct</a></td>";
    var linkString2update = "'>Update</a></td>";
    $("#" + tableId).find('tr').each(function () {
        var trow = $(this);
        if (trow.index() === 0) {
            trow.prepend('<th>' + "Correct" + '</th>');
            trow.prepend('<th>' + "Update" + '</th>');
        } else {
            var engId = trow[0].className.match(/id_\d+/);
            if (engId) {
                engId = engId[0].substring(3, engId[0].length)
                trow.prepend(linkString1 + "edt/" + engId + linkString2edit);
                trow.prepend(linkString1 + "upd/" + engId + linkString2update);
            }
            else {
                trow.prepend(linkString1 + "edt/0" + linkString2edit);
                trow.prepend(linkString1 + "upd/0" + linkString2update);
            }
        }
    });
    iter += 1;

    if (params.engNum && params.project) {
        AutoPopulateFromOilSamples(params);
    }
}

function AutoPopulateFromOilSamples(params) {
    $("#" + projectDropDown + " option:contains(" + params.project + ")").attr('selected', 'selected');
    $("#" + projectDropDown).change();

    $("#" + tableId).find('tr').each(function () {
        var matchEng;
        var matchProj;
        $(this).find("td").each(function () {
            var index = $(this)[0].cellIndex;
            var text = $(this).text();
            if (index == 2) {
                matchEng = text.indexOf(params.engNum) > -1;
                var f = 0;
            } else if (index == 4) {
                matchProj = text.indexOf(params.project) > -1;
            }
        });
        if (matchEng && matchProj) {
            $(this).click();
        }
    });
    
    $("#" + historyDropDown + " option:contains(Oil Samples)").attr('selected', 'selected');
    setTimeout(function () { $("#" + historyDropDown).change(); }, 200);
    
    $("html, body").animate({ scrollTop: $(document).height() }, "slow");
}