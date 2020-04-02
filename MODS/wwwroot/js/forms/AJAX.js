//function AjaxBuildTable(tableName) {
//    if (tableName === undefined) {
//        tableName = "Eng";
//    }
//    var pathname = window.location.pathname;
//    var handler = "?handler=BuildTable";
//    var actionpath = pathname + handler;
//    $.ajax({
//        dataType: 'json',
//        cache: false,
//        url: actionpath,
//        type: 'POST',
//        headers: { "RequestVerificationToken": $('input:hidden[name="__RequestVerificationToken"]').val() },
//        data: {
//            tableName: tableName
//        },
//        success: function (retData) {
//            storeData(retData);

//            showTable(retData);
//            generateSortFilter("view", false);
//        },

//        error: function(){
//            alert("Table build failed");
//    }
//    });
//};


function conditionalAutoFill(formArea, target, condition1, componentNo, input, removeClass) {
    //default values (default parameter values not supported in IE because it's ECMA Script 2015)
    if (input === undefined) {
        input = false;
    }
    if (removeClass === undefined) {
        removeClass = true;
    }
    //elements and values
    var targetElementName;
    var condition1ElementName;
    if (componentNo != null && componentNo > 0) {
        targetElementName = "#" + formArea + "_" + target + componentNo + "_input";
        condition1ElementName = "#" + formArea + "_" + condition1 + componentNo + "_dropDown";
    } else if (input == true) {
        targetElementName = "#" + formArea + "_" + target + "_input";
        condition1ElementName = "#" + formArea + "_" + condition1 + "_input";
    } else {
        targetElementName = "#" + formArea + "_" + target + "_input";
        condition1ElementName = "#" + formArea + "_" + condition1 + "_dropDown";
    }
    var condition1Value;
    if (input == true) {
        condition1Value = $(condition1ElementName).val();
    } else {
        condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
    }
    var maxComponentNo = maxComponentNoFn(formArea);

    //ajax call setup
    var pathname = window.location.pathname;
    var handler = "?handler=AJAX";
    var actionpath = pathname + handler;

    //ajax call
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            type: "autoFill",
            target: formArea + "_" + target,
            condition1: condition1Value,
            condition2: null,
            componentNo: componentNo,
            maxComponentNo: maxComponentNo
        },
        success: function (data) {
            $(targetElementName).prop("disabled", false);
            $(targetElementName).val(data);
            if (removeClass == true) {
                $(targetElementName).removeClass("fI_readOnly");
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};

function conditionalDropDown(formArea, target, condition1, condition2, condition3, componentNo, removeClass) {
    //default values
    if (removeClass === undefined) {
        removeClass = true;
    }
    //get target and condition element names and values
    var targetElementName;
    var condition1ElementName;
    var condition2ElementName;
    var condition3ElementName;
    if (componentNo != null && componentNo > 0) {
        targetElementName = "#" + formArea + "_" + target + componentNo + "_dropDown";
        condition1ElementName = "#" + formArea + "_" + condition1 + componentNo + "_dropDown";
        condition2ElementName = "#" + formArea + "_" + condition2 + componentNo + "_dropDown";
        condition3ElementName = "#" + formArea + "_" + condition3 + componentNo + "_dropDown";
    } else {
        targetElementName = "#" + formArea + "_" + target + "_dropDown";
        condition1ElementName = "#" + formArea + "_" + condition1 + "_dropDown";
        condition2ElementName = "#" + formArea + "_" + condition2 + "_dropDown";
        condition3ElementName = "#" + formArea + "_" + condition3 + "_dropDown";
    };

    //special case --> injector type
    if (formArea == "engineConfig_injector" && condition1 == "type") {
        condition1ElementName = "#engineConfig_injector_type_dropDown";
    };

    var condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
    var condition2Value;
    if (condition2 != null) {
        condition2Value = $(condition2ElementName).children("option").filter(":selected").text();
    };
    var condition3Value;
    if (condition3 != null) {
        condition3Value = $(condition3ElementName).children("option").filter(":selected").text();
    };
    var maxComponentNo = maxComponentNoFn(formArea);

    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=AJAX";
    var actionpath = pathname + handler;

    //ajax call
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            type: "dropDown",
            target: formArea + "_" + target,
            condition1: condition1Value,
            condition2: condition2Value,
            condition3: condition3Value,
            componentNo: componentNo,
            maxComponentNo: maxComponentNo
        },
        success: function (data) {
            $(targetElementName).prop("disabled", false);
            $(targetElementName).html(data);
            if (removeClass == true) {
                $(targetElementName).removeClass("fI_readOnly");
            }
        },
        error: function () {
            alert("AJAX Conditional Dropdown request failed, contact Test Engineering");
        }
    });
};


