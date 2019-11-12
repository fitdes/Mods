// Takes json from Sql simple query and parses into table html
// Adds on click handles to rows

// To do:
// Add function to plot clicked row
// Add function to sort by clicked header
// Use header character converter in appropriate place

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

            if (val == null) val = '';
            row.append($('<td/>').html(val));
        }
        // Add row to table
        $(tabEl).append(row);
    }
    AddClickHandlers(tabEl);
}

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

function AddClickHandlers(tabEl) {
    var rows = tabEl.rows;
    // Header sort click handler
    var headCells = rows[0].getElementsByTagName('th');
    for (var i = 0; i < headCells.length; i++) {
        headCells[i].onclick = function () {
            return function () {
                var id = this.innerHTML;
                alert('Header:' + id);
            };
        }(headCells[i]);
    }
    // Row plot click handler
    for (i = 1; i < rows.length; i++) {
        //rows[i].style.backgroundColor = "";
        //rows[i].classList.remove('selected');
        rows[i].onclick = function () {
            return function () {

            var rowsNotSelected = tabEl.getElementsByTagName('tr');
            for (var row = 0; row < rowsNotSelected.length; row++) {
                rowsNotSelected[row].style.backgroundColor = "";
                rowsNotSelected[row].classList.remove('selected');
            }

            this.style.backgroundColor = "lightblue";
            this.className += " selected";

            var id = this.cells[0].innerHTML;

                // Post waiting message
            var engMesEl = document.getElementById("engMessage");
            $(engMesEl).empty();
            $(engMesEl).append("Please wait...");


            
            plotData(id);
        };
        }(rows[i]);
    }
}