function chartListeners() {

    // plot data
    $(".plot_data").on("click", function () {
        __plotData(this);
    });
    $("#plot_data_1").on("click", function () {
        _plotData(0, 1);
    });
    $("#plot_data_2").on("click", function () {
        _plotData(1, 1);
    });
    $("#plot_data_3").on("click", function () {
        _plotData(2, 1);
    });

    // download series
    $("#chartDownloadChart").on("click", function () {
        AjaxDownload(0);
    });
    $("#chartDownloadScreen").on("click", function () {
        AjaxDownload(1);
    });
    $("#chartDownloadGlobal").on("click", function () {
        AjaxDownload(2);
    });

    // change dates
    $(".date").on("click", function () {
        changeDates(this);
    });

    // change plot
    $(".graphType").on("click", function () {
        changePlot(this);
    });

    // resize
    window.onresize = function () {
        myChart = echarts.init(document.getElementById('chart'));
        myChart.resize();
    };
};

function changePlot(image) {
    var x = image.id;
    alert(x);
}

function _plotData(series, section) {
    var dropDown = "cell_dropDown_" + (parseInt(series) + 1 + "_" + section);
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(series, section, cellNo + 1);
}

function __plotData(buttonId) {
    switch (buttonId.id) {
        case "plot_1_1":
            var series = 1;
            var section = 1;
            break;
        default:
            var series = 1;
            var section = 1;
            break;
    }
    var dropDown = "cell_dropDown_" + series + "_" + section;
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(series, section, cellNo + 1);
}

function changeDates(iconID) {
    switch (iconID.id) {
        case "changeDate2":
            i = 2;
            break;
        case "shareDate2":
            i = 2;
            break;
        default:
            i = 3;
            break;
    }
    if (document.getElementById("shareDate" + i).style.display === 'none') {
        document.getElementById("changeDate" + i).style.display = 'none';
        document.getElementById("shareDate" + i).style.display = 'inherit';
        document.getElementById("chart_period_" + i).style.visibility = 'visible';
    }
    else {
        document.getElementById("changeDate" + i).style.display = 'inherit';
        document.getElementById("shareDate" + i).style.display = 'none';
        document.getElementById("chart_period_" + i).style.visibility = 'hidden';
    }
};