function chartListeners() {

    // plot data
    $(".plotData").on("click", function () {
        __plotData(this);
    });
    // download series
    $(".download").on("click", function () {
        var sectionId = findID(this.id);
        AjaxDownload(sectionId[0], sectionId[1]);
    });
    //$("#chartDownloadChart").on("click", function () {
    //    _downloadAll(this);
    //    AjaxDownload(0);
    //});
    //$("#chartDownloadScreen").on("click", function () {
    //    _downloadVisible(this);
    //    AjaxDownload(1);
    //});
    //$("#chartDownloadGlobal").on("click", function () {
    //    AjaxDownload(2);
    //});

    // chart functions
    //$("#chartAddChart_1").on("click", function () {
    //    plotClassyChart("tom", "chanName", "1_1_1");
    //});

    // add chart
    $("#addChart").off("click").on("click", function () {
        var chartIDs = Object.keys(document.getElementsByClassName("chartContainer"));
        var section = chartIDs.length + 1;
        ajaxAddChart(section);
   //     unBindAjax();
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

    // resize charts and chart containers
    window.onresize = function () {
        var chartIDs = Object.keys(document.getElementsByClassName("chartContainer"));
        for (var i = 0; i < chartIDs.length; i++) {
            _chart = echarts.init(document.getElementById(chartIDs[i]));
            _chart.resize();
            var n = ((2 * chartIDs.length) - 1);
            var accordion_panels = document.getElementsByClassName("accordionPanelDiv");
            if (!accordion_panels[n].style.maxHeight) {	//if max height = 0
                accordionMenu(n);
            }
            accordion_panels[n].style.maxHeight = accordion_panels[n].scrollHeight + 20 + "px";
        }
    };
};

function unBindAjax() {
    $("body").off();
}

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
    var patt = /[0-9]+/g;
    var results = elementID.match(patt);
    return results;
}

function _plotData(series, section) {
    var dropDown = "cellDropDown_" + section + "_" + (parseInt(series) + 1);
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
    var dropDown = "cellDropDown_" + section + "_" + series;
    var cellNo = parseInt(document.getElementById(dropDown).selectedIndex, 10);
    plotData(chartId, cellNo + 1, chartType);
    // Only call accordion opener if not already open
    var n = ((2 * parseInt(chartId[0])) - 1);
    var accordion_panels = document.getElementsByClassName("accordionPanelDiv");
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