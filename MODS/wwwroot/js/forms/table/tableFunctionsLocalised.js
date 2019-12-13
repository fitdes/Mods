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
    // Holds unique values from each column
    window.tableUnique = new Object();

    for (var i = 0; i < headCells.length; i++) {
        // New array to hold unique entries
        var colArray = [];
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
            // Add to colArray if doesn't exist
            if (colArray.indexOf(cellVal) == -1) {
                colArray.push(cellVal);
            }
            if (!isDecimal(cellVal)) {
                colIsDec = false;
            }            
        }
        // Stores indicator for filter function type
        window.tableSort[i] = colIsDec;
        // Stores unique options in an array
        colArray = 
        window.tableUnique[i] = colArray;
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
function AddSearchBox(elementId) {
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
        var filterTableHtml = "<input class='formInput fullWidth search' id='searchAll' type='text' placeholder='Search table...'><br>";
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
    // Select dropdown element
    var dDown = document.getElementById("chanSelect");
    // Clear any previous entries
    $(dDown).empty();
    var tabEl = document.getElementById(elementId);
    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');
    // Make list of live headers
    colHeaders.push("Select field...");
    for (var i = 0; i < headCells.length; i++) {
        colHeaders.push(headCells[i].innerHTML);
    };
    // Create drop-down of headers
    var _select = $('<select>');
    $.each(colHeaders, function (val, text) {
        $(dDown).append(new Option(text, val));
    });
}


// Creates filter inputs based on selected column of table element
function FilterOn(column) {
// Get elements
    var chanFiltNumEl = document.getElementById("chanFiltSlider");
    var dDownEl = document.getElementById("chanFiltString");

    var filter = document.getElementById("filterUsing");
    var numMinEl = document.getElementById("slideMin");
    var numMaxEl = document.getElementById("slideMax");

    var columnSelect = column - 1;

    // Clear to start
    $(chanFiltNumEl).empty();
    
    $(dDownEl).empty();

    $.each(window.tableUnique[columnSelect], function (val, text) {
        $(dDownEl).append(new Option(text, val));
    });
    $(filter).html(window.tableUnique[columnSelect][0]);

    // If numeric then add filter slider
    if (window.tableSort[columnSelect] == true) {
        $(chanFiltNumEl).css("visibility", "visible");
        var filtMin = Math.min.apply(Math, window.tableUnique[columnSelect]);
        var filtMax = Math.max.apply(Math, window.tableUnique[columnSelect]);
        $(filter).html(filtMin);
        $(numMinEl).html(filtMin);
        $(numMaxEl).html(filtMax);
        $(function () {
            $(chanFiltNumEl).slider({
                range: true,
                min: filtMin,
                max: filtMax,
                values: [filtMin, filtMax],
                // value: 250,
                step: 1,
                slide: function (event, ui) {
                    $(filter).html("Range: " + ui.values[0] + " - " + ui.values[1]);
                    $(numMinEl).html(ui.values[0]);
                    $(numMaxEl).html(ui.values[1]);
                }
            });
        });
    }
    else {
        $(chanFiltNumEl).css("visibility", "hidden");
        // $("#filterSection").css("visibility", "visible");
    }

    SingleOptionDropdownListener();
}

function SingleOptionDropdownListener() {
    var dDownElement = $("#chanFiltString");
    var filter = $("#filterUsing");
    // Display filter options depending on column contents
    dDownElement.on("click", function () {
        SingleOptionSelection(dDownElement, filter);
    });
    dDownElement.on("change", function () {
        SingleOptionSelection(dDownElement, filter);
    });
};

function SingleOptionSelection(dDownElement, output) {
    var selection = "Matches: " + dDownElement.children("option:selected").text();
    output.html(selection);
}