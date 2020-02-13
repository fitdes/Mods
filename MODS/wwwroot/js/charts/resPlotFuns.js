// Various functionality for the residency plot

// Stores count of series
var engineCount;
var chartHandle;

function plotResData(itemId) {
    var compSelection = $('#residencyPlot_component_dropDown').children("option").filter(":selected").text();
    // set table class name
    var componentName = compSelection.substring(0, 3).toLowerCase();

    ajaxPlotHeatMap(itemId, componentName);
};

function ajaxPlotHeatMap(itemId, componentName) {
    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=BindChartData";
    var actionpath = pathname + handler;

    var engines;

    var chartId = "resChart";
    if (chartHandle) {
        chartHandle.dispose()
    };
    chartHandle = echarts.init(document.getElementById(chartId));
    chartHandle.showLoading();

    //ajax call
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: 'POST',
        url: actionpath,
        data: {
            itemId: itemId,
            componentName: componentName
        },
        ContentType: "application/Json;Charset=utf-8",
        dataType: 'json',
        success: function (retData) {
            chartHandle.hideLoading();
            plotHeatMap(0, retData, 1);
        },
        error: function () {
            alert("Operation failed. Please try again or contact support");
        }
    })
};

function plotHeatMap(engSeries, dataFeed, newSeries) {
    // https://www.echartsjs.com/en/option.html#series-heatmap.type

    if (typeof engSeries === 'undefined' || engSeries === null) {
        engSeries = 0;
    }

    // Full refresh
    if (typeof window.chartData === 'undefined' || window.chartData === null || newSeries === 1) {
        window.chartData = new Object();

        // Process data - can be multiple datasets
        var resArrays = jQuery.parseJSON(dataFeed);

        engineCount = resArrays.length;

        var buttonLabels = new Object();

        // Group individual results
        for (var l = 0; l < resArrays.length; l++) {
            window.chartData[l] = resArrays[l]; // Start from one, zero'th array being the sum of all
            buttonLabels[l] = resArrays[l].EngineSerial;
        };

        var engMesEl = document.getElementById("engMessage");
        $(engMesEl).empty();

        document.getElementById("chartSection").removeAttribute("hidden");

        // Generate engine options
        if (resArrays.length > 2) {
            document.getElementById("engSelect").removeAttribute("hidden");
            generateEngSelector(buttonLabels, engineCount);
            $(engMesEl).append("Select engine:");
            // Add listener to dropdown
            $("#residencyPlot_engine_dd").on("change", function () {
                var id = document.getElementById('residencyPlot_engine_dd').selectedIndex;
                plotHeatMap(id);
            })
        }
    } // end of full refresh
    chartArray = window.chartData[engSeries].ResSqlRes;
    var engNum = window.chartData[engSeries].EngineId;

    // Get minute value, convert to hours
    var sumMins = window.chartData[engSeries].Sum;
    var totTime;
    var hourHours;
    if (sumMins > 59) {
        var hrs = Math.floor(sumMins / 60);
        if (hrs > 1) {
            hourHours = " hours ";
        }
        else {
            hourHours = " hour ";
        }
        var mins = (sumMins - (hrs * 60))
        totTime = " (Sum: " + hrs + hourHours + mins + " minutes)";
    }
    else {
        totTime = " (Sum: " + sumMins + " minutes)";
    }

   //var timeSum = " (" + window.chartData[engSeries].Sum  + " minutes)";
    if (engSeries == 0) {
        if (engineCount > 1) {
            var engSerial = window.chartData[1].EngineSerial;
        }
        else {
            var engSerial = "no data available"
        }
    }
    else {
        var engSerial = window.chartData[engSeries].EngineSerial;
    }
    var titleText;
    if (engNum == '0') {
        if (engineCount > 2) {
            titleText = (engineCount - 1) + " Engines";
        }
        else {
            if (engineCount == 1) {
                titleText = (engineCount - 1) + " Engines";
            }
            else {
                titleText = "Engine " + engSerial;
            }
        }
    }
    else {
        titleText = "Engine " + engSerial;
    }
    titleText = "Minute-Based Residency Plot of " + titleText + totTime //" (minutes)"

    var xAxisArray = [];
    var yAxisArray = [];
    var seriesArray = [];
    var minutesArray = [];
    var maxVal = 0;

    var myArrayLength = chartArray.length;
    var funcs = [];

    // Check if there are data
    //if (chartArray.length > 1) {
        // Put data in plotable array
        for (var _i = 0; _i < chartArray.length; _i++) {
            (function (i) {
                funcs[i] = function () {
                    for (var j = 0; j < chartArray[i].Speeds.length; j++) {
                        // good for output ===== seriesArray.push({x: myArray[i].Entry[j].Speeds, y: myArray[i].TorqueBand, z: myArray[i].Entry[j].Value});
                        seriesArray.push([chartArray[i].Speeds[j].SpeedBracket, chartArray[i].TorqueBracket, parseInt(chartArray[i].Speeds[j].Minutes)]);
                        minutesArray.push(parseInt(chartArray[i].Speeds[j].Minutes));
                        if (seriesArray[seriesArray.length - 1][2] > maxVal) {
                            maxVal = seriesArray[seriesArray.length - 1][2];
                        };
                    }
                }
            })(_i);
        };

        // Store data for download
        window.seriesArray = new Object();
        window.seriesArray = seriesArray;

        for (var k = 0; k < chartArray.length; k++) {
            funcs[k]();
        };

        //var chartId = "resChart";
        //if (chartHandle) {
        //    chartHandle.dispose()
        //};
        //var chartHandle = echarts.init(document.getElementById(chartId));
        //chartHandle.showLoading();

        var option = {
            title: {
                text: titleText,
                x: 'center',
                align: 'right'
            },
            emphasis: {
                label: {
                    fontWeight: 'bold',
                    fontSize: 18,
                    color: 'auto'
                }
            },
            tooltip: {
                position: 'top'
            },
            animation: false,
            grid: {
                height: '65%',
                y: '10%'
            },
            xAxis: {
                type: 'category',
                splitArea: {
                    show: true
                },
                axisLabel: {
                    rotate: 30,
                    align: 'right',
                    verticalAlign: 'top'
                },
                nameTextStyle: {
                    fontSize: 14
                },
                name: 'Speed Range (RPM)',
                nameLocation: 'middle',
                nameGap: 65
            },
            yAxis: {
                type: 'category',
                splitArea: {
                    show: true
                },
                nameTextStyle: {
                    fontSize: 14
                },
                name: 'Torque Range (Nm)',
                nameLocation: 'middle',
                nameGap: 105
            },
            visualMap: {
                min: 0,
                max: maxVal,
                calculable: true,
                orient: 'horizontal',
                left: 'center',
                bottom: '0%',
                inRange: {
                    //color: ['#6369cf', '#ffff70', '#ed5a5a']
                    //color: ['#8ac470', '#d9d95b', '#ed5a5a']
                    //color: ['#5b5bd9', '#4fbdbd', '#5db337', '#d9d95b', '#ed5a5a']
                    //color: ['#94ade3', '#5bcfb0', '#5db337', '#abab26', '#9e2121']
                    //color: ['#c4d7ff', '#aac3fa', '#79d9cc', '#73d19c', '#5bcfb0', '#5db337', '#abab26', '#9e2121']
                    //color: ['#c4d7ff', '#82a9ff', '#5bbdaf', '#4cb582', '#73d19c', '#5db337', '#abab26', '#9e2121']
                    //color: ['#9cbcff', '#82a9ff', '#5bbdaf', '#4cb582', '#48c27d', '#5db337', '#abab26', '#9e2121']
                    //color: ['#9cbcff', '#82a9ff', '#5bbdaf', '#48c27d', '#5db337', '#abab26', '#9e7021', '#9e2121']
                    color: ['#9cbcff', '#82a9ff', '#48c27d', '#5db337', '#abab26', '#9e7021', '#9e2121']
                    //color: ['#313695', '#4575b4', '#74add1', '#abd9e9', '#e0f3f8', '#ffffbf', '#fee090', '#fdae61', '#f46d43', '#d73027', '#a50026']
                }
            },
            series: [{
                name: 'Minutes',
                type: 'heatmap',
                data: seriesArray,
                label: {
                    normal: {
                        show: true
                    }
                },
                itemStyle: {
                    emphasis: {
                        shadowBlur: 10,
                        shadowColor: 'rgba(0, 0, 0, 0.5)'
                    }
                }
            }]
        };

        // Plot relevant chart series
        chartHandle.setOption(option);
        chartHandle.resize();
 //   }
};

function showTable(html) {
    document.getElementById('viewTable').innerHTML = html;
};

function downloadDataset() {
    var csvContent = '';
    var row = "Speed Range (rpm),Torque Range (Nm),Duration (minutes)";
    csvContent += row + '\r\n';
    for (var i = 0; i < window.seriesArray.length; i++) {
        csvContent += window.seriesArray[i] + '\r\n';
    }
    if (csvContent == '') {
        alert("Invalid data");
        return;
    }
    downloadCsv(csvContent);
};

function downloadCsv(csvContent) {
    var blob = new Blob([csvContent], { type: "text/csv;charset=utf-8;" });
    var fileName = "ChartData.csv";
    if (navigator.msSaveBlob) { // IE 10+
        navigator.msSaveBlob(blob, fileName)
    } else {
        var link = document.createElement("a");
        if (link.download !== undefined) { // feature detection
            // Browsers that support HTML5 download attribute
            var url = URL.createObjectURL(blob);
            link.setAttribute("href", url);
            link.setAttribute("download", fileName);
            link.style = "visibility:hidden";
            document.body.appendChild(link);
            link.click();
            document.body.removeChild(link);
        }
    };
};