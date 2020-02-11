function etsCheckerLoad() {
    autoTimeline();
    accordionMenu(0);
}

function etsAjax(form) {
    var pathname = window.location.pathname;
    var handler = "?handler=Submit";
    var actionpath = pathname + handler;

    $.ajax({
        url: actionpath,
        type: 'POST',
        cache: false,
        data: form,
        contentType: false,
        processData: false,
        success: function (data) {
            var dataArr = $.parseJSON(data);
            if (dataArr == "") {

            } else if (dataArr == "InvalidETS") {
                alert("Invalid ETS, please choose another file or select another cell");
            } else if (dataArr == "InvalidCurrent") {
                alert("Invalid current alarms, please choose another file or select another cell");
            } else if (dataArr == "NoTimeline") {
                alert("Please upload ETS or ETS Timeline spreadsheet");
            } else if (dataArr == "NoCurrent") {
                alert("Please upload current alarms spreadsheet");
            } else {
                var compareAlarmsData = dataArr[0];
                var extraAlarmsData = dataArr[1];
                buildCompareTable(compareAlarmsData);
                buildExtraTable(extraAlarmsData);
                var comparedAccBtn_class = document.getElementById("compared_accordion_btn").className;
                if (comparedAccBtn_class.indexOf('aB_active') == -1){
                    accordionMenu(1);
                }
                var extraAccBtn_class = document.getElementById("extra_accordion_btn").className;
                if (extraAccBtn_class.indexOf('aB_active') == -1){
                    accordionMenu(2);
                }
            }
            var button = document.getElementById("compare_btn");
            button.innerHTML = "Compare";
        },
        error: function () {
            var button = document.getElementById("compare_btn");
            button.innerHTML = "Compare";
            alert("AJAX Request Failed");
        }
    });
}

function buildCompareTable(dataArr) {
    //JsonToHtmlTable(dataArr, "comparedTable");

    var count = 0;
    for (var i = 0; i < dataArr.length; i++) {
        if (dataArr[i]["High_Reaction_Current"] == "CADET") {
            count++;
        };
    }
    var isPuma = true;
    if (count > 0) {
        isPuma = false;
        for (var i = 0; i < dataArr.length; i++) {
            delete dataArr[i]["High_Reaction_Current"];
            delete dataArr[i]["Low_Reaction_Current"];
        }
    }

    var params = {
        table_element: "comparedTable",
        fixedHeaders: ["Channel Name", "Low Shutdown (ETS)", "Low Shutdown (Current)", "Low Alarm (ETS)", "Low Alarm (Current)", "Low Shutdown Reaction (ETS)", "Low Shutdown Reaction (Current)", "High Alarm (ETS)", "High Alarm (Current)", "High Shutdown (ETS)", "High Shutdown (Current)", "High Shutdown Reaction (ETS)", "High Shutdown Reaction (Current)"],
        data: dataArr
    };
    if (!isPuma) {
        params.fixedHeaders.splice(6, 1);
        params.fixedHeaders.splice(11, 1);
    }
    
    BuildBasicTableJson(params);

    //Colour Coding
    $('#comparedTable td').css('background-color', function () {
        var colIndex = $(this).index();
        var cols = [];
        if (isPuma) {
            cols = [1, 3, 5, 7, 9, 11];
        } else {
            cols = [1, 3, 6, 8];
        }
        if (cols.indexOf(colIndex) > -1) {
            var cellVal = $(this).text();
            var nextCell = $(this).next('td');
            if (cellVal == nextCell.text()) {
                nextCell.css('background-color', '#beffbe');
                return '#beffbe';
            } else {
                nextCell.css('background-color', '#ff9999');
                return '#ff9999';
            }
        }
    });

    //Thick Lines
    var thickCols = [];
    if (isPuma) {
        thickCols = [1, 3, 5, 7, 9, 11];
    } else {
        thickCols = [1, 3, 5, 6, 8, 10];
    }
    for (var x = 0; x < thickCols.length; x++) {
        $("#comparedTable tr th:nth-child(" + thickCols[x] + ")").css('border-right-width', 'thick')
        $("#comparedTable tr td:nth-child(" + thickCols[x] + ")").css('border-right-width', 'thick')
    }

    //Default filtering
    conflictFilter($('#ETSchecker_filter_dropDown').val());
}

function buildExtraTable(dataArr) {
    var count = 0;
    for (var i = 0; i < dataArr.length; i++) {
        if (dataArr[i]["Low_Alarm_CR"] == "" && dataArr[i]["High_Alarm_CR"] == "" && dataArr[i]["Low_Shutdown_CR"] == "" && dataArr[i]["High_Shutdown_CR"] == "") {
            count++;
        };
    }
    if (count == dataArr.length) {
        for (var i = 0; i < dataArr.length; i++) {
            delete dataArr[i]["Low_Alarm_CR"];
            delete dataArr[i]["Low_Shutdown_CR"];
            delete dataArr[i]["High_Alarm_CR"];
            delete dataArr[i]["High_Shutdown_CR"];
        }
    }
    var params = {
        table_element: "extraAlarmsTable",
        fixedHeaders: ["Channel Name", "Low Shutdown", "Low Alarm", "High Alarm", "High Shutdown", "Low Shutdown (Cold Run)", "Low Alarm (Cold Run)", "High Alarm (Cold Run)", "High Shutdown (Cold Run)"],
        data: dataArr
    };
    BuildBasicTableJson(params);
}

function conflictFilter(value) {
    if (value == "Conflicts Only") {
        $("#comparedTable tr").not(":first").filter(function () {
            var rowClassName = this.className;
            $(this).toggle(rowClassName.indexOf("allSame") == -1);
        });
    } else if (value == "Matched Only") {
        $("#comparedTable tr").not(":first").filter(function () {
            var rowClassName = this.className;
            $(this).toggle(rowClassName.indexOf("allSame") > -1);
        });
    } else {
        $("#comparedTable tr").not(":first").filter(function () {
            $(this).toggle(true);
        });
    }
}

function autoTimeline() {
    var pathname = window.location.pathname;
        var handler = "?handler=Load";
        var actionpath = pathname + handler;

        $.ajax({
            url: actionpath,
            type: 'POST',
            headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
            dataType: 'json',
            success: function (data) {
                if (data == "Success") {
                    var label = document.getElementById("ETSFileLabel");
                    label.innerHTML = "Current ETS's_Timeline.xlsx";
                    //$("#timelineFileInput").prop("hidden", true);
                } else {
                    //$("#ETSMessage").prop("hidden", true);
                }
            },
            error: function () {
                alert("AJAX Request Failed");
            }
        });
}

function downloadCurrentAlarms(csvContent, fileName) {
    var blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
    //var fileName = "ChartData.csv";
    if (navigator.msSaveBlob) { // IE 10+
        navigator.msSaveBlob(blob, fileName)
    } else {
        var link = document.createElement("a");
        if (link.download !== undefined) { // feature detection
            // Browsers that support HTML5 download attribute
            var url = URL.createObjectURL(blob);
            link.setAttribute("href", url);
            link.setAttribute("download", fileName);
            link.style = "visibility:hidden";
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }
    };
};