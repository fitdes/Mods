function chartListeners() {
    // plot data
    $("#plot_data").on("click", function () {
        plotData();
    });
    $("#plot_data_1").on("click", function () {        
        _plotData(0);
    });
    $("#plot_data_2").on("click", function () {
        _plotData(1);
    });
    $("#plot_data_3").on("click", function () {
        _plotData(2);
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
    $("#add_date_2").on("click", function () {
        changeDates(2);
    });
    $("#dateIcon2").on("click", function () {
        changeDates(2);
    });
    $("#add_date_3").on("click", function () {
        changeDates(3);
    });
    $("#dateIcon3").on("click", function () {
        changeDates(3);
    });
    // resize
    window.onresize = function () {
        myChart = echarts.init(document.getElementById('chart'));
        myChart.resize();
    };
};

function _plotData(series) {
    var dropDown = "cell_dropDown_" + (parseInt(series) + 1);
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(series, cellNo + 1);
}

function changeDates(i) {
    if (document.getElementById("dateIcon" + i).style.display === 'none') {
        document.getElementById("add_date_" + i).style.display = 'none';
        document.getElementById("dateIcon" + i).style.display = 'inherit';
        document.getElementById("chart_period_" + i).style.visibility = 'visible';
    }
    else {
        document.getElementById("add_date_" + i).style.display = 'inherit';
        document.getElementById("dateIcon" + i).style.display = 'none';
        document.getElementById("chart_period_" + i).style.visibility = 'hidden';
    }    
};