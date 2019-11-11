function resPlotListeners() {
    // debug
    //ajaxPlotHeatMap(7, 30, 'eng');

    //

    // first load
    idDropDown();
    idText(); // Also builds table via AJAX - should be default method to minimise code base 22/10/19

    // plot data
    $(".plotData").on("click", function () {
        plotData();
    });

    // resize window
    window.onresize = function () {
        _chart = echarts.init(document.getElementById('resChart'));
        _chart.resize();
    };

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
    //var filt1 = document.getElementById('residencyPlot_filter_1');
    var compSelection = $('#residencyPlot_component_dropDown').children("option").filter(":selected").text();
    // set table class name
    document.getElementById("viewTable").className = 'cellChangeTable ' + compSelection.substring(0, 3).toLowerCase();
    //filt1.innerHTML = compSelection + ' Number:';
    componentTable(compSelection);
};

function componentTable(compSelection) {
    GetTableData(compSelection);
};