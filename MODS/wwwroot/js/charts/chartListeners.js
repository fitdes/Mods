function chartListeners() {
    // Some constants
    var chartContainer = document.getElementsByClassName("chartContainer");
    var addBtn = document.getElementById("addChart");
    // plot data
    $(".plotData").on("click", function () {
        //this.innerText = "Loading...";        unused plot button text change
        //this.hide;
        //this.show;
        __plotData(this);
    });
    // download series
    $(".download").off("click").on("click", function () {
        var sectionId = findID(this.id);
        AjaxDownload(sectionId[0], sectionId[1]);
    });
    // add chart
    $(".addChart").off("click").one("click", function () {
        $(".addChart").attr("disabled", true);
        var chartIDs = Object.keys(chartContainer);
        var section = chartIDs.length + 1;
        if (section > 99) {
            alert("No more than 99 charts allowed")
        }
        else {
            ajaxAddChart(section);
        };
        $(".addChart").attr("disabled", false);
    });
    // remove chart
    $("#removeChart").off("click").on("click", function () {
        var chartIDs = Object.keys(chartContainer);
        var section = chartIDs.length;
        if (section > 1) {
            removeChart("nav_" + section);
        }
        else {
            alert("Cannot delete first chart")
        };
    });
    // nav tab modifiers
    $("#navButton").on("hover", function () {
        document.querySelector('navButton').classList.toggle('holdPosition');
    });

    // change dates
    $(".date").on("click", function () {
        changeDates(this);
    });
    // change plot
    $(".graphType").on("click", function () {
        changePlot(this);
    });
    // resize charts and chart containers
    window.onresize = function () {
        var chartIDs = Object.keys(chartContainer);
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

function addChart() {
    var chartIDs = Object.keys(chartContainer);
    var section = chartIDs.length + 1;
    if (section > 99) {
        alert("No more than 99 charts allowed")
    }
    else {
        ajaxAddChart(section);
    };
    //$("#addChart").prop("disabled", false);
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

    // Change text to "Retrieving data..."
    var loadingTextElement = document.getElementById('placeholderText_' + section);
    if (loadingTextElement) {
        loadingTextElement.textContent = "Retrieving data...";
    }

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
    //plotData(chartId, cellNo + 1, chartType, function () { revertButton(button, series) });
    // Only call accordion opener if not already open
    var n = ((2 * parseInt(chartId[0])) - 1);
    var accordion_panels = document.getElementsByClassName("accordionPanelDiv");
    if (!accordion_panels[n].style.maxHeight) {	//if max height = 0
        accordionMenu(n);
    }
};
//Return text to normal (unused)
function revertButton(button, series){
    button.innerText = "Plot " + series + "/3";
}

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
