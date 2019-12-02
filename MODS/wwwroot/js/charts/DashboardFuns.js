
var dataArr;
var option;
var isNowList = [];
function ajaxchartplot() {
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
    var handler = "?handler=GetData";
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
                var today = new Date();
                var dd = String(today.getDate()).padStart(2, '0');
                var mm = String(today.getMonth() + 1).padStart(2, '0');
                var yyyy = today.getFullYear();
                today = yyyy + '-' + mm + '-' + dd;
                var isNow = datetime[0] == today ? true : false;
                isNowList.push(isNow);
                option.series[0].data[i - 1].itemStyle = isNow ? { color: 'rgb(30, 42, 99)' } : { color: 'rgba(30, 42, 99, 0.6)' };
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
            var datetime = (typeof dataArr === "undefined") ? ["", ""] : dataArr[0][params.dataIndex].Time.toString().split('T');
            var engNo = (typeof dataArr === "undefined") ? "" : dataArr[3][params.dataIndex][0];
            var project = (typeof dataArr === "undefined") ? "" : dataArr[3][params.dataIndex][1];
            option.title.text = "Cell " + cellNo + "\n\nEngine No: " + engNo + "\nProject: " + project + "\n\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " \xB0C\n\nLast Updated:\n" + datetime[1] + "\n" + datetime[0];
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
                    option.series[0].data.push({ value: 1, name: "Cell " + i + "\nSpeed: " + speed + " rpm\nTorque: " + torque + " Nm\nCoolant Temp: " + temp + " degrees C\nLast Updated: " + datetime[1] + " " + datetime[0] });
                    option.series[0].data[i - 1].itemStyle = isNowList[i - 1] ? { color: 'rgb(30, 42, 99)' } : { color: 'rgba(30, 42, 99, 0.6)' };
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