/** AJAX call to BuildSimpleTable
 * @callback callBack requestCallback
 * @param {params} table get info
 */
function GetTableDataJson(params, callBack) {
    tableName = params.sqlTable;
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
                tableName: params.sqlTable,
                engId: params.engineId,
                days: params.days
            },
            success: function (retData) {
                params.data = retData;
                TableInit(params);
                if (params.successFun) { params.successFun(); }
            },
            error: function () {
                alert("Table build failed");
            }
        });
    }
};