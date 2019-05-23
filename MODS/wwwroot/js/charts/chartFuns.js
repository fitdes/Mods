function onLoad() {
    // datePickers
    dateBetweenPicker("#from_1", "#to_1");
    dateBetweenPicker("#from_2", "#to_2");
    dateBetweenPicker("#from_3", "#to_3");
    // listeners
    chartListeners();
};

function plotData(series) {
    // plot data
    var start = "#from_" + series;
    var end = "#to_" + series;
    var channel = "#channel_dropDown_" + series;
    var location = "#cell_dropDown_" + series;
    var style = "chart_type_" + series;

    if ($(start).val().length > 1 && $(end).val().length > 1) {
        if (valiDates($(start).val()) === true) {
            if (valiDates($(end).val()) === true) {
                ajaxPlotLiveData(start, end, channel, location, style)
            }
            else {
                alert("Please enter valid end date")
            }
        }
        else {
            alert("Please enter valid start date")
        }
    }
    else {
        alert("Please fill in date range");
    }
};

// called from AJAX
function plotChart(data, colName, plotType) {
    // charting version 2: https://github.com/FVANCOP/ChartNew.js/
    var myArr = jQuery.parseJSON(data);
    // renew chart
    if (window.myLineChart) {
        window.myLineChart.destroy();
    }
    else {

    }
    var ctx = document.getElementById('chart').getContext("2d");
    // generate arrays
    var datetimeArray = [];
    var dataArray = [];
    var labelArray = [];
    var plotData = [];
    for (var i = 0; i < myArr.length; i++) {
        datetimeArray.push(myArr[i].DateTime);
        dataArray.push(myArr[i].Value);
        labelArray.push(myArr[i].Label);
        // generate 2d array
        plotData.push({ 'x': myArr[i].DateTime, 'y': myArr[i].Value })
    } // push and pop http://book.mixu.net/node/ch5.html
    // Line width
    if (plotType == "line") {
        var borderWidth = 2
        var isFilled = false
        var pointRadius = 1
    }
    else {
        var borderWidth = 2
        var isFilled = true
    };
    var data = {        
        datasets: [
        //    {
        //    lineTension: 0.1,
        //    label: colName,
        //    data: plotData,
        //    borderColor: "#3cba9f",
        //    backgroundColor: "#3cba9f",
        //    borderWidth: borderWidth,
        //    pointRadius: pointRadius,
        //    fill: isFilled
        //},
        //{
        //    lineTension: 0.1,
        //    label: colName,
        //    data: plotData,
        //    borderColor: "#3c40ba",
        //    backgroundColor: "#3c40ba",
        //    borderWidth: borderWidth,
        //    pointRadius: pointRadius,
        //    fill: isFilled
        //},
        {
            lineTension: 0.1,
            label: colName,
            data: plotData,
            borderColor: "#ba3c3c",
            backgroundColor: "#ba3c3c",
            borderWidth: borderWidth,
            pointRadius: pointRadius,
            fill: isFilled
        }
        ]
    }

    // Date format
//    var timeFormat = 'DD/MM/YYYY HH:mm'; 
    var timeFormat = 'YYYY-MM-DDTHH:mm'; // "2019-05-14T10:07:00"
    myLineChart = new Chart(ctx, {
        labels: labelArray,
        type: plotType,
        data: data,
        options: {
            maintainAspectRatio: false,
            scales: {
                xAxes: [{
                    type: 'time',
                    display: true,
                    scaleLabel: {
                        display: true,
                        labelString: 'Date'
                    },
                    time: {
                        parser: timeFormat,
                        unit: 'day',
                        tooltipFormat: 'DD/MM/YYYY HH:mm',
                        displayFormats: {
                            millisecond: 'HH:mm:ss.SSS',
                            second: 'HH:mm:ss',
                            minute: 'HH:mm',
                            hour: 'HH'
                        },
                        min: datetimeArray[0],
                        max: datetimeArray[datetimeArray.length]
                        //distribution: 'linear'
                    }
                }],
                yAxes: [{

                }],
            },
        }
    })
};

