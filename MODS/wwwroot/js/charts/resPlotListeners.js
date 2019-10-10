function resPlotListeners() {
    // debug
    ajaxPlotHeatMap(7, 30);

    // first load
    idDropDown();
    idText();

    // plot data
    $(".plotData").on("click", function () {
        plotData();
    });

    // resize window
    window.onresize = function () {
        _chart = echarts.init(document.getElementById('resChart'));
        _chart.resize();
    }

    // select ID depending on component
    $("#residencyPlot_component_dropDown").on("change", function () {
        idText();
    })

    // select engine which has existed
    $(".filterInput").on("change", function () {
        idDropDown();
    })
};

function idDropDown() {
    conditionalDropDown('residencyPlot', 'componentId', 'component', 'location', null, 0);
};

function idText() {
    var filt1 = document.getElementById('residencyPlot_filter_1');
    var compSelection = $('#residencyPlot_component_dropDown').children("option").filter(":selected").text();
    filt1.innerHTML = compSelection + ' Number:';
    componentTable(compSelection);
};

function componentTable(compSelection) {
    AjaxBuildTable(compSelection);
};