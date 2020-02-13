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

                var count = 0;
                for (var i = 0; i < compareAlarmsData.length; i++) {
                    if (compareAlarmsData[i]["High_Reaction_Current"] == "CADET") {
                        count++;
                    };
                }
                var isPuma = true;
                if (count > 0) {
                    isPuma = false;
                }

                buildCompareTable(compareAlarmsData, isPuma);
                buildExtraTable(extraAlarmsData, isPuma);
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

function buildCompareTable(dataArr, isPuma) {

    if (!isPuma) {
        for (var i = 0; i < dataArr.length; i++) {
            delete dataArr[i]["High_Reaction_Current"];
            delete dataArr[i]["Low_Reaction_Current"];
        }
    }

    var params = {
        table_element: "comparedTable",
        data: dataArr
    };
    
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

function buildExtraTable(dataArr, isPuma) {
    var count = 0;
    for (var i = 0; i < dataArr.length; i++) {
        if (dataArr[i]["Low_Alarm_Cold_Run"] == "" && dataArr[i]["High_Alarm_Cold_Run"] == "" && dataArr[i]["Low_Shutdown_Cold_Run"] == "" && dataArr[i]["High_Shutdown_Cold_Run"] == "") {
            count++;
        };
    }
    if (count == dataArr.length) {
        for (var i = 0; i < dataArr.length; i++) {
            delete dataArr[i]["Low_Alarm_Cold_Run"];
            delete dataArr[i]["Low_Shutdown_Cold_Run"];
            delete dataArr[i]["High_Alarm_Cold_Run"];
            delete dataArr[i]["High_Shutdown_Cold_Run"];
        }
    }
    if (!isPuma) {
        for (var i = 0; i < dataArr.length; i++) {
            delete dataArr[i]["Low_Shutdown_Reaction"];
            delete dataArr[i]["High_Shutdown_Reaction"];
        }
    }
    var params = {
        table_element: "extraAlarmsTable",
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
                } else {
                }
            },
            error: function () {
                alert("AJAX Request Failed");
            }
        });
}