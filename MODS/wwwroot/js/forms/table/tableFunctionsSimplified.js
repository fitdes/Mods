// Various features to allow interaction with html tables

// - Click headers to sort column
// - Generate sort fields - WIP 18/11/19
// - Call function on row click
// - Determine if column contains decimals/integers or any strings (sorting using range / selector)
// - Determine if value is decimal/integer or string

// Store variables to recall sort order here:
var colSortOrder;

// Header and Row click handlers
// rowClickFun used to define row-click action
function AddClickHandlers(elementId) {
    // Set element
    var tabEl = document.getElementById(elementId);
    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');

    // test - create window object to retrieve later
    //testobj = "this is a string";
    //window.tableTest = new Object();
    //window.tableTest[elementId] = testobj;

    window.tableSort = new Object();


    for (var i = 0; i < headCells.length; i++) {
        // Add filter fields from header names
        //// Determine contents of column (filter by absolute value (decimal or string) or range/greatThan/lessThan (decimal)
        
        //// Generate interface to select and cumulatively filter

        headCells[i].onclick = function () {
            return function () {
                
                var col = this.cellIndex;
                
                TableSort(tabEl, col);
            };
        }(headCells[i]);
    }
    // Row click handler (plotData)
    for (i = 1; i < rows.length; i++) {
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
                // Clear buttons
                var engSelEl = document.getElementById("engSelect");
                $(engSelEl).empty();
                // Post waiting message
                var engMesEl = document.getElementById("engMessage");
                $(engMesEl).empty();
                $(engMesEl).append("Please wait...");
                plotData(id);
            };
        }(rows[i]);
    }
}

function windowDataTest(elementId){
    var testEl = document.getElementById('jsTest');
    //testEl.innerHTML = window.tableTest[elementId];
}

// Provides a function to sort the table by column selected
// based off: https://www.w3schools.com/howto/tryit.asp?filename=tryhow_js_sort_table
function TableSort(tabEl, col) {
    var table, rows, switching, i, x, y, shouldSwitch;
    var table = tabEl;
    switching = true;
    // Loop until no switching required
    while (switching) {
        switching = false;
        rows = table.rows;
        for (var i = 1; i < (rows.length - 1) ; i++) {
            shouldSwitch = false;
            x = rows[i].getElementsByTagName("TD")[col];
            y = rows[i + 1].getElementsByTagName("TD")[col];
            // Determine sort order
            var xInner = x.innerHTML;
            var yInner = y.innerHTML;
            if (colSortOrder === col) {
                if (CustomSort(xInner, yInner)) {
                    shouldSwitch = true;
                    break;
                }
            }
            else {
                if (CustomSort(yInner, xInner)) {
                    shouldSwitch = true;
                    break;
                }
            }
        }
        if (shouldSwitch) {
            rows[i].parentNode.insertBefore(rows[i + 1], rows[i]);
            switching = true;
        }
    }
    // Set sort order for subsequent click
    colSortOrder = (colSortOrder === col) ? -1 : col;
}

// Determines order of strings and numbers
function CustomSort(a, b) {
    if (isDecimal(a) && isDecimal(b)) {
        if ((a - b) > 0) {
            return true;
        }
    }
    else {
        if (a.toLowerCase() > b.toLowerCase()) {
            return true;
        }
    }
}

// Efficient method to find if object is an integer or decimal -- https://stackoverflow.com/questions/18082/validate-decimal-numbers-in-javascript-isnumeric
function isDecimal(obj) {
    if (obj == "") {
        return false;
    }
    var realStringObj = obj && obj.toString();
    obj = obj.replace(/,/,"."); // Replaces all commas with decimal places if present
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
}