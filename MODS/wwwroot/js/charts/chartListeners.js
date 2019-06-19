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
        myChart = echarts.init(document.getElementById('chart_1_1'));
        myChart.resize();
    };
};

function changePlot(icon) {
    // Get chosen chart type
    var el;
    var prefix = 'graphType_1_1_';
    for (var i = 1; el = document.getElementById(prefix + i); i++) {
        if ($(el).hasClass("active")) {
            el.classList.remove("active");
            }
        }    
    document.getElementById(icon.id).classList.add("active");
};

function _plotData(series, section) {
    var dropDown = "cell_dropDown_" + section + "_" + (parseInt(series) + 1);
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10) + 1;
    plotData(series, section, cellNo);
}

function __plotData(buttonId) {
    // Get chosen chart type
    var el;
    var prefix = 'graphType_1_1_';
    for (var i = 1; el = document.getElementById(prefix + i); i++) {
        if ($(el).hasClass("active")) {
            switch (i) {
                case 1:
                    var chartType = "line";
                    break;
                case 2:
                    var chartType = "bar";
                    break;
                case 3:
                    var chartType = "contour";
                    break;
                default:
                    break;
            }
        }
    }
    switch (buttonId.id) {
        case "plot_1_1":
            var section = 1;
            var series = 1;
            break;
        case "plot_1_2":
            var section = 1;
            var series = 2;
            break;
        default:
            var section = 1;
            var series = 3;
            break;
    }
    var dropDown = "cell_dropDown_" + section + "_" + series;
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(series, section, cellNo + 1, chartType);
};

function changeDates(iconID) {
    switch (iconID.id) {
        case "changeDate_1_2":
            i = "_1_2";
            break;
        case "shareDate_1_2":
            i = "_1_2";
            break;
        case "changeDate_1_3":
            i = "_1_3";
            break;
        case "shareDate_1_3":
            i = "_1_3";
            break;
        default:
            i = "_1_3";
            break;
    }
    if (document.getElementById("shareDate" + i).style.display === 'none') {
        document.getElementById("changeDate" + i).style.display = 'none';
        document.getElementById("shareDate" + i).style.display = 'inherit';
        document.getElementById("chartPeriod" + i).style.visibility = 'visible';
    }
    else {
        document.getElementById("changeDate" + i).style.display = 'inherit';
        document.getElementById("shareDate" + i).style.display = 'none';
        document.getElementById("chartPeriod" + i).style.visibility = 'hidden';
    }
};