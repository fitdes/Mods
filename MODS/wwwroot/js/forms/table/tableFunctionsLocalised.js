// Various features to allow interaction with html tables

// - Click headers to sort column
// - Generate sort fields - WIP 18/11/19
// - Call function on row click
// - Determine if column contains decimals/integers or any strings (sorting using range / selector)
// - Determine if value is decimal/integer or string

// Store variables to recall sort order here:
var colSortOrder;
// Prevents double-loading (of search box)
var hasLoaded = false;

// Header and Row click handlers
// rowClickFun used to define row-click action
function AddClickHandlers(elementId) {
    // Set element
    var tabEl = document.getElementById(elementId);
    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');
    
    // Holds table sort info
    window.tableSort = new Object();
    for (var i = 0; i < headCells.length; i++) {
        // Simple sort function
        headCells[i].onclick = function () {
            return function () {
                var col = this.cellIndex;
               TableSort(tabEl, col);
            };
        }(headCells[i]);
        // Add filter fields from header names
        var colHead = headCells[i].innerHTML;        
        var colIsDec = true;
        // Checks if anything in column isn't a decimal (filter by absolute value (decimal or string) or range/greatThan/lessThan (decimal))
        for (r = 1; r < rows.length; r++) {
            var cellVal = rows[r].cells[i].innerHTML;
            if (!isDecimal(rows[r].cells[i].innerHTML)) {
                colIsDec = false;
                break;
            }            
        }
        // Stores indicator for filter function type
        window.tableSort[i] = colIsDec;
    }
    // Row click handler with plotData action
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

// Provides a function to sort the table by column selected based off: https://www.w3schools.com/howto/tryit.asp?filename=tryhow_js_sort_table
function TableSort(tabEl, col) {
    if (tabEl != undefined) {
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
    };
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
    if (obj == "" || typeof obj === 'undefined') {
        return false;
    }
    var realStringObj = obj && obj.toString();
    obj = obj.replace(/,/, "."); // Replaces all commas with decimal places if present
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
}

// Filter entire table on text box entry
function AddSearch(elementId) {
    // Only load on page load
    if (hasLoaded === false) {
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#searchAll").on("keyup", function () {
                var value = $(this).val().toLowerCase();
                //$("#" + elementId + " tr").filter(function () {
                $("#" + elementId + " tr").not(":first").filter(function () {
                    $(this).toggle($(this).text().toLowerCase().indexOf(value) > -1)
                });
            });
        });
        // Common search box html
        var filterTableHtml = "<input onSubmit='return false;' class='formInput fullWidth search' id='searchAll' type='text' placeholder='Search all...'><br>";
        // Add html to search section
        $("#filterTable").append(filterTableHtml);
    }
    hasLoaded = true;
}

// Generates search inputs
// Uses element with ID chanSelect to populate dropdown and define search option
function FilterOptions(elementId) {
    // Variable for header names;
    var colHeaders = [];
    // Clear any previous entries
    $('#chanSelect').empty();
    var tabEl = document.getElementById(elementId);
    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');
    // Make list of live headers
    colHeaders.push("Select column");
    for (var i = 0; i < headCells.length; i++) {
        colHeaders.push(headCells[i].innerHTML);
    };
    // Create drop-down of headers
    var _select = $('<select>');
    $.each(colHeaders, function (val, text) {
        $('#chanSelect').append(new Option(text, val));
    });
    //setTimeout(function () {
    //    FilterOn();
    //},1000);
}

// Creates filter inputs based on selected column of table element
function FilterOn(elementId, column) {
    // Clear to start
    $('#chanFilter').empty();
    // If numeric then get min/max
    if (window.TableSort(column)) {
        $('#chanFilter').append("<div class='slidecontainer'>  <input type='range' min='1' max='100' value='50' class='slider' id='myRange'></div>");
    }
    else {

    }
    // All - Get distinct values
   
}