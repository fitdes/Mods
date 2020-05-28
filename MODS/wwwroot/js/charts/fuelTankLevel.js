var overviewOption = {
    title: {
        show: true,
        text: "Fuel Tank Volumes\r\n(Updated: ",
        left: "center"
    },
    xAxis: {
        type: 'category',
        name: "Click on a tank to see it's volume over the last week\r\n{small|(Estimated empty tank dates are based on the last weeks usage)}",
        nameLocation: 'center',
        nameGap: 25,
        nameTextStyle: {
            fontWeight: 'bolder',
            fontSize: '16',
            rich: {
                small: {
                    fontsize: '12'
                }
            }
        },
        data: ['Tank 1', 'Tank 2', 'Tank 3', 'Tank 4', 'Tank 5', 'Tank 6']
    },
    yAxis: {
        type: 'value',
        //max: 20000
    },
    tooltip: {},
    series: [{
        name: 'Volume',
        data: [0, 0, 0, 0, 0, 0],
        type: 'bar',
        stack: 'two',
    },
    {
        name: 'Ullage',
        data: [0, 0, 0, 0, 0, 0],
        type: 'bar',
        stack: 'two',
        label: {
            position: 'top',
            color: '#000',
            fontSize: 12,
            fontWeight: 'bolder',
            show: true,
            backgroundColor: '#ffffff',
            borderColor: '#C23531',
            borderWidth: 2,
            borderRadius: 4,
            padding: 4,
            rich: {
                a: {
                    fontSize: 10,
                    fontWeight: 'bolder',
                }
            }
        }
    }]
};


function overviewLoad() {    
    chartHandler = echarts.init(document.getElementById('overviewChart'));
    chartHandler.setOption(overviewOption);
    fuelLevelAjax();
}

function chartLoad() {

    onLoadChart("Live Fuel Data Chart");
    setTimeout(function () {
        $(document).ready(function () {
          //  accordionMenu(0);

            var accBtns = document.getElementsByClassName("accordionButton");
            accBtns[0].innerHTML = "Fuel Chart Config";
            accBtns[1].innerHTML = "Fuel Chart View";

            for (var series = 1; series < 4; series++) {
                $("#cellDropDown_1_" + series + " > option").each(function () {
                    $(this).remove();
                });

                //$("#chartPeriod_1_" + series).css("width", 285);
            }
            for (var series = 1; series < 4; series++) {
                for (var i = 1; i < 7; i++) {
                    var tankNo = "Tank " + i;
                    $('#cellDropDown_1_' + series).append("<option value='" + tankNo + "'>" + tankNo + "</option>");
                }
            }
            var div = document.getElementById("chart_1");
            var chart = echarts.init(div);
        });
    }, 750);
}

function fuelLevelsListeners() {
    for (var i = 0; i <= 1; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () {
            accordionMenu(j);
        });
    }

    chartHandler.on('click', function (params) {
        autoFillChart(params.name);
    })
}

function drawOverview(dataArr) {
    var fuelTypes = dataArr[0];
    overviewOption.series[0].data = dataArr[2][0];
    overviewOption.series[1].data = dataArr[2][1];
    overviewOption.title.text += dataArr[3] + ")";
    overviewOption.series[1].label.formatter = function (params) {
        var vol = overviewOption.series[0].data[params.dataIndex];
        percent = (vol / (vol + params.value)) * 100
        return vol + " - " + percent.toFixed(2) + "%\r\n{a|Fuel Type: " + fuelTypes[params.dataIndex] + "}\r\n{a|Est. Empty Date:\r\n" + dataArr[1][params.dataIndex] + "}";
    }
}
 
function fuelLevelAjax() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetFuelLevelData";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            dataArr = $.parseJSON(data);
            drawOverview(dataArr);
            chartHandler.setOption(overviewOption);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function autoFillChart(tank) {
    $("#cellDropDown_1_1 option:contains(" + tank + ")").attr('selected', 'selected');
    $("#from_1_1").datepicker("setDate", "-7");
    $("#plot_1_1").click();
    $("html, body").animate({ scrollTop: $(document).height() }, "slow");
}