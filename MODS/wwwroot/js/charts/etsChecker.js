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
                buildCompareTable(dataArr);
                accordionMenu(1);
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
        fixedHeaders: ["Channel Name", "Low Alarm (ETS)", "Low Alarm (Current)", "Low Shutdown (ETS)", "Low Shutdown (Current)", "High Alarm (ETS)", "High Alarm (Current)", "High Shutdown (ETS)", "High Shutdown (Current)"],
        data: dataArr
    };
    BuildBasicTableJson(params);
}