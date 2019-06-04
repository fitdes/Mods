function onLoad() {
    // datePickers
    for (var i = 1; i < 4; i++) {
        dateBetweenPicker("#from_" + i, "#to_" + i);
    }
    //dateBetweenPicker("#from_1", "#to_1");
    //dateBetweenPicker("#from_2", "#to_2");
    //dateBetweenPicker("#from_3", "#to_3");
    // listeners
    //chartListeners();
};

function plotData(seriesNo) {
    // +1 for model variables
    var _tempSeries = parseInt(seriesNo, 10) + 1;
    var channel = "#channel_dropDown_" + _tempSeries;
    var location = "#cell_dropDown_" + _tempSeries;
    var style = "chart_type_" + _tempSeries;
    // Check whether default dates are being used
    if (document.getElementById('chart_period_' + _tempSeries).style.display === "none") {
        _tempSeries = 1;
    }
    // plot data
    var start = "#from_" + _tempSeries;
    var end = "#to_" + _tempSeries;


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

    if (seriesNo === 0) {
        document.getElementById('middle').style.visibility = "visible";
    }
    else {
        document.getElementById('right').style.visibility = "visible";
    }
    // Initialise arrays
    if (typeof window.datetimeArray === 'undefined' || window.datetimeArray === null) {
        window.datetimeArray = [[]];
        window.dataArray = [[]];
        window.labelArray = [[]];
        window.seriesData = [[]];
        window.seriesList = [[]];
        window.yAxisList = [[]];
        window.seriesName = [];
        window.plotStyle = [];
        window.borderWidth = [];
        window.isFilled = [];
        window.pointRadius = [];
    }
    else {
        window.datetimeArray[seriesNo] = [];
        window.dataArray[seriesNo] = [];
        window.labelArray[seriesNo] = [];
        window.seriesData[seriesNo] = [];
        window.seriesList[seriesNo] = [];
        window.yAxisList[seriesNo] = [];
    };
    // Process data
    var myArr = jQuery.parseJSON(dataFeed);
    for (var i = 0; i < myArr.length; i++) {
        datetimeArray[seriesNo].push(myArr[i].DateTime);
        dataArray[seriesNo].push(myArr[i].Value);
        labelArray[seriesNo].push(myArr[i].Label);
        // generate x-y data
        seriesData[seriesNo].push([myArr[i].DateTime, myArr[i].Value])
    } // push and pop http://book.mixu.net/node/ch5.html
    // Series name
    window.seriesName[seriesNo] = colName;
    // Series type
    if (plotType == "line") {
        plotStyle[seriesNo] = 'line'
    }
    else {
        plotStyle[seriesNo] = 'bar'
    };
    // Add series
    window.seriesList[seriesNo] = {
        name: seriesName[seriesNo],
        type: plotStyle[seriesNo],
        animation: false,
        yAxisIndex: seriesNo,
        data: seriesData[seriesNo],
        sampling: 'average'
    };
    // Axis config
    if (seriesNo === 1) {
        axisPosition = 'right'
    }
    else {
        axisPosition = 'left'
    };
    if (seriesNo === 2) {
        axisOffset = 60
    }
    else {
        axisOffset = 0
    };
    // Add yAxis
    window.yAxisList[seriesNo] = {
        type: 'value',
        name: seriesName[seriesNo],
        position: axisPosition,
        offset: axisOffset,
        nameRotate: 10,
        splitLine: {
            lineStyle:
            {
                opacity: '0'
            }
        },
        axisLine: { onZero: 0 }
    };

    // specify chart configuration item and data
    var option = {
        title: {
            text: 'Live Data Plots'
        },
        tooltip: {
            trigger: 'axis',
            axisPointer: {
                type: 'cross',
                animation: false,
                label: {
                    backgroundColor: '#505765'
                }
            }
        },
        legend: {
            //data: seriesName[0]
        },
        grid: {
            show: false
        },
        dataZoom: {
            show: true,
            realtime: true,
            start: 0,
            end: 100
        },
        xAxis: {
            type: 'time',
            axisLine: {
                lineStyle: {
                    opacity: '0'
                }
            },
            axisLabel: {
                formatter: (function (value) {
                    return moment(value).format('DD/MM/YY HH:mm');
                })
            }
        },
        yAxis: window.yAxisList,
        series: window.seriesList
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

