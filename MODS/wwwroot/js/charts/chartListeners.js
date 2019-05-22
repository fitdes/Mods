function chartListeners() {
    // plot data
    $("#plot_data_1").on("click", function () {
        plotData("1");
    })
    $("#plot_data_2").on("click", function () {
        plotData("2");
    })
    $("#plot_data_3").on("click", function () {
        plotData("3");
    })
    // add series
    $("#chart_addSeries").on("click", function () {
        AjaxAddSeries()
    })
};