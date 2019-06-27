function chartListeners() {

    // plot data
    $(".plot_data").on("click", function () {
        __plotData(this);

    });
    //$("#plot_data_1").on("click", function () {
    //    _plotData(0, 1);
    //});
    //$("#plot_data_2").on("click", function () {
    //    _plotData(1, 1);
    //});
    //$("#plot_data_3").on("click", function () {
    //    _plotData(2, 1);
    //});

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

    // chart functions
    $("#chartAddChart_1").on("click", function () {
        plotClassyChart("tom", "chanName", "1_1_1");
    });

    // change dates
    $(".date").on("click", function () {
        changeDates(this);
    });

    // change plot
    $(".graphType").on("click", function () {
        changePlot(this);
    });

    // plot type tool tip
    //$("#graphType_1_1_1").tooltip({ content: 'Line', show: { duration: 0, delay: 0 } });

    // resize
    window.onresize = function () {
        myChart = echarts.init(document.getElementById('chart_1_1'));
        myChart.resize();

        //var n = ((2 * parseInt(chartId[0])) - 1);
        //var accordion_panels = document.getElementsByClassName("accordion_panel");
        //if (!accordion_panels[n].style.maxHeight) {	//if max height = 0
        //    accordionMenu(n);
        //}
        //accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
    };
};

function changePlot(icon) {
    // Get button
    var iconId = findID(icon.id);
    // Get chosen chart type    
    for (var i = 1; i < 4; i++) {
        var elID = 'graphType_' + iconId[0] + '_' + iconId[1] + '_' + i;
        var el = document.getElementById(elID);
        if ($(el).hasClass("active")) {
            el.classList.remove("active");
        }
    }
    document.getElementById(icon.id).classList.add("active");
};

function findID(elementID) {
    var patt = /[0-9]/g;
    var results = elementID.match(patt);
    return results;
}

function _plotData(series, section) {
    var dropDown = "cell_dropDown_" + section + "_" + (parseInt(series) + 1);
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10) + 1;
    plotData(series, section, cellNo);
}

function __plotData(button) {
    // find which plot
    var chartId = findID(button.id);
    var section = chartId[0];
    var series = chartId[1];

    // Get chosen chart type    
    for (var i = 1; i < 4; i++) {
        var elID = 'graphType_' + section + '_' + series + '_' + i;
        var el = document.getElementById(elID);
        if ($(el).hasClass("active")) {
            var chartType = i;
            break;
        }
    }
    switch (chartType) {
        case 1:
            chartType = "line";
            break;
        case 2:
            chartType = "bar";
            break;
        case 3:
            chartType = "contour";
            break;
        default:
            break;
    }
    var dropDown = "cell_dropDown_" + section + "_" + series;
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(series, section, cellNo + 1, chartType);
    // Only call accordion opener if not already open
    var n = ((2 * parseInt(chartId[0])) - 1);
    var accordion_panels = document.getElementsByClassName("accordion_panel");
    if (!accordion_panels[n].style.maxHeight) {	//if max height = 0
        accordionMenu(n);
    }
};

function changeDates(iconID) {
    var dateId = findID(iconID.id);
    var i = "_" + dateId[0] + "_" + dateId[1];
    if (dateId[1] != "1") {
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
    }
};