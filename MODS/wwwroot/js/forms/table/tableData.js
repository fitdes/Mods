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
    var tableId = 'viewTable';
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
            JsonToHtmlTable(retData, tableId);
            // Combining table functions
            //AddSearch(tableId);
            //AddClickHandlers(tableId);
            AllTableFuns(plotResData);
            
           // FilterOptions(tableId);

        },
        error: function () {
            alert("Table build failed");
        }
    });
};

// To do:
// Add class to header to add arrow depending on sort direction
// Use header character converter in appropriate place
//// Functions:
// Takes json from Sql simple query and parses into table html
// Adds on click handles to rows
function JsonToHtmlTable(json, elementId) {
    // Set element
    var tabEl = document.getElementById(elementId);
    // Clear current contents
    tabEl.innerHTML = '';
    // https://www.geeksforgeeks.org/how-to-convert-json-data-to-a-html-table-using-javascript-jquery/
    // Get column names
    var cols = JsonHeaders(json, tabEl);
    // Parsing the JSON table content
    for (var i = 0; i < json.length; i++) {
        var row = $('<tr/>');
        for (var colIndex = 0; colIndex < cols.length; colIndex++) {
            var val = json[i][cols[colIndex]];
            if (val == null) val = '';
            row.append($('<td/>').html(val));
        }
        // Add row to table
        $(tabEl).append(row);
    }
    $(tabEl).append("</tbody>");
}

function JsonHeaders(json, elementId) {
    var columns = [];
    var header = $('<tr/>');
    for (var i = 0; i < json.length; i++) {
        var row = json[i];
        for (var k in row) {
            if ($.inArray(k, columns) == -1) {
                columns.push(k);
                // Creating the header
                header.append($('<th/>').html(k));
            }
        }
    }
    $(elementId).append(header);
    return columns;
}

function ReplaceHeaderCharacters(header) { // from LINQStringBuilder.cs
    if (header !== null) {
        header = header.replace(/_/g, ' ');
        header = header.replace(/oBRK/g, '(');
        header = header.replace(/cBRK/g, ')');
        header = header.replace(/PCT/g, '%');
        header = header.replace(/QST/g, '?');
        return header;
    }
}
