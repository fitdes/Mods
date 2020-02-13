

// Common Ajax call

// type: 'POST'
// url: actionpath
// data: {}
// ContentType: "application/Json;Charset=utf-8"
// dataType: 'HTML', 'JSON'

// headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },

// success: function (retData) {
// appendChart(retData, section);
// }

//error: function () {
//    alert("AJAX request failed. Contact support");
//}

//http://www.search-this.com/2010/04/26/asp-net-linq-jquery-json-ajax-oh-my/

function CommonAjax(ajaxType, ajaxUrl, ajaxData, ajaxDataType, ajaxSuccessFun, ajaxSuccessFunArgs, ajaxErrorMessage) {
    if (typeof ajaxErrorMessage === 'undefined' || ajaxErrorMessage === null) {
        ajaxErrorMessage = "AJAX request failed. Contact support";
    }
    if (typeof ajaxSuccessFunArgs === 'undefined' || ajaxSuccessFunArgs === null) {
        ajaxSuccessFunArgs = [];
    }
    $.ajax({
        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
        type: ajaxType,
        url: ajaxUrl,
        data: ajaxData,
        ContentType: "application/Json;Charset=utf-8",
        dataType: ajaxDataType,
        success: function (msg) {
            if (msg != null) {
                ajaxSuccessFun(msg);
            }
            func(ajaxSuccessFun(ajaxSuccessFunArgs, msg));
        },
        error: function (xhr, status, error) {
            // Boil the ASP.NET AJAX error down to JSON.
            var err = eval("(" + xhr.responseText + ")");
            // Display the specific error raised by the server
            alert(err.Message);
            // Display custom error
            alert(ajaxErrorMessage);
        }
    })
};

function genericAjaxFunction() {

}

function SendAjax(urlMethod, jsonData, returnFunction) {


    $.ajax({
        type: "POST",
        contentType: "application/json; charset=utf-8",
        url: urlMethod,
        data: jsonData,
        dataType: "json",
        success: function (msg) {
            // Do something interesting here.
            if (msg != null) {
                returnFunction(msg);
            }
        },
        error: function (xhr, status, error) {
            // Boil the ASP.NET AJAX error down to JSON.
            var err = eval("(" + xhr.responseText + ")");

            // Display the specific error raised by the server
            alert(err.Message);
        }
    });
}

function ConditionalDropDown() {
    // inputs:
    // selected option
    // required cross-linked tables
    // destination element ID
    // 

    //ajax call vars
    var pathname = window.location.pathname;
    var handler = "?handler=AJAX";
    var actionpath = pathname + handler;


};