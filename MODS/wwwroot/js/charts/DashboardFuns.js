var option = {
    tooltip: {
        show: true,
        trigger: 'item',
        formatter: '{a}'
    },
    legend: {
        data: ['Services Overview', 'Cell Overview',],
        icon: 'diamond',
        selectedMode: false,
        formatter: function (name) {
            return name == "Services Overview" ? "Currently Running" : "Not Running";
        }
    },
    title: {
        show: false,
        text: "",
        left: '50%',
        top: '25%',
        textAlign: 'center',
        textStyle: { color: '#000000' },
        sublink: "/Services/Charting/Dash",
        subtarget: 'self',
        subtext: ""
    },
    series: []
};

var cellsdefaultData = [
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

var servicesdefaultData = [
    { value: 1, name: 'Live Data Data Handler' },
    { value: 1, name: 'Oil Sample Data Handler' },
    { value: 1, name: 'Fuel Tank Level Reader'}
];

var chartHandler = null;
var cellsdataArr = null;
var servicesdataArr = null;
var cellisTodayList = [];
var servicesisTodayList = [];
var now = null;
var fiveminsAgo = null;

var runningColor = 'rgb(29, 135, 43)';          //Green
var notrunningColor = 'rgb(30, 42, 99)';        //Blue
//var notrunningColor = 'rgb(161, 17, 31)';       //Red
//var notrunningColor = 'rgba(30, 42, 99, 0.6)'   //Light Blue

function onLoad() {
    sessionStorage.removeItem("selectedCell");
    padStartFunction();

    var nowDateTime = new Date();
    now = moment(nowDateTime).add(2, "minutes");
    fiveminsAgo = moment(nowDateTime).subtract(5, "minutes");

    plotEchart();
}

function plotEchart() {
    chartHandler = echarts.init(document.getElementById('main'));
    chartHandler.showLoading();
    dashboardListeners();
    plotCellOverview();
    plotServicesOverview();
    chartHandler.setOption(option);
    cellAjax();
    servicesAjax();
}

function plotCellOverview() {
    option.series.push({
        name: 'Cell Overview',
        type: 'pie',
        radius: ['70%', '55%'],
        center: ['28%', '50%'],
        selectedMode: 'single',
        selectedOffset: 0,
        hoverOffset: -10,
        itemStyle: {
            color: notrunningColor
        },
        labelLine: {
            normal: {
                show: true,
                length: 40,
                length2: 30
            }
        },
        label: {
            normal: {
                show: true,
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
        data: cellsdefaultData
    });
};

function plotServicesOverview() {
    option.series.push({
        name: 'Services Overview',
        type: 'pie',
        radius: ['45%', '35%'],
        center: ['78%', '50%'],
        selectedMode: 'single',
        selectedOffset: 0,
        hoverOffset: -10,
        itemStyle: {
            color: runningColor
        },
        labelLine: {
            normal: {
                show: true,
                length: 40,
                length2: 30
            }
        },
        label: {
            normal: {
                show: true,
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
        data: servicesdefaultData
    });
}

function cellAjax() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetCellData";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            cellsdataArr = $.parseJSON(data);

            for (var i = 1; i < 13; i++) {
                var lastupdated = moment(cellsdataArr[i - 1].lastUpdated);
                var cellisToday = lastupdated.isBetween(fiveminsAgo, now);
                cellisTodayList.push(cellisToday);
            }
            plotAllCells();
            chartHandler.hideLoading();
            chartHandler.setOption(option);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function servicesAjax() {
    var pathname = window.location.pathname;
    var handler = "?handler=GetServiceStatus";
    var actionpath = pathname + handler;
    $.ajax({
        dataType: 'json',
        url: actionpath,
        type: 'POST',
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        success: function (data) {
            servicesdataArr = $.parseJSON(data);

            for (var i = 0; i < servicesdataArr.length; i++) {
                var lastupdated = moment(servicesdataArr[i].ServicesLastUpdated);
                var servicesisToday = lastupdated.isBetween(fiveminsAgo, now);
                servicesisTodayList.push(servicesisToday);
            }

            plotAllServices();
            //chartHandler.setOption(option);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function dashboardListeners() {
    chartHandler.on('click', function (params) {
        if (params.seriesName == "Cell Overview") {
            if (option.series[0].data.length != 1) {
                var cellNo = params.dataIndex + 1;
                sessionStorage.setItem("selectedCell", cellNo);
                option.series[0].radius = ['80%', '0'];
                option.series[0].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
                option.series[0].labelLine = { emphasis: { show: false } };

                option.title.left = '28%';

                var speed = "";
                var torque = "";
                var temp = "";
                var datetime = ["", ""];
                var engNo = "";
                var project = "";
                if (cellsdataArr !== null) {
                    speed = cellsdataArr[params.dataIndex].Speed;
                    torque = cellsdataArr[params.dataIndex].Torque;
                    temp = cellsdataArr[params.dataIndex].cltTemp;
                    engNo = cellsdataArr[params.dataIndex].engNo;
                    project = cellsdataArr[params.dataIndex].Project;
                    datetime = dateCorrector(cellsdataArr[params.dataIndex].lastUpdated.toString());
                }
                option.title.text = "Cell " + cellNo + "\n\nEngine No: " + engNo + "\nProject: " + project + "\n\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\n\nLast Updated:\n" + datetime[1] + "\n" + datetime[0];
                option.title.subtext = "Data Charts";
                option.title.show = true;

                if (option.series[1].data.length == 1) {
                    option.series[1].radius = ['45%', '35%'];
                    option.series[1].labelLine = { emphasis: { show: true } };
                    if (typeof servicesdataArr !== null) {
                        plotAllServices();
                    }
                    else {
                        option.series[1].data = servicesdefaultData;
                    }
                }
            }
            else {
                option.title.show = false;
                
                sessionStorage.removeItem("selectedCell");
                option.series[0].data = [];
                option.series[0].radius = ['70%', '55%'];
                option.series[0].labelLine = { emphasis: { show: true } };
                if (cellsdataArr !== null) {
                    plotAllCells();
                }
                else {
                    option.series[0].data = cellsdefaultData;
                }
            }
        }
        else {
            if (option.series[1].data.length != 1) {
                option.series[1].radius = ['80%', '0'];
                option.series[1].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
                option.series[1].labelLine = { emphasis: { show: false } };

                option.title.left = '78%';
                
                var name = "";
                var lastUpdated = ["", ""];
                var datetime = ["", ""];
                var Errordatetime = ["", ""];
                var message = "";
                var Errormessage = "";
                if (typeof servicesdataArr !== null) {
                    name = servicesdataArr[params.dataIndex].ServicesName;
                    lastUpdated = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastUpdated);
                    datetime = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastMessageTime);
                    Errordatetime = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastErrorTime);
                    message = wrapMessage(servicesdataArr[params.dataIndex].ServicesLastMessage, 4);
                    Errormessage = wrapMessage(servicesdataArr[params.dataIndex].ServicesLastErrorMessage, 4);
                }
                if (message == Errormessage) {
                    option.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")";
                }
                else {
                    option.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")\n\n" + Errormessage + "\n(" + Errordatetime[1] + " " + Errordatetime[0] + ")";
                }
                option.title.subtext = "";
                option.title.show = true;

                if (option.series[0].data.length == 1) {
                    sessionStorage.removeItem("selectedCell");
                    option.series[0].data = [];
                    option.series[0].radius = ['70%', '55%'];
                    option.series[0].labelLine = { emphasis: { show: true } };
                    if (cellsdataArr !== null) {
                        plotAllCells();
                    }
                    else {
                        option.series[0].data = cellsdefaultData;
                    }
                }
            }
            else {
                option.title.show = false;

                option.series[1].radius = ['45%', '35%'];
                option.series[1].labelLine = { emphasis: { show: true } };
                if (typeof servicesdataArr !== null) {
                    plotAllServices();
                }
                else {
                    option.series[1].data = servicesdefaultData;
                }
            }
        }
        chartHandler.setOption(option);
    });
}

function plotAllCells() {
    option.series[0].data = [];
    option.series[0].radius = ['70%', '55%'];
    for (var i = 1; i < 13; i++) {
        var speed = cellsdataArr[i - 1].Speed;
        var torque = cellsdataArr[i - 1].Torque;
        var temp = cellsdataArr[i - 1].cltTemp;
        option.series[0].data.push({ labelLine: { show: true }, value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C" });
        option.series[0].data[i - 1].itemStyle = cellisTodayList[i - 1] ? { color: runningColor } : { color: notrunningColor };
    }
}

function plotAllServices() {
    option.series[1].data = [];
    for (var i = 0; i < servicesdataArr.length; i++) {
        var servicename = servicesdataArr[i].ServicesName;
        var lastupdated = dateCorrector(servicesdataArr[i].ServicesLastUpdated);
        option.series[1].data.push({ labelLine: { show: true }, value: 1, name: servicename + "\nLast Checked:\n" + lastupdated[1] + " " + lastupdated[0] });
        option.series[1].data[i].itemStyle = servicesisTodayList[i] ? { color: runningColor } : { color: notrunningColor };
    }
}