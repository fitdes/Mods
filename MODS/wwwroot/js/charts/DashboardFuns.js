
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
var dataArr;
var option;
function ajaxgetpispeeds() {
    var piehandler = echarts.init(document.getElementById('main'));
    option = {
        tooltip: {
            show: false,
            trigger: 'item',
            formatter: ""
        },
        title: {
            show: false,
            text: "",
            left: '50%',
            top: '20%',
            textAlign: 'center'
        },
        series: [
            {
                name: '',
                type: 'pie',
                radius: ['80%', '65%'],
                center: ['50%', '50%'],
                selectedMode: 'single',
                selectedOffset: 0,
                hoverOffset: -10,
                labelLine: {
                    textStyle: {
                        color: '#800000'
                    },
                    normal: {
                        length: 60,
                        length2: 30
                    }
                },
                label: {
                    textStyle: {
                        color: '#800000'
                    },
                    normal: {
                        formatter: "{b}",
                        rich: {
                            a: {
                                fontWeight: 'bold'
                            }
                        }
                    },
                    emphasis: {
                        show: true,
                        textStyle: {
                            fontWeight: 'bold'
                        }
                    }
                },
                data: [
                    { value: 1, name: 'Cell 1' },
                    { value: 1, name: 'Cell 2' },
                    { value: 1, name: 'Cell 3' },
                    { value: 1, name: 'Cell 4' },
                    { value: 1, name: 'Cell 5' },
                    { value: 1, name: 'Cell 6' },
                    { value: 1, name: 'Cell 7' },
                    { value: 1, name: 'Cell 8' },
                    { value: 1, name: 'Cell 9' },
                    { value: 1, name: 'Cell 10' },
                    { value: 1, name: 'Cell 11' },
                    { value: 1, name: 'Cell 12' }
                ]
            }
        ]
    };
    piehandler.setOption(option);

    var pathname = window.location.pathname;
    var handler = "?handler=GetSpeeds";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            dataArr = $.parseJSON(data);
            for (var i = 1; i < 13; i++) {
                var speed = dataArr[0][i - 1].ChannelValue;
                var torque = dataArr[1][i - 1].ChannelValue;
                var temp = dataArr[2][i - 1].ChannelValue;
                var datetime = dataArr[0][i - 1].Time.toString().split('T');
                option.series[0].data[i - 1].name = "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\nLast Updated: " + datetime[0] + " " + datetime[1];
            }
            piehandler.setOption(option);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    piehandler.on('click', function (params) {
        if (option.series[0].data.length != 1) {
            //option.series[0].center = ['10%', '20%'];
            option.series[0].radius = ['80%', '0'];
            option.series[0].data = [{ value: 1, itemStyle: { color: params.color } }];
            option.title.show = true;
            var cellNo = params.dataIndex + 1
            var speed = (typeof dataArr === "undefined") ? "" : dataArr[0][params.dataIndex].ChannelValue;
            var torque = (typeof dataArr === "undefined") ? "" : dataArr[1][params.dataIndex].ChannelValue;
            var temp = (typeof dataArr === "undefined") ? "" : dataArr[2][params.dataIndex].ChannelValue;
            var datetime = (typeof dataArr === "undefined") ? ["",""] : dataArr[0][params.dataIndex].Time.toString().split('T');
            option.title.text = "Cell " + cellNo + "\n\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\nLast Updated: " + datetime[0] + " " + datetime[1]
        } else {
            option.series[0].data = [];
            option.series[0].center = ['50%', '50%'];
            option.series[0].radius = ['80%', '65%'];
            option.title.show = false;
            if (typeof dataArr !== "undefined") {
                for (var i = 1; i < 13; i++) {
                    var speed = dataArr[0][i - 1].ChannelValue;
                    var torque = dataArr[1][i - 1].ChannelValue;
                    var temp = dataArr[2][i - 1].ChannelValue;
                    var datetime = dataArr[0][i - 1].Time.toString().split('T');
                    option.series[0].data.push({ value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " degrees C\nLast Updated: " + datetime[0] + " " + datetime[1] });
                }
            } else {
                option.series[0].data = [
                    { value: 1, name: 'Cell 1' },
                    { value: 1, name: 'Cell 2' },
                    { value: 1, name: 'Cell 3' },
                    { value: 1, name: 'Cell 4' },
                    { value: 1, name: 'Cell 5' },
                    { value: 1, name: 'Cell 6' },
                    { value: 1, name: 'Cell 7' },
                    { value: 1, name: 'Cell 8' },
                    { value: 1, name: 'Cell 9' },
                    { value: 1, name: 'Cell 10' },
                    { value: 1, name: 'Cell 11' },
                    { value: 1, name: 'Cell 12' }
                ];
            }
        }
        piehandler.setOption(option);
    });
}

function showTable() {

}

function ajaxgetsunburstspeeds() {
    var piehandler = echarts.init(document.getElementById('main'));

    var data = [
        { name: 'Cell 1', value: 1 },
        { name: 'Cell 2', value: 1 },
        { name: 'Cell 3', value: 1 },
        { name: 'Cell 4', value: 1 },
        { name: 'Cell 5', value: 1 },
        { name: 'Cell 6', value: 1 },
        { name: 'Cell 7', value: 1 },
        { name: 'Cell 8', value: 1 },
        { name: 'Cell 9', value: 1 },
        { name: 'Cell 10', value: 1 },
        { name: 'Cell 11', value: 1 },
        { name: 'Cell 12', value: 1 }
    ];

    option = {
        series: {
            type: 'sunburst',
            data: data,
            radius: [0, '80%'],
            label: {
                rotate: 'radial'
            }
        }
    };

    piehandler.setOption(option);

    //piehandler.on('click', function (params) {
    //    option.series.center = ['30%', '50%']
    //    option.series.radius = [0, '30%']
    //    piehandler.setOption(option)
    //});

    piehandler.on('dblclick', function (params) {
        option.series.center = ['50%', '50%']
        option.series.radius = [0, '80%']
        piehandler.setOption(option)
    });

    //var pathname = window.location.pathname;
    //var handler = "?handler=GetSpeeds";
    //var actionpath = pathname + handler;
    //$.ajax({
    //    dataType: 'json',
    //    url: actionpath,
    //    type: 'POST',
    //    headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
    //    success: function (data) {
    //        var dataArr = $.parseJSON(data);
    //        for (var i = 1; i < 13; i++) {
    //            var speed = dataArr[0][i - 1].ChannelValue;
    //            document.getElementById('engSpeed' + i).innerHTML = "Eng Speed: " + speed + " rpm";
    //            var torque = dataArr[1][i - 1].ChannelValue;
    //            document.getElementById('engtorque' + i).innerHTML = "Eng Torque: " + torque + " Nm";
    //            var temp = dataArr[2][i - 1].ChannelValue;
    //            document.getElementById('clttemp' + i).innerHTML = "Coolant Temp: " + temp + " degrees C";
    //            var datetime = dataArr[0][i - 1].Time.toString().split('T');
    //            document.getElementById('lastupdated' + i).innerHTML = "<br />Last Updated: " + datetime[0] + " " + datetime[1];
    //        }
    //    },
    //    error: function () {
    //        alert("AJAX Request Failed");
    //    }
    //})
}