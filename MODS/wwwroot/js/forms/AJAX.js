function conditionalAutoFill(formArea, target, condition1, componentNo) {
    //elements and values
    var targetElementName;
    var condition1ElementName;
    if (componentNo != null && componentNo > 0) {
        targetElementName = "#" + formArea + "_" + target + componentNo + "_input";
        condition1ElementName = "#" + formArea + "_" + condition1 + componentNo + "_dropDown";
    } else {
        targetElementName = "#" + formArea + "_" + target + "_input";
        condition1ElementName = "#" + formArea + "_" + condition1 + "_dropDown";
    }
    var condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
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
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function conditionalDropDown(formArea, target, condition1, condition2, condition3, componentNo) {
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
    }

    //special case --> injector type
    if (formArea == "engineConfig_injector" && condition1 == "type") {
        condition1ElementName = "#engineConfig_injector_type_dropDown";
    }

    var condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
    var condition2Value;
    if (condition2 != null) {
        condition2Value = $(condition2ElementName).children("option").filter(":selected").text();
    }
    var condition3Value;
    if (condition3 != null) {
        condition3Value = $(condition3ElementName).children("option").filter(":selected").text();
    }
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
            //conditionalDropDownFormatting(formArea, target, componentNo);
        },
        error: function () {
            alert("AJAX Request Failed, Contact Support");
        }
    });
}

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
            maxComponentNo = $("#engineConfig_cylinders").val();
            break;
        case "engineConfig_injector":
            //cylinderNo * injectors per cylinder
            var cylNo = $("#engineConfig_cylinders").val();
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
}

function redirect(type) {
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
    window.open("/Services/EngineComponents/New" + component, "_blank");
    var pathname = window.location.pathname;
    var handler = "?handler=AJAXRedirect";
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
}

function ajaxPlotLiveData(start, end, channel, location, chartType, seriesNo, yMin, yMax) {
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
            plotChart(retData, column_dd, chartType, seriesNo, yMin, yMax);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
}

function AjaxDownload(section, range) {
    if (typeof window.chartData === 'undefined' || window.chartData === null) {
        alert('Plot some data first')
    }
    else {
        if (range < 2) {
            downloadData(section, range);
        }
        else {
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
            }
            var dropDown = "cell_dropDown_" + section + "_1";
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
            })
        }
    }
}

function ajaxAddChart(section) {
    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=AddSection";
    var actionpath = pathname + handler;
    //ajax call
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            section: section
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'html',
        success: function (retData) {
            appendChart(retData, section);
        },
        error: function () {
            alert("AJAX request failed. Contact support");
        }
    })
};

//Commmon Ajax - http://www.search-this.com/2010/04/26/asp-net-linq-jquery-json-ajax-oh-my/
function SendAjax(urlMethod, jsonData, returnFunction) {
    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: urlMethod,
        data: jsonData,
        dataType: "json",
        success: function (msg) {
            // Do something interesting here.
            if (msg != null) {
                returnFunction(msg);
            }
        },
        error: function (xhr, status, error) {
            // Boil the ASP.NET AJAX error down to JSON.
            var err = eval("(" + xhr.responseText + ")");

            // Display the specific error raised by the server
            alert(err.Message);
        }
    });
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
            component = "Inj";
            break;
        case "engineConfig_boost":
            component = "Boost";
            break;
    }
    window.open("/Services/EngineComponents/New" + component + "/New" + component + "_EnterMenu", "_blank");
    var pathname = window.location.pathname;
    var handler = "?handler=AJAXRedirect";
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
}

//call server-side page handler then redirect to another page --> allows setting of session variables etc. at same time
var component;
if (typeof type !== 'undefined') {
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
    window.open("/Services/EngineComponents/New" + component, "_blank");
    var pathname = window.location.pathname;
    var handler = "?handler=AJAXRedirect";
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
}


function tableFilterSort(method, table) {
    //programatic
    var col = null;
    var value = null;
    if (method == "filterRow") {
        switch (table) {
            case "update":
                col = $("input[name='Update_Filter.Type']:checked").val();
                value = $("#updatefilter_value_select").val();
                break;
            case "edit":
                col = $("input[name='Edit_Filter.Type']:checked").val();
                value = $("#editfilter_value_select").val();
                break;
            default:
                col = $("input[name='Filter_Inputs.Type']:checked").val();
                value = $("#filter_value_select").val();
                break;
        }
    }
    else if (method == "sort") {
        col = $("input[name='Sort_Inputs.Type']:checked").val();
        value = $("input[name='Sort_Inputs.Order']:checked").val();
    }
    else if (method == "filterColumn") {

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
            method: method,
            col: col,
            value: value
        },
        success: function (data) {
            //programatic
            var dataArr = $.parseJSON(data);
            //var dataArr = jQuery.ParseJSON(data);
            $("#viewmenu_table").html(dataArr[0]);
            if (method == "filterRow" || method == "resetFilterRow") {
                $("#filterRowString").html(dataArr[1]);
                if (method == "resetFilterRow") {
                    $("input[name='Filter_Inputs.Type']").val(["default"]);
                    filterInputHideAll('viewmenu_filter_value_container');
                }
            }
            else if (method == "sort" || method == "resetSort") {
                $("#sortString").html(dataArr[1]);
                if (method == "resetSort") {
                    $("input[name='Sort_Inputs.Type']").val(["default"]);
                }
            }
            else if (method == "filterColumn" || method == "resetFilterColumn") {
                $("#filterColumnString").html(dataArr[1]);
                //checked
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}