function maxComponentNoFn(formArea) {
    var maxComponentNo;
    switch (formArea) {
        case "engineConfig_head":
            maxComponentNo = $("input:radio[name='Head_Count.Count']:checked").val();
            break;
        case "engineConfig_cam":
            maxComponentNo = $("input:radio[name='Cam_Count.Count']:checked").val();
            break;
        case "engineConfig_piston":
            //same as cylinderNo
            maxComponentNo = $("#engineConfigCylNumInput").val();
            break;
        case "engineConfig_injector":
            //cylinderNo * injectors per cylinder
            var cylNo = $("#engineConfigCylNumInput").val();
            var perCyl = $("input:radio[name='Injector_ConfigData.PerCylinder']:checked").val();
            if (!cylNo) {
                maxComponentNo = perCyl;
            } else {
                maxComponentNo = cylNo * perCyl;
            }
            break;
        case "engineConfig_boost":
            maxComponentNo = $("input:radio[name='Boost_Count.Count']:checked").val();
            break;
        default:
            maxComponentNo = 0;
            break;
    }
    return maxComponentNo;
};

function redirectComponents(type) {
    //call server-side page handler then redirect to another page --> allows setting of session variables etc. at same time
    var component;
    switch (type) {
        case "engineConfig_head":
            component = "Head";
            break;
        case "engineConfig_cam":
            component = "Cam";
            break;
        case "engineConfig_piston":
            component = "Piston";
            break;
        case "engineConfig_injector":
            component = "Injector";
            break;
        case "engineConfig_boost":
            component = "Boost";
            break;
    }
    window.open("/Services/EngineComponents/New" + component + "/New" + component + "_EnterMenu", "_blank");
    var pathname = window.location.pathname;
    var handler = "?handler=AJAXSubForm";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            type: type
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};

function redirectEngineConfig() {
    var engNum = $("#engineTestRecord_engNum_dropDown").val();
    var pathname = window.location.pathname;
    var handler = "?handler=EngineConfigurationForm";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            formEngNum: engNum
        },
        success: function (data) {
            window.open("/Services/EngineConfiguration/EngineConfigurationForm/upd/" + data);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};

