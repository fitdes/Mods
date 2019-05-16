function updateChart() {
    $("#chart_channel_dropDown").on("click", function () {
        var dropDownClicks = $(this).data("dropDownClicks");
        if (dropDownClicks) {
            // pull_data('chart_channel')

        }
        $(this).data("dropDownClicks", !dropDownClicks);
    });
};

function plot() {
    alert("In plot");
}
 
function plotChart(data, colName) {
    // charting version 2: https://github.com/FVANCOP/ChartNew.js/

    // renew chart
    if (window.myLineChart) {
        window.myLineChart.destroy();
    }
    var ctx = document.getElementById('chart');

    var myArr = jQuery.parseJSON(data);
    //var myArr = JSON.parse(data);
    // generate arrays
    var datetimeArray = [];
    var dataArray = []; 
    var labArray = [];
    for (var i = 0; i < myArr.length ; i++) {
        datetimeArray.push(Date(myArr[i].DateTime));
        dataArray.push(myArr[i].Value);
        labArray.push(myArr[i].Label);
    }
    
    // push and pop http://book.mixu.net/node/ch5.html

    myLineChart = new Chart(ctx, {
        type: 'bar',
        data: {
            //labels: ['Red', 'Blue', 'Yellow', 'Green', 'Purple', 'Orange'],
            labels: labArray,
            datasets: [{
                label: colName,
                //data: [10, 2, 1, 5, 2, 3],
                data: dataArray,
                //backgroundColor: [
                //    'rgb(255, 99, 132)',
                //    'rgb(54, 162, 235)',
                //    'rgb(255, 206, 86)',
                //    'rgb(75, 192, 192)',
                //    'rgb(153, 102, 255)',
                //    'rgb(255, 159, 64)'
                //],
                //borderColor: [
                //    'rgb(255, 99, 132)',
                //    'rgb(54, 162, 235)',
                //    'rgb(255, 206, 86)',
                //    'rgb(75, 192, 192)',
                //    'rgb(153, 102, 255)',
                //    'rgb(255, 159, 64)'
                //],
                borderWidth: 1
            }]
        },
        options: {
            maintainAspectRatio: false,
            scales: {
                yAxes: [{
                    ticks: {
                        //beginAtZero: true
                    }
                }]
            }
        }
    })
    var i = 1;
};

