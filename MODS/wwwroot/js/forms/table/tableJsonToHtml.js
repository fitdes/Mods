// Takes json from Sql simple query and parses into table html
// Adds on click handles to rows
// Replaces 'safe' characters in headers to normal

function JsonToHtmlTable(json, elementId) {
    // Set element
    var tabEl = document.getElementById(elementId);

    // Clear current contents
    tabEl.innerHTML = '';

    // https://www.geeksforgeeks.org/how-to-convert-json-data-to-a-html-table-using-javascript-jquery/
    // Get column names
    var cols = Headers(json, tabEl);

    // Parsing the JSON data
    for (var i = 0; i < json.length; i++) {
        var row = $('<tr/>');
        for (var colIndex = 0; colIndex < cols.length; colIndex++) {
            var val = json[i][cols[colIndex]];

            if (val == null) val = "";
            row.append($('<td/>').html(val));
        }
        // Add row to table
        $(tabEl).append(row);
    }
    AddClickHandlers(tabEl);
}

// To do: inject header normalisation code somewhere suitable
// Add function to plot clicked row
// Add function to sort by clicked header
//////if (rows[j].HeaderName != null) { // from LINQStringBuilder
//////    columns[i] = rows[j].HeaderName
//////    .Replace("_", " ")
//////    .Replace("oBRK", "(")
//////    .Replace("cBRK", ")")
//////    .Replace("PCT", "%")
//////    .Replace("QST", "?");
//////}

function Headers(json, elementId) {
    var columns = [];
    var header = $('<tr/>');

    for (var i = 0; i < json.length; i++) {
        var row = json[i];

        for (var k in row) {            
            if ($.inArray(k, columns) == -1) {
                // k = ReplaceHeaderCharacters(k);
                columns.push(k);
                // Creating the header
                header.append($('<th/>').html(k));
            }
        }
    }
    $(elementId).append(header);
    return columns;
}

function ReplaceHeaderCharacters(header) {
    if (header !== null) {
        header = header.replace(/_/g, ' ');
        header = header.replace(/oBRK/g, '(');
        header = header.replace(/cBRK/g, ')');
        header = header.replace(/PCT/g, '%');
        header = header.replace(/QST/g, '?');
        return header;
    }
}

function AddClickHandlers(tabEl) {
    var rows = tabEl.rows;
    var headCells = rows[0].getElementsByTagName('th');
    for (var i = 0; i < headCells.length; i++) {
        headCells[i].onclick = function () {
            return function () {
                var id = this.innerHTML;
                alert("id:" + id);
            };
        }(headCells[i]);
    }
    for (i = 1; i < rows.length; i++) {
        rows[i].onclick = function(){ return function(){
            var id = this.cells[0].innerHTML;
            alert("id:" + id);
        };
        }(rows[i]);
    }
}