function ajaxPlotLiveData(start, end, channel, location, chartType, seriesNo, yMin, yMax) {
    if (location === 13) {
        // Cell 13 in the database = locationType 26
        location = 26;
    }
    var date_from = $(start).val();
    var date_to = $(end).val();
    var column_dd = $(channel).val();
    var locID_dd = location;
    var yMin = $(yMin).val();
    var yMax = $(yMax).val();

    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=BindChartData";
    var actionpath = pathname + handler;
    var chartId = "chart_" + seriesNo[0];
    var chartHandle = echarts.init(document.getElementById(chartId));
    chartHandle.showLoading();
    //ajax call
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            column: column_dd,
            locID: locID_dd,
            plotType: chartType,
            from: date_from,
            to: date_to
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'json',
        success: function (retData) {
            chartHandle.hideLoading();
            plotChart(retData, column_dd, chartType, seriesNo, yMin, yMax, locID_dd, chartTitle);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
};

function AjaxDownload(section, range) {
    if (typeof window.chartData === 'undefined' || window.chartData === null) {
        alert('Plot some data first')
    }
    else { //test comment
        if (range < 2) {
            downloadData(section, range);
        }
        else {
            // download all data
            ajaxDownloadAll(section, range);
        };
        //    //ajax call vars
        //    var pathname = window.location.pathname;
        //    var handler = "?handler=ExportAllData";
        //    var actionpath = pathname + handler;
        //    // export visible
        //    var myChart = echarts.init(document.getElementById('chart_' + section));
        //    var axis = myChart.getModel().option.xAxis[0];
        //    if (axis.rangeStart === 'undefined' || axis.rangeStart === null) {
        //        // Find min and max start time from input boxes
        //        var date_from = $("#from_" + section + "_1").val();
        //        var date_to = $("#to_" + section + "_1").val();
        //    }
        //    else {
        //        //https://stackoverflow.com/questions/42503988/echarts-datazoom-event-does-not-return-timestamp-but-only-percentages
        //        var date_from = moment(axis.rangeStart).format('DD/MM/YYYY HH:mm');
        //        var date_to = moment(axis.rangeEnd).format('DD/MM/YYYY HH:mm');
        //    };
        //    var dropDown = "cellDropDown_" + section + "_1";
        //    var locID_dd = parseInt(document.getElementById(dropDown).selectedIndex, 10) + 1;
        //};
        ////ajaxType = 'POST';
        ////ajaxUrl = actionpath;
        ////ajaxData = new Object();
        ////ajaxData.locID = locID_dd;
        ////ajaxData.from = date_from;
        ////ajaxData.to = date_to;
        ////ajaxDataType = 'JSON';
        ////ajaxSuccessFun = downloadDataset;
        ////ajaxErrorMessage = null;
        ////CommonAjax(ajaxType, ajaxUrl, ajaxData, ajaxDataType, ajaxSuccessFun);

        //$.ajax({
        //    headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        //    type: 'POST',
        //    url: actionpath,
        //    data: {
        //        locID: locID_dd,
        //        from: date_from,
        //        to: date_to
        //    },
        //    ContentType: "application/Json;Charset=utf-8",
        //    dataType: 'json',
        //    success: function (retData) {
        //        downloadDataset(retData);
        //    },
        //    error: function () {
        //        alert("AJAX request failed. Contact support");
        //    }
        //});
    };
};

function ajaxDownloadAll(section, range) {
    // download all data
    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=ExportAllData";
    var actionpath = pathname + handler;
    // export visible
    var myChart = echarts.init(document.getElementById('chart_' + section));
    var axis = myChart.getModel().option.xAxis[0];
    if (axis.rangeStart === 'undefined' || axis.rangeStart === null) {
        // Find min and max start time from input boxes
        var date_from = $("#from_" + section + "_1").val();
        var date_to = $("#to_" + section + "_1").val();
    }
    else {
        //https://stackoverflow.com/questions/42503988/echarts-datazoom-event-does-not-return-timestamp-but-only-percentages
        var date_from = moment(axis.rangeStart).format('DD/MM/YYYY HH:mm');
        var date_to = moment(axis.rangeEnd).format('DD/MM/YYYY HH:mm');
    };
    var dropDown = "cellDropDown_" + section + "_1";
    var locID_dd = parseInt(document.getElementById(dropDown).selectedIndex, 10) + 1;
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            locID: locID_dd,
            from: date_from,
            to: date_to
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'json',
        success: function (retData) {
            downloadDataset(retData);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    });
};

