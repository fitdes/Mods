function chartListeners() {
    // plot data
    $("#plot_data_a").on("click", function () {
        plotData_a();
    })
    // add series
    $("#chart_addSeries").on("click", function () {
        AjaxAddSeries()
    })
};