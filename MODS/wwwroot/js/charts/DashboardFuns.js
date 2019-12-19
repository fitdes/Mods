var option = {
    tooltip: {
        show: true,
        trigger: 'item',
        formatter: '{a}'
    },
    title: {
        show: false,
        text: "",
        left: '50%',
        top: '20%',
        textAlign: 'center',
        textStyle: { color: '#000000' }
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
    { value: 1, name: 'Oil Sample Data Handler' }
];

var chartHandler = null;
var cellsdataArr = null;
var servicesdataArr = null;
var isNowList = [];

function onLoad() {
    sessionStorage.removeItem("selectedCell");
    padStartFunction();
    plotEchart();
}

function plotEchart() {
    chartHandler = echarts.init(document.getElementById('main'));
    dashboardlisteners();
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
        tooltip: {
            position: ['28%', '50%']
        },
        itemStyle: {
            color: 'rgba(30, 42, 99, 0.6)'
        },
        labelLine: {
            normal: {
                length: 40,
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
        tooltip: {
            position: ['78%', '50%']
        },
        itemStyle: {
            color: 'rgb(30, 42, 99)'
        },
        labelLine: {
            normal: {
                length: 40,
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

            var today = new Date();
            var dd = String(today.getDate()).padStart(2, '0');
            var mm = String(today.getMonth() + 1).padStart(2, '0');
            var yyyy = today.getFullYear();
            today = yyyy + '-' + mm + '-' + dd;
            for (var i = 1; i < 13; i++) {
                var isNow = cellsdataArr[i - 1].lastUpdated.toString().split('T')[0] == today ? true : false;
                isNowList.push(isNow);
            }
            plotAllCells();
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
            plotAllServices();
            chartHandler.setOption(option);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function dashboardlisteners() {
    chartHandler.on('click', function (params) {
        if (params.seriesName == "Cell Overview") {
            if (option.series[0].data.length != 1) {
                var cellNo = params.dataIndex + 1;
                sessionStorage.setItem("selectedCell", cellNo);
                option.series[0].radius = ['80%', '0'];
                option.series[0].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
                option.series[0].labelLine = { emphasis: { show: false } };
                //option.title.left = '50%';
                //option.title.top = '20%';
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
            } else {
                sessionStorage.removeItem("selectedCell");
                option.series[0].data = [];
                //option.series[0].center = ['50%', '50%'];
                option.series[0].radius = ['70%', '55%'];
                option.title = { text: "CELL\nOVERVIEW", left: '50%', top: '45%' };
                option.series[0].labelLine = { emphasis: { show: true } };
                option.title.subtext = "";
                if (cellsdataArr !== null) {
                    plotAllCells();
                } else {
                    option.series[0].data = cellsdefaultData;
                }
            }
        } else {
            if (option.series[1].data.length != 1) {
                option.series[1].radius = ['80%', '0'];
                option.series[1].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
                option.series[1].labelLine = { emphasis: { show: false } };
                //option.title.top = '30%';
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
                    //option.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")";
                } else {
                    //option.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")\n\n" + Errormessage + "\n(" + Errordatetime[1] + " " + Errordatetime[0] + ")";
                }

            }
            else {
                //option.title = { text: "SERVICES\nOVERVIEW", left: '50%', top: '45%' };
                option.series[1].radius = ['45%', '35%'];
                option.series[1].labelLine = { emphasis: { show: true } };
                if (typeof servicesdataArr !== null) {
                    plotAllServices();
                } else {
                    option.series[1].data = servicesdefaultData;
                }
            }
        }
        chartHandler.setOption(option);
    });
}

function plotCells() {
    //var chartHandler = echarts.init(document.getElementById('CellOverviewDiv'));
    //var chartHandler = echarts.init(document.getElementById('main'));

    option.series.push({
        name: 'CellOverview',
        type: 'pie',
        radius: ['70%', '55%'],
        center: ['25%', '50%'],
        selectedMode: 'single',
        selectedOffset: 0,
        hoverOffset: -10,
        itemStyle: {
            color: 'rgba(30, 42, 99, 0.6)'
        },
        labelLine: {
            normal: {
                length: 40,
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
        data: cellsdefaultdata
    });

    //optionOverview.series[0].data = cellsdefaultdata;
    //optionOverview.series[0].center = ['25%', '50%'];
    //optionOverview.title.text = "TEST CORRIDOR\nOVERVIEW";
    //optionOverview.title.subtext = "Data Charts";
    //optionOverview.title.sublink = "/Services/Charting/Dash";
    //optionOverview.title.subtarget = 'self';
    chartHandler.setOption(option);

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

            var today = new Date();
            var dd = String(today.getDate()).padStart(2, '0');
            var mm = String(today.getMonth() + 1).padStart(2, '0');
            var yyyy = today.getFullYear();
            today = yyyy + '-' + mm + '-' + dd;
            for (var i = 1; i < 13; i++) {
                var isNow = cellsdataArr[i - 1].lastUpdated.toString().split('T')[0] == today ? true : false;
                isNowList.push(isNow);
            }
            optionOverview = plotAllCells(optionOverview, cellsdataArr);
            chartHandler.setOption(optionOverview);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    chartHandler.on('click', function (params) {
        if (optionOverview.series[0].data.length != 1) {
            var cellNo = params.dataIndex + 1;
            sessionStorage.setItem("selectedCell", cellNo);
            optionOverview.series[0].radius = ['80%', '0'];
            optionOverview.series[0].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
            optionOverview.series[0].labelLine = { emphasis: { show: false } };
            optionOverview.title.left = '50%';
            optionOverview.title.top = '20%';
            var speed = "";
            var torque = "";
            var temp = "";
            var datetime = ["", ""];
            var engNo = "";
            var project = "";
            //if (typeof cellsdataArr !== "undefined") {
            if (cellsdataArr !== null) {
                speed = cellsdataArr[params.dataIndex].Speed;
                torque = cellsdataArr[params.dataIndex].Torque;
                temp = cellsdataArr[params.dataIndex].cltTemp;
                engNo = cellsdataArr[params.dataIndex].engNo;
                project = cellsdataArr[params.dataIndex].Project;
                datetime = dateCorrector(cellsdataArr[params.dataIndex].lastUpdated.toString());
            }
            optionOverview.title.text = "Cell " + cellNo + "\n\nEngine No: " + engNo + "\nProject: " + project + "\n\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\n\nLast Updated:\n" + datetime[1] + "\n" + datetime[0];
        } else {
            sessionStorage.removeItem("selectedCell");
            optionOverview.series[0].data = [];
            //optionOverview.series[0].center = ['50%', '50%'];
            optionOverview.series[0].radius = ['70%', '55%'];
            //optionOverview.title = { text: "CELL\nOVERVIEW", left: '50%', top: '45%' };
            optionOverview.series[0].labelLine = { emphasis: { show: true } };
            //optionOverview.title.subtext = "";
            if (cellsdataArr !== null) {
                plotAllCells();
            } else {
                optionOverview.series[0].data = cellsdefaultData;
            }
        }
        chartHandler.setOption(optionOverview);
    });
}

function plotAllCells() {
    option.series[0].data = [];
    option.series[0].radius = ['70%', '55%'];
    //option.title = { text: "TEST CORRIDOR\nOVERVIEW", left: '50%', top: '45%' };
    for (var i = 1; i < 13; i++) {
        var speed = cellsdataArr[i - 1].Speed;
        var torque = cellsdataArr[i - 1].Torque;
        var temp = cellsdataArr[i - 1].cltTemp;
        option.series[0].data.push({ labelLine: { show: true }, value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C"});
        option.series[0].data[i - 1].itemStyle = isNowList[i - 1] ? { color: 'rgb(30, 42, 99)' } : { color: 'rgba(30, 42, 99, 0.6)' };
    }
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
            plotServiceChart(dataArr);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });
}

function plotServices() {
    //var chartHandler = echarts.init(document.getElementById('ServicesDiv'));

    optionOverview.series[1].data = servicesdefaultdata;
    optionOverview.title.text = "SERVICES\nOVERVIEW";
    optionOverview.series[1].radius = ['45%', '35%'];
    optionOverview.series[1].center = ['75%', '50%'];
    optionOverview.series[1].itemStyle.color = 'rgb(30, 42, 99)';
    chartHandler.setOption(optionOverview);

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
            optionOverview = plotAllServices(optionOverview, servicesdataArr);
            chartHandler.setOption(optionOverview);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    qchartHandler.on('click', function (params) {
        if (optionOverview.series[1].data.length != 1) {
            optionOverview.series[1].radius = ['70%', '0'];
            optionOverview.series[1].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
            optionOverview.series[1].labelLine = { emphasis: { show: false } };
            optionOverview.title.top = '30%';
            var name = "";
            var lastUpdated = ["", ""];
            var datetime = ["", ""];
            var Errordatetime = ["", ""];
            var message = "";
            var Errormessage = "";
            if (typeof servicesdataArr !== "undefined") {
                name = servicesdataArr[params.dataIndex].ServicesName;
                lastUpdated = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastUpdated);
                datetime = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastMessageTime);
                Errordatetime = dateCorrector(servicesdataArr[params.dataIndex].ServicesLastErrorTime);
                message = wrapMessage(servicesdataArr[params.dataIndex].ServicesLastMessage, 4);
                Errormessage = wrapMessage(servicesdataArr[params.dataIndex].ServicesLastErrorMessage, 4);
            }
            if (message == Errormessage) {
                optionOverview.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")";
            } else {
                optionOverview.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")\n\n" + Errormessage + "\n(" + Errordatetime[1] + " " + Errordatetime[0] + ")";
            }
            
        }
        else {
            optionOverview.title = { text: "SERVICES\nOVERVIEW", left: '50%', top: '45%' };
            optionOverview.series[1].radius = ['45%', '35%'];
            optionOverview.series[1].labelLine = { emphasis: { show: true } };
            if (typeof servicesdataArr !== "undefined") {
                optionOverview = plotAllServices(optionOverview, servicesdataArr);
            } else {
                optionOverview.series[0].data = servicesdefaultData;
            }
        }
        chartHandler.setOption(optionOverview);
    });
}

function plotAllServices() {
    option.series[1].data = [];
    for (var i = 0; i < servicesdataArr.length; i++) {
        var servicename = servicesdataArr[i].ServicesName;
        var lastupdated = dateCorrector(servicesdataArr[i].ServicesLastUpdated);
        option.series[1].data.push({ labelLine: { show: true }, value: 1, name: servicename + "\nLast Checked:\n" + lastupdated[1] + " " + lastupdated[0] });
    }
}

function wrapMessage(str, NumWords) {
    var newStr = "";
    var arr = str.split(' ');
    for (var i = 0; i < arr.length; i++) {
        if (((i + 1) % (NumWords + 1)) == 0) {
            newStr = newStr.concat('\n')
        }
        newStr = newStr.concat(arr[i], ' ');
    }
    return newStr;
}

function padStartFunction() {               //Because padStart not natively available in IE
    if (!String.prototype.padStart) {
        String.prototype.padStart = function padStart(targetLength, padString) {
            targetLength = targetLength >> 0; //truncate if number, or convert non-number to 0;
            padString = String(padString !== undefined ? padString : ' ');
            if (this.length >= targetLength) {
                return String(this);
            } else {
                targetLength = targetLength - this.length;
                if (targetLength > padString.length) {
                    padString += padString.repeat(targetLength / padString.length); //append to original to ensure we are longer than needed
                }
                return padString.slice(0, targetLength) + String(this);
            }
        };
    }
}