function ajaxAddChart(section, selectedCell) {
    var pathname = window.location.pathname;
    var handler = "?handler=AddSection";
    var actionpath = pathname + handler;
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            section: section,
            selectedCell: selectedCell
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'HTML',
        success: function (retData) {
            appendChart(retData, section);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
};

function ajaxChannelNames(chanName) {
    var pathname = window.location.pathname;
    var handler = "?handler=IsNorm";
    var actionpath = pathname + handler;
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            chanName: chanName
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'HTML',
        success: function (retData) {
            chanNameBoxes(retData);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
};

function tableFilterSort(sortFilter, tableType, newSortColumn) {
    //sort column
    if (newSortColumn === undefined) {
        newSortColumn = "default";
    }
    var previousSortColumn = $(this).data("sortColumn");
    //sort order
    var newSortOrder;
    var previousSortOrder = $(this).data("sortOrder");
    //if column has changed --> sort ASC by default
    if (previousSortColumn !== undefined && previousSortColumn != newSortColumn) {
        newSortOrder = "ASC";
    }
    else {
        //if sorting for first time (undefined)
        if (previousSortOrder === undefined) {
            newSortOrder = "ASC";
        }
        else {
            //alternate
            if (previousSortOrder == "ASC") {
                newSortOrder = "DESC";
            }
            else {
                newSortOrder = "ASC";
            }
        }
    }

    // get the table data type from the last 3 letters of the class name
    // This is to tell the residency plot table generator which data to retrieve
    var tblEl = document.getElementById("viewTable");
    var tblNm = null;
    if (tblEl !== null) {
        var tblCls = document.getElementById("viewTable").className;
        var len = tblCls.length;
        if (len > 5) {
            if (tblCls.substring(tblCls.length - 4, (tblCls.length - 3)) === ' ') {
                tblNm = tblCls.substring(tblCls.length - 3, tblCls.length)
            }
        }
    }
    //generic ajax call
    var col = null;
    var values = new Array();
    if (sortFilter == "filter") {
        col = $("input[name='" + tableType + "FilterInputs']:checked").val();
        values.push($("#fS_" + tableType + "Select").val());
    }
    else if (sortFilter == "filterByRange") {
        col = $("input[name='" + tableType + "FilterInputs']:checked").val();
        values.push($("#fS_" + tableType + "RangeSlider").slider("values", 0));
        values.push($("#fS_" + tableType + "RangeSlider").slider("values", 1));
    }
    else if (sortFilter == "sort") {
        col = newSortColumn;
        values.push(newSortOrder);
    }
    var pathname = window.location.pathname;
    var handler = "?handler=BuildTable";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        cache: false,
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input:hidden[name="__RequestVerificationToken"]').val() },
        data: {
            sortFilter: sortFilter,
            column: col,
            values: values,
            tableType: tableType,
            tableName: tblNm
        },
        success: function (data) {
            //set new table data as table html
            //data = data.replace('"', '');

            var dataArr = $.parseJSON(data);
            $("#" + tableType + "Table").html(dataArr[0]);

            //sort
            if ((sortFilter.indexOf("sort") >= 0) || (sortFilter.indexOf("Sort") >= 0)) {
                $("#fS_" + tableType + "SortCurrentDiv").html(dataArr[1]);
                //re-add header listeners
                addHeaderListeners(tableType);
                //add/remove sort arrow
                var table = $("#" + tableType + "Table")[0];
                var ieCells = table.getElementsByTagName('TH');
                var funcs = [];

                for (var loc_i = 0; loc_i < ieCells.length; loc_i++) {
                    (function (i) {
                        funcs[i] = function () {
                            if ($(ieCells[i]).html() == col) {
                                if (values == "ASC") {
                                    //up arrow
                                    $(ieCells[i]).removeClass("sortDesc");
                                    $(ieCells[i]).addClass("sortAsc");
                                }
                                else {
                                    //down arrow
                                    $(ieCells[i]).removeClass("sortAsc");
                                    $(ieCells[i]).addClass("sortDesc");
                                }
                            }
                            else {
                                //remove all
                                $(ieCells[i]).removeClass("sortAsc");
                                $(ieCells[i]).removeClass("sortDesc");
                            }
                        }
                    })(loc_i);
                };
                for (var j = 0; j < ieCells.length; j++) {
                    funcs[j]();
                };
            }
                //filter
            else {
                $("#fS_" + tableType + "FilterCurrentDiv").html(dataArr[1]);
                //reset filter
                if (sortFilter.indexOf("reset") >= 0) {
                    $("input[name=" + tableType + "FilterInputs]").val(["default"]);
                    filterDropDownHide(tableType);
                }
                addHeaderListeners(tableType);
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
    //store sort values
    $(this).data("sortColumn", col);
    $(this).data("sortOrder", values);
};

function tableDownload() {
    var htmlchars = [/\r\n/g, /,/g, /<\/td>/g, /<\/th>/g, /<\/tr>/g, /<thead>/g, /<\/thead>/g, /<tbody>/g, /<\/tbody>/g, /<tr>/g, /<th>/g, /<td>/g];
    var csvchars = ['. ', ' ', ',', ',', '\r\n', '', '', '', '', '', '', ''];
    var tabledata = sessionStorage.getItem("tabledata");
    for (i = 0; i < csvchars.length; i++) {
        tabledata = tabledata.replace(htmlchars[i], csvchars[i]);
    }
    if (tabledata == 'null' || tabledata == "") {
        alert("No data to export");
        return;
    }
    downloadCsv(tabledata);
};

function tableTestRecord(engNum, project) {
    var values = new Array();
    values.push(engNum);
    var projArr = project.split(" ");
    for (var i = 0; i < projArr.length; i++) {
        values.push(projArr[i]);
    }
    var pathname = window.location.pathname;
    var handler = "?handler=BuildTable";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            sortFilter: "filter",
            column: null,
            values: values,
            tableType: $("#engineTestRecord_testRecordHistoryDropDown").children("option").filter(":selected").text()
        },
        success: function (data) {
            var dataArr = $.parseJSON(data);
            sessionStorage.setItem("tabledata", dataArr[0]);
            $("#singleTable").html(dataArr[0]);
            if (dataArr[0] != null) {
                //redo hiding --> hide table only, show message but always keep dropdown
                $("#singleTable").prop("hidden", false);
                $("#noDataWarning").prop("hidden", true);
                //resize panel
                if (document.getElementById("engineTestRecord_testRecordHistoryAccordionPanel").style.maxHeight) {
                    document.getElementById("engineTestRecord_testRecordHistoryAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_testRecordHistoryAccordionPanel").scrollHeight + 20 + "px";
                }
            }
            else {
                $("#singleTable").prop("hidden", true);
                $("#noDataWarning").prop("hidden", false);
            }
            $("#testRecordHistoryDiv").prop("hidden", false);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};

function testRecordLoadTank(engNum) {
    //build dropdown
    conditionalDropDown("engineTestRecord", "tank");
    //get value
    var pathname = window.location.pathname;
    var handler = "?handler=LoadTank";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            engNum: engNum
        },
        success: function (data) {
            //select value
            $("#engineTestRecord_tank_dropDown option[value=" + data + "]").prop("selected", true);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function testRecordCheckTank() {
    //get values
    var locationType = $("#engineTestRecord_location_input").val();
    var tankType = $("#engineTestRecord_tank_dropDown").val();
    //tank dropdown
    var pathname = window.location.pathname;
    var handler = "?handler=CheckTank";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            locationType: locationType,
            tankType: tankType
        },
        success: function (data) {
            if (data) {
                //if fuel tank has changed --> enable inputs, show div
                $("#fuelTank_datePicker").prop("disabled", false);
                $("#fuelTank_timePicker").prop("disabled", false);
                $("#fuelTank_dateTimeDiv").slideDown();
            }
            else {
                //otherwise --> fuel tank unchanged
                $("#fuelTank_datePicker").prop("disabled", true);
                $("#fuelTank_timePicker").prop("disabled", true);
                $("#fuelTank_dateTimeDiv").slideUp();
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};

function fuelTypeTableBuild(fuelType) {
    var pathname = window.location.pathname;
    var handler = "?handler=BuildEmptyHtmlTable";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'HTML',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            fuelType: fuelType
        },
        success: function (data) {
            var tableobj = document.getElementById('fuelData');
            tableobj.innerHTML = data;
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
};