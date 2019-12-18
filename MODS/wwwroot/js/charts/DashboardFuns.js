
var isNowList = [];

var option = {
    tooltip: {
        show: false,
        trigger: 'item',
        formatter: ""
    },
    title: {
        show: true,
        text: "",
        left: '50%',
        top: '45%',
        textAlign: 'center',
        textStyle: { color: '#000000' }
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
            data: []
        }
    ]
};

var optionOverview = option;
var optionServices = option;

cellsdefaultdata = [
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
servicesdefaultdata = [
    { value: 1, name: 'Live Data Data Handler' },
    { value: 1, name: 'Oil Sample Data Handler' }
];

var cellsdataArr = null;
var servicesdataArr = null;

function onLoad() {
    sessionStorage.removeItem("selectedCell");
}

function plotCellOverview() {
    var cellOverviewHandler = echarts.init(document.getElementById('CellOverviewDiv'));
    
    optionOverview.series[0].data = cellsdefaultdata;
    optionOverview.title.text = "TEST CORRIDOR\nOVERVIEW";
    optionOverview.title.subtext = "Data Charts";
    optionOverview.title.sublink = "/Services/Charting/Dash";
    optionOverview.title.subtarget = 'self';
    cellOverviewHandler.setOption(optionOverview);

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
            cellOverviewHandler.setOption(optionOverview);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    cellOverviewHandler.on('click', function (params) {
        if (optionOverview.series[0].data.length != 1) {
            var cellNo = params.dataIndex + 1;
            sessionStorage.setItem("selectedCell", cellNo);
            optionOverview.series[0].center = ['50%', '50%'];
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
            optionOverview.series[0].center = ['50%', '50%'];
            optionOverview.series[0].radius = ['70%', '55%'];
            optionOverview.title = { text: "CELL\nOVERVIEW", left: '50%', top: '45%' };
            optionOverview.series[0].labelLine = { emphasis: { show: true } };
            optionOverview.title.subtext = "";
            if (cellsdataArr !== null) {
                optionOverview = plotAllCells(optionOverview, cellsdataArr);
            } else {
                optionOverview.series[0].data = cellsdefaultData;
            }
        }
        cellOverviewHandler.setOption(optionOverview);
    });
}

function plotAllCells(optionOverview, dataArr) {
    optionOverview.series[0].data = [];
    optionOverview.series[0].radius = ['70%', '55%'];
    optionOverview.series[0].center = ['50%', '50%'];
    optionOverview.title = { text: "TEST CORRIDOR\nOVERVIEW", left: '50%', top: '45%' };
    for (var i = 1; i < 13; i++) {
        var speed = dataArr[i - 1].Speed;
        var torque = dataArr[i - 1].Torque;
        var temp = dataArr[i - 1].cltTemp;
        optionOverview.series[0].data.push({ labelLine: { show: true }, value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C"});
        optionOverview.series[0].data[i - 1].itemStyle = isNowList[i - 1] ? { color: 'rgb(30, 42, 99)' } : { color: 'rgba(30, 42, 99, 0.6)' };
    }
    return optionOverview;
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
    var ServicesHandler = echarts.init(document.getElementById('ServicesDiv'));

    optionServices.series[0].data = servicesdefaultdata;
    optionServices.title.text = "SERVICES\nOVERVIEW";
    optionServices.series[0].radius = ['45%', '35%'];
    //optionServices.series[0].label.rotate = 90;
    optionServices.series[0].itemStyle.color = 'rgb(30, 42, 99)';
    ServicesHandler.setOption(optionServices);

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
            optionServices = plotAllServices(optionServices, servicesdataArr);
            ServicesHandler.setOption(optionServices);
        },
        error: function () {
            alert("AJAX Request Failed");
        }
    });

    ServicesHandler.on('click', function (params) {
        if (optionServices.series[0].data.length != 1) {
            optionServices.series[0].radius = ['70%', '0'];
            optionServices.series[0].data = [{ value: 1, itemStyle: { color: params.color }, labelLine: { show: false } }];
            optionServices.series[0].labelLine = { emphasis: { show: false } };
            optionServices.title.top = '30%';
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
                optionServices.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")";
            } else {
                optionServices.title.text = name + "\n\n" + message + "\n(" + datetime[1] + " " + datetime[0] + ")\n\n" + Errormessage + "\n(" + Errordatetime[1] + " " + Errordatetime[0] + ")";
            }
            
        }
        else {
            optionServices.title = { text: "SERVICES\nOVERVIEW", left: '50%', top: '45%' };
            optionServices.series[0].radius = ['45%', '35%'];
            optionServices.series[0].labelLine = { emphasis: { show: true } };
            if (typeof servicesdataArr !== "undefined") {
                optionServices = plotAllServices(optionServices, servicesdataArr);
            } else {
                optionOverview.series[0].data = servicesdefaultData;
            }
        }
        ServicesHandler.setOption(optionServices);
    });
}

function plotAllServices(optionServices, servicesdataArr) {
    optionServices.series[0].data = [];
    for (var i = 0; i < servicesdataArr.length; i++) {
        var servicename = servicesdataArr[i].ServicesName;
        var lastupdated = dateCorrector(servicesdataArr[i].ServicesLastUpdated);
        optionServices.series[0].data.push({ labelLine: { show: true }, value: 1, name: servicename + "\nLast Checked:\n" + lastupdated[1] + " " + lastupdated[0] });
    }
    return optionServices;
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