function onLoad() {
    // datePickers
    dateBetweenPicker("#from_a", "#to_a");
    dateBetweenPicker("#from_b", "#to_b");
    dateBetweenPicker("#from_c", "#to_c");
    // listeners
    chartListeners();
};

function plotData_a() {
// plot data
    if ($("#from").val().length > 1 && $("#to").val().length > 1) {
        if (valiDates($("#from").val()) === true) {
            if (valiDates($("#to").val()) === true) {
                AjaxPlotData()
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

function plotChart(data, colName, plotType) {
    // charting version 2: https://github.com/FVANCOP/ChartNew.js/
    var myArr = jQuery.parseJSON(data);
    // renew chart
    if (window.myLineChart) {
        window.myLineChart.destroy();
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
    // Date format
    var timeFormat = 'DD/MM/YYYY HH:mm';
    myLineChart = new Chart(ctx, {
        type: plotType,
        data: {
            labels: labelArray,
            datasets: [{
                lineTension: 0.1,
                label: colName,
                data: plotData,
                borderColor: "#3cba9f",
                backgroundColor: "#3cba9f",
                borderWidth: borderWidth,
                pointRadius: pointRadius,
                fill: isFilled
            }]
        },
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

