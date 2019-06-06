function chartListeners() {
    // plot data
    $("#plot_data").on("click", function () {
        plotData();
    });
    $("#plot_data_1").on("click", function () {
        plotData(0);
    });
    $("#plot_data_2").on("click", function () {
        plotData(1);
    });
    $("#plot_data_3").on("click", function () {
        plotData(2);
    });
    // add series
    $("#chart_download").on("click", function () {
        AjaxDownload();
    });
    // change dates
    $("#add_date_2").on("click", function () {
        changeDates(2);
    });
    $("#add_date_3").on("click", function () {
        changeDates(3);
    });
    // resize
    window.onresize = function () {
        myChart = echarts.init(document.getElementById('chart'));
        myChart.resize();
    };
};

function changeDates(i) {
    document.getElementById("add_date_" + i).style.display = 'none';
    document.getElementById("chart_period_" + i).style.display = 'inherit';
};