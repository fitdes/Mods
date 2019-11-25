
function plotgauges() {
    var gauge1 = document.getElementById('cell1gauge');
    var gauge2 = document.getElementById('cell2gauge');
    var gauge3 = document.getElementById('cell3gauge');
    var gauge4 = document.getElementById('cell4gauge');
    var gauge5 = document.getElementById('cell5gauge');
    var gauge6 = document.getElementById('cell6gauge');
    var gauge7 = document.getElementById('cell7gauge');
    var gauge8 = document.getElementById('cell8gauge');
    var gauge9 = document.getElementById('cell9gauge');
    var gauge10 = document.getElementById('cell10gauge');
    var gauge11 = document.getElementById('cell11gauge');
    var gauge12 = document.getElementById('cell12gauge');

    option = {
        tooltip: {
            formatter: "{b} <br/>{a} : {c}rpm"
        },
        series: [
            {
                name: 'Eng Speed',
                type: 'gauge',
                max: 6000,
                radius: '100%',
                splitNumber: 6,
                axisLine: {
                    lineStyle: {
                        width: 8
                    }
                },
                detail: {
                    fontSize: 16,
                    formatter: '{value} rpm',
                    offsetCenter: [0, '90%']
                },
                title: {
                    fontWeight: 'bolder',
                    fontSize: 20,
                    offsetCenter: [0, '-120%'],
                },
                splitLine: {
                    length: 20,
                    lineStyle: {
                        color: 'auto'
                    }
                },
                pointer: {
                    width: 5
                },
                data: [{ value: 0, name: '' }]
            }
        ]
    };

    ajaxgetspeed(option, gauge1, 1);
    ajaxgetspeed(option, gauge2, 2);
    ajaxgetspeed(option, gauge3, 3);
    ajaxgetspeed(option, gauge4, 4);
    ajaxgetspeed(option, gauge5, 5);
    ajaxgetspeed(option, gauge6, 6);
    ajaxgetspeed(option, gauge7, 7);
    ajaxgetspeed(option, gauge8, 8);
    ajaxgetspeed(option, gauge9, 9);
    ajaxgetspeed(option, gauge10, 10);
    ajaxgetspeed(option, gauge11, 11);
    ajaxgetspeed(option, gauge12, 12);
};

function ajaxgetspeed(option, objhandler, cell) {
    var gauge = echarts.init(objhandler);
    
    var pathname = window.location.pathname;
    var handler = "?handler=GetSpeedNow";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        data: {
            cell: cell
        },
        success: function (data) {
            var time = data.time.toString().split('T');
            option.series[0].data[0].value = data.speed;
            option.series[0].data[0].name = "Cell " + cell;
            option.series[0].detail.formatter = "{value} rpm\r\nLast Updated:\r\n" + time[0] + " " + time[1];
            gauge.setOption(option, true);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    })
}

function ajaxgetspeeds() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetSpeeds";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            var dataArr = $.parseJSON(data);
            for (var i = 1; i < 13; i++) {
                var speed = dataArr[0][i - 1].ChannelValue;
                document.getElementById('engSpeed' + i).innerHTML = "Eng Speed: " + speed + " rpm";
                var torque = dataArr[1][i - 1].ChannelValue;
                document.getElementById('engtorque' + i).innerHTML = "Eng Torque: " + torque + " Nm";
                var temp = dataArr[2][i - 1].ChannelValue;
                document.getElementById('clttemp' + i).innerHTML = "Coolant Temp: " + temp + " degrees C";
                var datetime = dataArr[0][i - 1].Time.toString().split('T');
                document.getElementById('lastupdated' + i).innerHTML = "<br />Last Updated: " + datetime[0] + " " + datetime[1];
            }
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    })
}