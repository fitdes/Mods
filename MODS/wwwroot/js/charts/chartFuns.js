function onLoad() {
    // datePickers
    dateBetweenPicker("#from_1", "#to_1");
    dateBetweenPicker("#from_2", "#to_2");
    dateBetweenPicker("#from_3", "#to_3");
    // listeners
    chartListeners();
};

function plotData(seriesNo) {
    // +1 for model variables
    var _tempSeries = parseInt(seriesNo, 10) + 1;
    // plot data
    var start = "#from_" + _tempSeries;
    var end = "#to_" + _tempSeries;
    var channel = "#channel_dropDown_" + _tempSeries;
    var location = "#cell_dropDown_" + _tempSeries;
    var style = "chart_type_" + _tempSeries;

    if ($(start).val().length > 1 && $(end).val().length > 1) {
        if (valiDates($(start).val()) === true) {
            if (valiDates($(end).val()) === true) {
                ajaxPlotLiveData(start, end, channel, location, style, seriesNo)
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
function plotChart(dataFeed, colName, plotType, seriesNo) {
    // based on prepared DOM, initialize echarts instance
    var myChart = echarts.init(document.getElementById('chart'));
    // Initialise arrays
    window.datetimeArray = [[]];
    window.dataArray = [[]];
    window.labelArray = [[]];
    window.seriesData = [[]];
    window.seriesName = [];
    window.plotSyle = [];
    window.borderWidth = [];
    window.isFilled = [];
    window.pointRadius = [];
    // Process data
    var myArr = jQuery.parseJSON(dataFeed);
    for (var i = 0; i < myArr.length; i++) {
        datetimeArray[seriesNo].push(myArr[i].DateTime);
        dataArray[seriesNo].push(myArr[i].Value);
        labelArray[seriesNo].push(myArr[i].Label);
        // generate x-y data
        seriesData[seriesNo].push([ myArr[i].DateTime, myArr[i].Value ])
    } // push and pop http://book.mixu.net/node/ch5.html
    // Series name
    window.seriesName[seriesNo] = colName;
    if (plotType == "line") {
        plotSyle[seriesNo] = 'line'
    }
    else {
        plotSyle[seriesNo] = 'bar'
    };

    // specify chart configuration item and data
    var option = {
        title: {
            text: 'Live Data Plots'
        },
        tooltip: {
        },
        legend: {
            data: seriesName[0]
        },
        dataZoom: {
            show: true,
            realtime: false,
            start: 0,
            end: 100
        },
        xAxis: {
            type: 'time',
            axisLabel: {
                formatter: (function (value) {
                    return moment(value).format('DD/MM/YY HH:mm');
                })
            }
            //data: datetimeArray[seriesNo]
        },
        yAxis: {},
        series: [{
            name: seriesName[seriesNo],
            type: plotSyle[seriesNo],
            data: seriesData[seriesNo]
        }]
    };
    // use configuration item and data specified to show chart
    myChart.setOption(option);
}

//function plotChartOld(data, colName, plotType, seriesNo) {
    
//    var myArr = jQuery.parseJSON(data);
//    // renew chart
//    if (window.myLineChart) {
//        //window.myLineChart.destroy(); //https://github.com/FVANCOP/ChartNew.js/wiki/180_Update_Chart
        
//        window.datetimeArray[seriesNo] = [];
//        window.dataArray[seriesNo] = [];
//        window.labelArray[seriesNo] = [];
//        window.seriesData[seriesNo] = [];
//    }
//    else {
//        // Initialise arrays
//        window.datetimeArray = [[]];
//        window.dataArray = [[]];
//        window.labelArray = [[]];
//        window.seriesData = [[]];
//        window.seriesName = [];
//        window.plotSyle = [];
//        window.borderWidth = [];
//        window.isFilled = [];
//        window.pointRadius = [];
//    }
//    var ctx = document.getElementById('chart').getContext("2d");

//    for (var i = 0; i < myArr.length; i++) {
//        datetimeArray[seriesNo].push(myArr[i].DateTime);
//        dataArray[seriesNo].push(myArr[i].Value);
//        labelArray[seriesNo].push(myArr[i].Label);
//        // generate x-y data
//        seriesData[seriesNo].push({ 'x': myArr[i].DateTime, 'y': myArr[i].Value })
//    } // push and pop http://book.mixu.net/node/ch5.html
//    window.seriesName[seriesNo] = colName;
//    // Line width
//    if (plotType == "line") {
//        plotSyle[seriesNo] = "Line"
//        borderWidth[seriesNo] = 2
//        isFilled[seriesNo] = false
//        pointRadius[seriesNo] = 1
//    }
//    else {
//        plotSyle[seriesNo] = "bar"
//        borderWidth[seriesNo] = 2
//        isFilled[seriesNo] = true
//    };

//    var data = {
//        datasets: [{

//                type: plotSyle[0],
//                lineTension: 0.1,
//                label: seriesName[0],
//                data: seriesData[0],
//                borderColor: "#3cba9f",
//                backgroundColor: "#3cba9f",
//                borderWidth: borderWidth[0],
//                pointRadius: pointRadius[0],
//                fill: isFilled[0]
//            },
//            {
//                type: plotSyle[1],
//                lineTension: 0.1,
//                label: seriesName[1],
//                data: seriesData[1],
//                borderColor: "#3c40ba",
//                backgroundColor: "#3c40ba",
//                borderWidth: borderWidth[1],
//                pointRadius: pointRadius[1],
//                fill: isFilled[1]
//            },
//            {
//                type: plotSyle[2],
//                lineTension: 0.1,
//                label: seriesName[2],
//                data: seriesData[2],
//                borderColor: "#ba3c3c",
//                backgroundColor: "#ba3c3c",
//                borderWidth: borderWidth[2],
//                pointRadius: pointRadius[2],
//                fill: isFilled[2]
//            }
//        ]
//    }

//    // Date format
//    //    var timeFormat = 'DD/MM/YYYY HH:mm'; 
//    var timeFormat = 'YYYY-MM-DDTHH:mm'; // "2019-05-14T10:07:00"
//    myLineChart = new Chart(ctx, {
//        labels: labelArray[seriesNo],
//        type: 'bar',
//        data: data,
//        options: {
//            maintainAspectRatio: false,
//            scales: {
//                xAxes: [{
//                    type: 'time',
//                    display: true,
//                    scaleLabel: {
//                        display: true,
//                        labelString: 'Date'
//                    },
//                    time: {
//                        parser: timeFormat,
//                        unit: 'day',
//                        tooltipFormat: 'DD/MM/YYYY HH:mm',
//                        displayFormats: {
//                            millisecond: 'HH:mm:ss.SSS',
//                            second: 'HH:mm:ss',
//                            minute: 'HH:mm',
//                            hour: 'HH'
//                        },
//                        min: datetimeArray[seriesNo][0],
//                        max: datetimeArray[seriesNo][datetimeArray[seriesNo].length]
//                        //distribution: 'linear'
//                    }
//                }],
//                yAxes: [{

//                }],
//            },
//        }
//    })
//};

