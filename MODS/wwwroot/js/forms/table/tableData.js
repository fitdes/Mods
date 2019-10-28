// stores data from table in a JSON object
// this can be queried, sorted etc. without another call to the database
function storeData(dataFeed) {
    var obj = JSON.parse(dataFeed);
    var table = obj + 1;
}

// AJAX call to BuildSimpleTable
function GetTableData(tableName) {
    
    var pathname = window.location.pathname;
    var handler = "?handler=GetTable";
    var actionpath = pathname + handler;
    var elementId = 'viewTable';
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
            JsonToHtmlTable(retData, elementId);

            //showTable(retData);
            //generateSortFilter("view", false);
        },

        error: function () {
            alert("Table build failed");
        }
    });
};