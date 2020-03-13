var overviewOption = {
    title: {
        show: true,
        text: "Fuel Tank Volumes\r\n(Updated: ",
        left: "center"
    },
    xAxis: {
        type: 'category',
        data: ['Tank 1', 'Tank 2', 'Tank 3', 'Tank 4', 'Tank 5', 'Tank 6']
    },
    yAxis: {
        type: 'value'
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
            fontsize: 16,
            fontWeight: 'bolder',
            show: true,
            formatter: function (params) {
                var vol = overviewOption.series[0].data[params.dataIndex];
                percent = (vol / (vol + params.value)) * 100
                return vol + "\r\n" + percent.toFixed(2) + "%";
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
    onLoad();
    setTimeout(function () {
        $("#cellDropDown_1_1 > option").each(function () {
            $(this).remove();
        });
        for (var i = 1; i < 7; i++) {
            var tankNo = "Tank " + i;
            $('#cellDropDown_1_1').append("<option value='" + tankNo + "'>" + tankNo + "</option>");
        }
    }, 150);
}

function fuelLevelsListeners() {
    for (var i = 0; i <= 1; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        //window.accordionMenuMemory[j] = false;
        $(accordion).on("click", function () {
            //window.accordionMenuMemory[j] = !window.accordionMenuMemory[j];
            accordionMenu(j);
        });
    }

    chartHandler.on('click', function (params) {
        var tank = params.name;
    })
}

function drawOverview(dataArr) {
    overviewOption.series[0].data = dataArr[0][0];
    overviewOption.series[1].data = dataArr[0][1];
    overviewOption.title.text += dataArr[1] + ")"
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