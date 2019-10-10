function plotData() {
    var locationDD = parseInt(document.getElementById('residencyPlot_location_dropDown').selectedIndex, 10);
    var locationId = locationDD + 1;

    var engDd = document.getElementById('residencyPlot_engId_dropDown');
    var engId = parseInt(engDd.options[engDd.selectedIndex].text, 10);

    var i = 'hi';

    ajaxPlotHeatMap(locationId, engId);
};

function plotHeatMap(dataFeed) {
    // https://www.echartsjs.com/en/option.html#series-heatmap.type

    // Process data
    var myArray = jQuery.parseJSON(dataFeed);
    var xAxisArray = [];
    var yAxisArray = [];
    var seriesArray = [];
    var minutesArray = [];
    var maxVal = 0;

    var myArrayLength = myArray.length;
    var funcs = [];


    for (var _i = 0; _i < myArray.length; _i++) {
        (function (i) {
            funcs[i] = function () {
                for (var j = 0; j < myArray[i].Entry.length; j++) {
                    // good for output ===== seriesArray.push({x: myArray[i].Entry[j].Speeds, y: myArray[i].TorqueBand, z: myArray[i].Entry[j].Value});
                    seriesArray.push([myArray[i].Entry[j].Speeds, myArray[i].TorqueBand, parseInt(myArray[i].Entry[j].Value)]);
                    minutesArray.push(parseInt(myArray[i].Entry[j].Value));
                    if (seriesArray[seriesArray.length-1][2] > maxVal) {
                        maxVal = seriesArray[seriesArray.length - 1][2];
                    };
                }
            }
        })(_i);
    };
    for (var k = 0; k < myArray.length; k++) {
        funcs[k]();
    };

    if (myChart) {
        myChart.dispose()
    };
    var chartId = "resChart";
    var myChart = echarts.init(document.getElementById(chartId));
    
    var option = {
        title: {
            text: 'Residency Plot',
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
            name: 'Speed (RPM)',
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
            name: 'Torque (Nm)',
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
                color: ['#aac3fa', '#5bcfb0', '#5db337', '#abab26', '#9e2121']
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
    myChart.setOption(option);
};

function showTable(html) {
    document.getElementById('viewTable').innerHTML = html;

};