// AJAX call to BuildSimpleTable
function GetTableDataJson(params, callBack) {
    tableName = params.sql_table;
    if (typeof params.engine_id === "undefined" || params.engine_id === "") {
        params.engine_id = 0;
    }
    // Callback to be set to 'FilterTableFun' and is used when a filter section is required.
    if (tableName) {
        var pathname = window.location.pathname;
        var handler = "?handler=GetTable";
        var actionpath = pathname + handler;
        //var actionpath = "/Services/Tables/Table?handler=GetTable"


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
            },
            error: function (xhr, ajaxOptions, thrownError) {
                alert(xhr.status);
                alert(thrownError);
                alert("Table build failed");
            }
        });
    }
    if (callBack) { callBack(); }
};