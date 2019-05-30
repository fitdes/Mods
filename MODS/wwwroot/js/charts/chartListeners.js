function chartListeners() {
    // plot data
    $("#plot_data_1").on("click", function () {
        plotData(0);
    })
    $("#plot_data_2").on("click", function () {
        plotData(1);
    })
    $("#plot_data_3").on("click", function () {
        plotData(2);
    })
    // add series
    $("#chart_download").on("click", function () {
        AjaxDownload()
    })
};