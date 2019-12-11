
var dataArr;
var option;
var isNowList = [];
var piehandler;
function ajaxchartplot() {
    piehandler = echarts.init(document.getElementById('PieChartDiv'));
    var defaultData = [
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

    option = {
        tooltip: {
            show: false,
            trigger: 'item',
            formatter: ""
        },
        title: {
            show: true,
            text: "CELL\nOVERVIEW",
            left: '50%',
            top: '45%',
            textAlign: 'center',
            textStyle: {color: '#000000'}
        },
        series: [
            {
                name: '',
                type: 'pie',
                radius: ['70%', '55%'],
                center: ['50%', '50%'],
                selectedMode: 'single',
                selectedOffset: 0,
                hoverOffset: -10,
                itemStyle: {
                    color: 'rgba(30, 42, 99, 0.6)'
                },
                labelLine: {
                    normal: {
                        length: 60,
                        length2: 30,
                    }
                },
                label: {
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
                data: defaultData
            }
        ]
    };
    piehandler.setOption(option);

    var pathname = window.location.pathname;
    var handler = "?handler=GetData";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            dataArr = $.parseJSON(data);

            var today = new Date();
            var dd = String(today.getDate()).padStart(2, '0');
            var mm = String(today.getMonth() + 1).padStart(2, '0');
            var yyyy = today.getFullYear();
            today = yyyy + '-' + mm + '-' + dd;
            for (var i = 1; i < 13; i++) {
                var isNow = dataArr[i - 1].lastUpdated.toString().split('T')[0] == today ? true : false;
                isNowList.push(isNow);
            }
            plotAllCells();
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    piehandler.on('click', function (params) {
        if (option.series[0].data.length != 1) {
            option.series[0].center = ['50%', '50%'];
            option.series[0].radius = ['80%', '0'];
            option.series[0].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
            option.series[0].labelLine = { emphasis: { show: false } };
            option.title.left = '50%';
            option.title.top = '20%';
            var cellNo = params.dataIndex + 1
            var speed = "";
            var torque = "";
            var temp = "";
            var datetime = ["", ""];
            var engNo = "";
            var project = "";
            if (typeof dataArr !== "undefined") {
                speed = dataArr[params.dataIndex].Speed;
                torque = dataArr[params.dataIndex].Torque;
                temp =  dataArr[params.dataIndex].cltTemp;
                engNo = dataArr[params.dataIndex].engNo;
                project = dataArr[params.dataIndex].Project;
                datetime = dateCorrector(dataArr[params.dataIndex].lastUpdated.toString());
            }
            option.title.text = "Cell " + cellNo + "\n\nEngine No: " + engNo + "\nProject: " + project + "\n\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\n\nLast Updated:\n" + datetime[1] + "\n" + datetime[0];
        } else {
            option.series[0].data = [];
            option.series[0].center = ['50%', '50%'];
            option.series[0].radius = ['70%', '55%'];
            option.title = {text: "CELL\nOVERVIEW", left: '50%', top: '45%'};
            option.series[0].labelLine = { emphasis: { show: true } };
            if (typeof dataArr !== "undefined") {
                plotAllCells();
            } else {
                option.series[0].data = defaultData;
            }
        }
        piehandler.setOption(option);
    });
}

function plotAllCells() {
    option.series[0].data = [];
    option.series[0].radius = ['70%', '55%'];
    option.series[0].center = ['50%', '50%'];
    option.title = { text: "CELL\nOVERVIEW", left: '50%', top: '45%' };
    for (var i = 1; i < 13; i++) {
        var speed = dataArr[i - 1].Speed;
        var torque = dataArr[i - 1].Torque;
        var temp = dataArr[i - 1].cltTemp;
        option.series[0].data.push({ labelLine: { show: true }, value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C"});
        option.series[0].data[i - 1].itemStyle = isNowList[i - 1] ? { color: 'rgb(30, 42, 99)' } : { color: 'rgba(30, 42, 99, 0.6)' };
    }
    piehandler.setOption(option);
}

function dateCorrector(datetime) {
    var _datetime = datetime.split('T');
    var _datetimeArr = _datetime[0].split('-');
    _datetime[0] = _datetimeArr[2] + "-" + _datetimeArr[1] + "-" + _datetimeArr[0];
    return _datetime;
}

function ajaxServiceStatus() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetServiceStatus";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            dataArr = $.parseJSON(data);
            var str = "";
            for (i = 0; i < dataArr.length; i++) {
                var service = dataArr[i];
                var datetime = dateCorrector(service.ServicesLastMessageTime);
                var Errordatetime = dateCorrector(service.ServicesLastErrorTime);
                str += service.ServicesName + "<br/>Last Message: " + service.ServicesLastMessage + " (" + datetime[1] + " " + datetime[0] + ")<br/>Last Error Message: " + service.ServicesLastErrorMessage + " (" + Errordatetime[1] + " " + Errordatetime[0] + ")<br/>" + "<br/>"
            }
            document.getElementById('ServicesBodyDiv').innerHTML = str;
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}