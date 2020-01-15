// AJAX call to BuildSimpleTable
//function GetTableData(tableName, tableId, clickFun, callBack) {
//    // Callback to be set to 'FilterTableFun' and is used when a filter section is required.
//    if (tableName) {
//        var pathname = window.location.pathname;
//        var handler = "?handler=GetTable";
//        var actionpath = pathname + handler;
//        //var tableId = 'viewTable';
//        $.ajax({
//            dataType: 'json',
//            cache: false,
//            url: actionpath,
//            type: 'POST',
//            headers: { "RequestVerificationToken": $('input:hidden[name="__RequestVerificationToken"]').val() },
//            data: {
//                tableName: tableName
//            },
//            success: function (retData) {
//                BuildBasicTable(retData, tableId, clickFun, callBack);
//            },
//            error: function () {
//                alert("Table build failed");
//            }
//        });
//    }
//};

// AJAX call to BuildSimpleTable
function GetTableDataJson(params, callBack) {
    tableName = params.sql_table;
    engId = params.engine_id;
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
                tableName: params.sql_table,
                engId: params.engine_id
            },
            success: function (retData) {
                params.data = retData;
                BuildBasicTableJson(params);
                //BuildBasicTable(retData, tableId, clickFun, callBack);
            },
            error: function () {
                alert("Table build failed");
            }
        });
    }
    if (callBack) { callBack(); }
};