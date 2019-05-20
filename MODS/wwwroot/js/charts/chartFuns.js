function onLoad() {
    $("#date-from").datepicker();
    $("#date-to").datepicker();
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
        plotData.push({ 'x': myArr[i].DateTime, 'y': myArr[i].Value})
    } // push and pop http://book.mixu.net/node/ch5.html
    
    // Line width
    if (plotType == "line") {
        var borderWidth = 2
        var isFilled = false
    }
    else {
        var borderWidth = 1
        var isFilled = true
    };
    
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
                fill: isFilled
            }]
        },
        options: {
            maintainAspectRatio: false,
            scales: {
                xAxes: [{
                    type: 'time',
                    display: true,
                    time: {
                        min: datetimeArray[0],
                        max: datetimeArray[myArr.length],
                        distribution: 'linear'
                    }
                }],
                yAxes: [{

                }],
            },
        }
    })
};

