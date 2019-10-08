function resPlotListeners() {
    // debug
    ajaxPlotHeatMap(7, 30);

    // first load
    conditionalDropDown('residencyPlot', 'componentId', 'component', 'location', null, 0);

    // plot data
    $(".plotData").on("click", function () {
        plotData();
    });

    // resize window
    window.onresize = function () {
        _chart = echarts.init(document.getElementById('resChart'));
        _chart.resize();
    }

    //// select ID depending on component
    //$("#residencyPlot_component_dropDown").on("change", function () {
    //    conditionalDropDown('residencyPlot', 'componentId', 'component', 'location', null, 0);
    //})

    // select engine which has existed
    $(".filterInput").on("change", function () {
        conditionalDropDown('residencyPlot', 'componentId', 'component', 'location', null, 0);
    })
}
