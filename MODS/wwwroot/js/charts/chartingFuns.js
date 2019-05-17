function plotChart(data, colName, plotType) {
    // charting version 2: https://github.com/FVANCOP/ChartNew.js/
    var myArr = jQuery.parseJSON(data);
    // renew chart
    if (window.myLineChart) {
        window.myLineChart.destroy();
    }
    var ctx = document.getElementById('chart').getContext("2d");;
    // generate arrays
    var datetimeArray = [];
    var dataArray = [];
    var labArray = [];
    var plotData = [];
   // var 2dArray = [,];
    testmom = moment('01/12/2016', 'DD/MM/YYYY', true).format();
    
    for (var i = 0; i < myArr.length; i++) {
        datetimeArray.push(Date(myArr[i].DateTime));
        dataArray.push(myArr[i].Value);
        labArray.push(myArr[i].Label);
        // generate 2d array
        plotData.push({ 'x': Date(myArr[i].DateTime), 'y': myArr[i].Value})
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
    
    let myLineChart = new Chart(ctx, {
        
        type: plotType,
        data: {
            labels: labArray,
            datasets: [{
                label: colName,
                data: plotData,
                borderColor: "#3cba9f",
                backgroundColor: "#3cba9f",
                borderWidth: borderWidth,
                fill: fill
            }]
        },
        options: {
            
            maintainAspectRatio: false,
            scales: {
                xAxes: [{
                    type: 'time',
                    
                    distribution: 'linear'
                    
                }],
                yAxes: [{

                }],
            },
        }
    })
    var i = 1;
};

