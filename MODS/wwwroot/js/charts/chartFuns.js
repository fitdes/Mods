var chartTitle;
function onLoadChart(title) {
    chartTitle = title;
    var selectedCell = "Test Cell " + sessionStorage.getItem("selectedCell");
    ajaxAddChart(1, selectedCell);
    newSectionConfig(1);
};

function newSectionConfig(section) {
    loadDateSelectors(section);
    // var lastSection = section - 1;
    var accordionMenuNum = (section - 1) * 2;
    accordionMenu(accordionMenuNum);
    chartListeners();

    setTimeout(function () {
        for (var series = 1; series < 5; series++) {
            var select = "#channelDropDown_" + section + "_" + series;
            //$(select + "option[value='Eng_Speed']").attr("selected", true);
            $(select + " option:contains(Eng_Speed)").attr('selected', 'selected');
            $(select).combobox();
        }
    }, 150);
};

function loadDateSelectors(section) {
    for (var i = 1; i < 4; i++) {
        var from = "#from_" + section + "_" + i;
        var to = "#to_" + section + "_" + i;
        dateBetweenPicker(from, to);
    }
};

function plotData(seriesId, cellNo, chartType) { //, plotButtonText) {
    // +1 for model variables
    var _tempSeries = seriesId[0] + "_" + seriesId[1];
    var channel = "#channelDropDown_" + _tempSeries;
    var location = cellNo;
    var yMin = "#yMin_" + _tempSeries;
    var yMax = "#yMax_" + _tempSeries;
    // Check whether default dates are being used
    if (document.getElementById('shareDate_' + _tempSeries).style.display === 'none') {
        _tempSeries = seriesId[0] + "_1";
    }
    var start = "#from_" + _tempSeries;
    var end = "#to_" + _tempSeries;
    if ($(start).val().length > 1 && $(end).val().length > 1) {
        if (valiDates($(start).val()) === true) {
            if (valiDates($(end).val()) === true) {
                ajaxPlotLiveData(start, end, channel, location, chartType, seriesId, yMin, yMax)
                //plotButtonText();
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

function plotChart(dataFeed, channel, plotType, seriesId, yMin, yMax, locID) {
    // Process data
    var myArray = jQuery.parseJSON(dataFeed);
    var datetimeArray = [];
    var dataArray = [];
    var labelArray = [];
    var seriesArray = [];
    for (var i = 0; i < myArray.length; i++) {
        datetimeArray.push(moment(myArray[i].DateTime).format('DD/MM/YYYY HH:mm'));
        dataArray.push(myArray[i].Value);
        labelArray.push(myArray[i].Label);
        seriesArray.push([myArray[i].DateTime, myArray[i].Value]);
    }
    // Show other series inputs
    if (seriesId[1] === "1") {
        if (document.getElementById(seriesId[0] + '_2').style.visibility != "visible") {
            document.getElementById('cellDropDown_' + seriesId[0] + '_2').selectedIndex = locID - 1;
        }
        document.getElementById(seriesId[0] + '_2').style.visibility = "visible";
    }
    if (seriesId[1] === "2") {
        if (document.getElementById(seriesId[0] + '_3').style.visibility != "visible") {
            document.getElementById('cellDropDown_' + seriesId[0] + '_3').selectedIndex = locID - 1;
        }
        document.getElementById(seriesId[0] + '_3').style.visibility = "visible";
    }
    // Store in data object
    var data = new Object();
    data.seriesName = channel;
    data.location = locID;
    data.datetimeValues = datetimeArray;
    data.dataValues = dataArray;
    data.labels = labelArray;
    data.chartSeries = seriesArray;
    data.plotStyle = ((plotType == "line") ? 'line' : 'bar');
    data.symbol = 'none';
    data.axisPosition = ((seriesId[1] == 2) ? 'right' : 'left');
    data.yMin = (yMin.length > 0 ? yMin : null);
    data.yMax = (yMax.length > 0 ? yMax : null);

    // Add data object to chart object
    if (typeof window.chartData === 'undefined' || window.chartData === null) {
        window.chartData = new Object();
    }
    window.chartData[seriesId[0] + '_' + seriesId[1]] = data; // add unique seriesId series data here

    // Find chart to plot to
    var chartId = "chart_" + seriesId[0];
    var myChart = echarts.init(document.getElementById(chartId));
    // Get relevant data series to insert into chart
    var cDataKeys = Object.keys(window.chartData);
    var s = 0;
    thisChartData = [];
    yAxisList = [];
    for (var i = 0; i < cDataKeys.length; i++) {
        if (findID(cDataKeys[i])[0] === seriesId[0]) {
            thisChartData[s] = {
                name: chartData[cDataKeys[i]].seriesName,
                type: chartData[cDataKeys[i]].plotStyle,
                animation: false,
                symbol: 'none',
                yAxisIndex: s,
                data: chartData[cDataKeys[i]].chartSeries
            };
            window.chartData[cDataKeys[i]];
            yAxisList[s] = {
                type: 'value',
                name: chartData[cDataKeys[i]].seriesName,
                position: ((s == 1) ? 'right' : 'left'),
                offset: ((s == 2) ? '60' : '0'),
                nameRotate: 10,
                min: chartData[cDataKeys[i]].yMin,
                max: chartData[cDataKeys[i]].yMax,
                splitLine: {
                    lineStyle: { opacity: '0' }
                }
            };
            s = s + 1;
        }
    };
    // Configure chart options
    var option = {
        title: {
            text: chartTitle,
            x: 'center',
            align: 'right'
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
            x: 'right',
            formatter: function (name) {
                var legend;
                var locLabel = "Test Cell ";
                if (chartTitle == "Live Fuel Data Chart") {
                    locLabel = "Tank ";
                }
                var objs = Object.keys(chartData);
                for (var i = 0; i < objs.length; i++) {
                    if (chartData[objs[i]].seriesName == name) {
                        let cellNum = chartData[objs[i]].location;
                        if (cellNum === 26) { // 
                            cellNum = 13;
                        }
                        legend = locLabel + cellNum + "\r\n" + name;
                        break;
                    }
                }
                //Object.keys(chartData).forEach((key, index) => {
                //    if (chartData[key].seriesName == name) {
                //        legend = locLabel + chartData[key].location + "\r\n" + name;
                //    }
                //});
                return legend;
            }
        },
        grid: {
            bottom: 60,
            right: '10%',
            left: '12%'
        },
        dataZoom: {
            show: true,
            realtime: true,
            showDetail: false,
            start: 0,
            handleIcon: 'M10.7,11.9H9.3c-4.9,0.3-8.8,4.4-8.8,9.4c0,5,3.9,9.1,8.8,9.4h1.3c4.9-0.3,8.8-4.4,8.8-9.4C19.5,16.3,15.6,12.2,10.7,11.9z M13.3,24.4H6.7V23h6.6V24.4z M13.3,19.6H6.7v-1.4h6.6V19.6z',
            end: 100
        },
        xAxis: {
            type: 'time',
            boundaryGap: false,
            axisLine: {
                axisLine: { onZero: false }
            },
            axisLabel: {
                formatter: (function (value) {
                    return moment(value).format('DD/MM/YY HH:mm');
                })
            }
        },
        yAxis: yAxisList,
        series: thisChartData
    };
    // Plot relevant chart series
    myChart.setOption(option);
};

function downloadDataset(dataFeed) {
    // Process data
    var myArray = jQuery.parseJSON(dataFeed);
    var csvContent = '';
    var row = "";
    for (var index in myArray[0]) {
        row += index + ',';
    }
    row = row.slice(0, -1);
    csvContent += row + '\r\n';
    for (var i = 0; i < myArray.length; i++) {
        var row = "";
        for (var index in myArray[i]) {
            if (index === "Time") {
                var _time = moment(myArray[i][index]).format('DD/MM/YY HH:mm');
                row += '"' + _time + '",';
            }
            else {
                row += '"' + myArray[i][index] + '",';
            }
        }
        row.slice(0, row.length - 1);
        csvContent += row + '\r\n';
    }
    if (csvContent == '') {
        alert("Invalid data");
        return;
    }
    downloadCsv(csvContent);
};

function downloadData(section, range) {
    var lineArray = [];
    if (range === "0") {
        // export all
    }
    else if (range === "1") {
        // export visible
        var myChart = echarts.init(document.getElementById('chart_' + section));
        var axis = myChart.getModel().option.xAxis[0];
        if (axis.rangeStart === 'undefined' || axis.rangeStart === null) {
            // take start and end points as plotted
            range = "0";
        }
        else {
            //https://stackoverflow.com/questions/42503988/echarts-datazoom-event-does-not-return-timestamp-but-only-percentages
            var startTime = moment(axis.rangeStart).format('DD/MM/YYYY HH:mm');
            var endTime = moment(axis.rangeEnd).format('DD/MM/YYYY HH:mm');
        };
    };
    // find datasets in section
    var cDataKeys = Object.keys(window.chartData);
    var s = 0;
    _dataArray = [];
    _datetimeArray = [];
    _seriesName = [];
    for (var i = 0; i < cDataKeys.length; i++) {
        if (findID(cDataKeys[i])[0] === section) {
            _dataArray[s] = window.chartData[cDataKeys[i]].dataValues;
            _datetimeArray[s] = window.chartData[cDataKeys[i]].datetimeValues;
            _seriesName[s] = window.chartData[cDataKeys[i]].seriesName;
            s = s + 1;
        }
    };
    for (var i = 0; i < _dataArray.length; i++) {
        lineArray.push("DateTime (DD/MM/YYYY HH:mm)," + _seriesName[i]);
        _dataArray[i].forEach(function (infoArray, index) {
            if (range === "0") {
                var line = _datetimeArray[i][index] + ',' + infoArray;
                lineArray.push(line);
            }
            else if (range === "1") {
                if (_datetimeArray[i][index] > startTime && _datetimeArray[i][index] <= endTime) {
                    var line = _datetimeArray[i][index] + ',' + infoArray;
                    lineArray.push(line);
                }
            }
        });
    };
    var csvContent = lineArray.join('\n');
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

function appendChart(html, section) {
    var div = document.createElement('div');
    div.id = 'nav_' + section;
    div.innerHTML = html;
    document.getElementById('container').appendChild(div);
    newSectionConfig(section);
};

function removeChart(elementId) {
    var element = document.getElementById(elementId);
    element.parentNode.removeChild(element);
};