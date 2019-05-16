function updateChart() {
    $("#chart_channel_dropDown").on("click", function () {
        var dropDownClicks = $(this).data("dropDownClicks");
        if (dropDownClicks) {
            // pull_data('chart_channel')

        }
        $(this).data("dropDownClicks", !dropDownClicks);
    });
};

function plotChart(data, colName, plotType) {
    // charting version 2: https://github.com/FVANCOP/ChartNew.js/

    var myArr = jQuery.parseJSON(data);

    // renew chart
    if (window.myLineChart) {
        window.myLineChart.destroy();
    }
    var ctx = document.getElementById('chart');

    //var myArr = JSON.parse(data);
    // generate arrays
    var datetimeArray = [];
    var dataArray = [];
    var labArray = [];
    for (var i = 0; i < myArr.length; i++) {
        datetimeArray.push(Date(myArr[i].DateTime));
        dataArray.push(myArr[i].Value);
        labArray.push(myArr[i].Label);
    } // push and pop http://book.mixu.net/node/ch5.html

    // Line width
    if (plotType == "line") {
        var borderWidth = 2
        var fill = false
    }
    else {
        var borderWidth = 1
        var fill = true
    };

    myLineChart = new Chart(ctx, {
        
        type: plotType,
        data: {
            //labels: ['Red', 'Blue', 'Yellow', 'Green', 'Purple', 'Orange'],
            labels: labArray,
            datasets: [{
                label: colName,
                //data: [10, 2, 1, 5, 2, 3],
                data: dataArray,
                borderColor: "#3cba9f",
                backgroundColor: "#3cba9f",
                borderWidth: borderWidth,
                fill: fill
            }]
        },
        options: {
            
            maintainAspectRatio: false,
            scales: {
                yAxes: [{
                    ticks: {
                        //beginAtZero: true
                    }
                }],
            },
        }
    })
    var i = 1;
};

