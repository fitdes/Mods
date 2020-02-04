function etsCheckerLoad() {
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
            } else {
                var compareAlarmsData = dataArr[0];
                var extraAlarmsData = dataArr[1];
                buildCompareTable(compareAlarmsData);
                buildExtraTable(extraAlarmsData);
                accordionMenu(1);
                accordionMenu(2);
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function buildCompareTable(dataArr) {
    //JsonToHtmlTable(dataArr, "comparedTable");
    var params = {
        table_element: "comparedTable",
        fixedHeaders: ["Channel Name", "Low Alarm (ETS)", "Low Alarm (Current)", "Low Shutdown (ETS)", "Low Shutdown (Current)", "Low Shutdown Reaction", "High Alarm (ETS)", "High Alarm (Current)", "High Shutdown (ETS)", "High Shutdown (Current)", "High Shutdown Reaction"],
        data: dataArr
    };
    BuildBasicTableJson(params);

    //Colour Coding
    $('#comparedTable td').css('background-color', function () {
        var colIndex = $(this).index();
        var cols = [1, 3, 6, 8];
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
}

function buildExtraTable(dataArr) {
    var params = {
        table_element: "extraAlarmsTable",
        fixedHeaders: ["Channel Name", "Low Alarm", "Low Alarm (Cold Run)", "Low Shutdown", "Low Shutdown (Cold Run)", "High Alarm", "High Alarm (Cold Run)", "High Shutdown", "High Shutdown (Cold Run)"],
        data: dataArr
    };
    BuildBasicTableJson(params);
}