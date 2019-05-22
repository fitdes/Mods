function onLoad() {
    DatePickers();
};

function DatePickers() {
    var dateFormat = "dd/mm/yy",
        from = $("#from-a, #from-b, #from-c")
            .datepicker({
                dateFormat: dateFormat,
                defaultDate: "",
                changeMonth: true,
                changeYear: true,
                numberOfMonths: 1,
                minDate: new Date('2018-12-01'),
                maxDate: 0
            })
            .on("change", function () {
                to.datepicker("option", "minDate", getDate(this));
            }),
        to = $("#to-a, #to-b, #to-c")
            .datepicker({
                dateFormat: dateFormat,
                defaultDate: "",
                changeMonth: true,
                changeYear: true,
                numberOfMonths: 1,
                maxDate: 0
            })
            .on("change", function () {
                from.datepicker("option", "maxDate", getDate(this));
            });

    function getDate(element) {
        var date;
        try {
            date = $.datepicker.parseDate(dateFormat, element.value);
        } catch (error) {
            date = null;
        }
        return date;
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

