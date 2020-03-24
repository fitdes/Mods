var lastIndex = "";

function resPlotListeners() {
    // first load
    idDropDown();
    idText(); // Also builds table via AJAX - should be default method to minimise code base 22/10/19

    // plot data
    $(".plotData").on("click", function () {
        plotResData();
    });

    // resize window
    window.onresize = function () {
        _chart = echarts.init(document.getElementById('resChart'));
        _chart.resize();
    };

    // select ID depending on component
    $("#residencyPlot_component_dropDown").on("change", function () {
        lastIndex = ""; // Stops bug whereby selecting same column in another table won't show filter options
        idText();
    });

    var dDownElement = document.getElementById("chanSelect");
    // Display filter options depending on column contents
    $(dDownElement).on("change", function () {
        var selection = dDownElement.selectedIndex;
        $("#tableFilterRight").css("visibility", "visible");
            if (selection != lastIndex) {
                FilterOn(selection);
            }
            lastIndex = selection;
    });

    // select engine which has existed
    $(".filterInput").on("change", function () {
        idDropDown();
    });

    //##### table filter #####
    $("#applyFilter").on("click", function () {
        AddFilterLevel("resViewTable");
    });
    //##### reset table filter #####
    $("#resetFilter").on("click", function () {
        ResetTableFilter("resViewTable");
    });

    //##### accordion menus #####
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }
    // Open on load
    setTimeout(function () {
        accordionMenu(1)
    }, 300);
};

function idDropDown() {
    conditionalDropDown('residencyPlot', 'componentId', 'component', 'location', null, 0);
};

function idText() {
    var compSelection = $('#residencyPlot_component_dropDown').children("option").filter(":selected").text();
    // set table class name
    document.getElementById("resViewTable").className = 'singleTable ' + compSelection.substring(0, 3).toLowerCase();
    
    componentTable(compSelection);
};

function componentTable(compSelection) {
    var tableJson = {
        sqlTable: compSelection,
        tableElement: "resViewTable",
        callBack: FilterOptions,
        onClickEvent: plotResData
    }
    GetTableDataJson(tableJson);
};