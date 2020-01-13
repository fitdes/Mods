// AJAX call to BuildSimpleTable
function GetTableData(tableName, tableId, clickFun, callBack) {
    // Callback to be set to 'FilterTableFun' and is used when a filter section is required.
    if (tableName) {
        var pathname = window.location.pathname;
        var handler = "?handler=GetTable";
        var actionpath = pathname + handler;
        //var tableId = 'viewTable';
        $.ajax({
            dataType: 'json',
            cache: false,
            url: actionpath,
            type: 'POST',
            headers: { "RequestVerificationToken": $('input:hidden[name="__RequestVerificationToken"]').val() },
            data: {
                tableName: tableName
            },
            success: function (retData) {
                BuildBasicTable(retData, tableId, clickFun, callBack);
            },
            error: function () {
                alert("Table build failed");
            }
        });
    }

};