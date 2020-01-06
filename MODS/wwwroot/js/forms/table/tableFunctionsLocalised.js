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
// Filter vars
var filtMin;
var filtMax;
var filtMatch;

// Reused identifiers
var dataTableId = "#viewTable";

// Header and Row click handlers
// rowClickFun used to define row-click action
function AddClickHandlers(elementId) {
    // Set element
    var tabEl = document.getElementById(elementId);
    // Hide filters
    ResetTableFilters();

    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');

    // Holds table sort info
    window.tableSort = new Object();
    // Holds unique values from each column
    window.tableUnique = new Object();
    // Holds row-filter values
    window.filterRows = new Object();

    for (var i = 0; i < headCells.length; i++) {
        // New array to hold unique entries
        var colArray = [];
        // Simple sort function
        headCells[i].onclick = function () {
            return function () {
                var col = this.cellIndex;
                SortTable(tabEl, col);
            };
        }(headCells[i]);
        // Add filter fields from header names
        // var colHead = headCells[i].innerHTML;        
        var colIsDec = true;
        // Checks if anything in column isn't a decimal (filter by absolute value (decimal or string) or range/greatThan/lessThan (decimal))
        for (r = 1; r < rows.length; r++) {
            var cellVal = rows[r].cells[i].innerText;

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
        colArray = SortArray(colArray);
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
function SortTable(tabEl, col) {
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

function SortArray(inArray) {
    var switching, shouldSwitch;
    switching = true;
    while (switching) {
        switching = false;
        for (var i = 0; i < (inArray.length - 1) ; i++) {
            shouldSwitch = false;
            if (CustomSort(inArray[i], inArray[i + 1])) {
                shouldSwitch = true;
                break;
            }
        }
        if (shouldSwitch) {
            inArray.splice(i, 2, inArray[i + 1], inArray[i])
            switching = true;
        }
    }
    return inArray;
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
        return true; // was 'false' but this meant columns with blank entries were treated as strings by default
    }
    var realStringObj = obj && obj.toString();
    obj = obj.replace(/,/, "."); // Replaces all commas with decimal places if present
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
}

// To review Jan 2020 for smarter search: https://stackoverflow.com/questions/12433304/live-search-through-table-rows 
// Filter entire table on text box entry 
function AddSearchBox(elementId) {
    // Only load on page load
    if (hasLoaded === false) {
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#searchAll").on("keyup", function () {
                var value = $(this).val().toLowerCase();
                //$("#" + elementId + " tr").filter(function () {
                $("#" + elementId + " tr").not(":first").filter(function () {
                    //var i = $(this).parent().parent().children().index($(this).parent());// $(this).closest("tr").index(); // https://stackoverflow.com/questions/788225/table-row-and-column-number-in-jquery

                    // Only shows rows that aren't hidden from filtering
                    $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window.filterRows[$(this).closest("tr").index()] != true)
                });
            });
        });
        // Common search box html
        var filterTableHtml = "<input class='formInput fullWidth search' id='searchAll' type='text' placeholder='Quick search...'><br>";
        // Add html to search section
        $("#filterTable").append(filterTableHtml);
    }
    hasLoaded = true;
}

function AddFilterLevel() {

    /// https://stackoverflow.com/questions/43622127/filtering-table-multiple-columns/43622296


    var filter = document.getElementById("filterUsing").innerHTML;
    if (filter != "") {
        // get column # from chosen selection and filter on that column
        var filtColumn = (document.getElementById("chanSelect").selectedIndex - 1);

        FilterTable(filtMin, filtColumn, filtMax);

        document.querySelector("#applyFilter").innerHTML = "Update filter";
    }
    else {
        alert("Please choose filter.")
    }
}

function FilterTable(matchLow, columnId, matchHigh) {
    // Will match matchLow if matchHigh is undefined, else range
    var rows = document.querySelector(dataTableId).rows;
    for (var i = 1; i < rows.length; i++) {
        var hideRow = false;
        var cellVal = rows[i].cells[columnId].textContent.toLowerCase();
        // Exact or Range
        if (matchHigh == "" || typeof matchHigh === 'undefined') {
            if (cellVal !== matchLow.toLowerCase()) {                
                hideRow = true;
            }
        }
        else { // Use range
            if (cellVal < matchLow || cellVal > matchHigh) {                
                hideRow = true;
            }
        }

        if (hideRow === true) {
            window.filterRows[i] = true;
        }
        else {
            window.filterRows[i] = false;
        }
    }
    ApplyTableFilter();
}

function ResetTableFilter() {
    var rows = document.querySelector(dataTableId).rows;
    for (var i = 1; i < rows.length; i++) {
        window.filterRows[i] = false;
    }
    ApplyTableFilter();
}

function ApplyTableFilter() {
    var rows = document.querySelector(dataTableId).rows;
    for (var i = 1; i < rows.length; i++) {
        if (window.filterRows[i] === true) {
            rows[i].style.display = "none";
        } else {
            rows[i].style.display = "";
        }
    }
}

//function FilterTableSingle(filterArg, columnArg) { //https://jsbin.com/meyugud/edit?html,js,output
//    var filter = filterArg.toLowerCase();
//    var rows = document.querySelector(dataTableId).rows;
//    for (var i = 1; i < rows.length; i++) {
//        var cellVal = rows[i].cells[columnArg].textContent.toLowerCase();
//        //if (cellVal.indexOf(filter) > -1 ) {
//        if (cellVal === filter) { // (cellVal.indexOf(filter) > -1) {
//            rows[i].style.display = "";
//        } else {
//            rows[i].style.display = "none";
//        }
//    }
//}

//function FilterTableRange(filterArg1, columnArg, filterArg2) { //https://jsbin.com/meyugud/edit?html,js,output
//    var filter1 = filterArg1;
//    var filter2 = filterArg2;
//    var rows = document.querySelector("#viewTable").rows;
//    for (var i = 1; i < rows.length; i++) {
//        var cellVal = rows[i].cells[columnArg].textContent.toLowerCase();
//        //if (cellVal.indexOf(filter) > -1 ) {
//        if (cellVal >= filter1 && cellVal <= filter2) { // (cellVal.indexOf(filter) > -1) {
//            rows[i].style.display = "";
//        } else {
//            rows[i].style.display = "none";
//        }
//    }
//}

// Generates search inputs
// Uses element with ID chanSelect to populate dropdown and define search option
function FilterOptions(elementId) {
    // Hide previously selected filter
    var filterEl = $("#filterUsing");
    filterEl.css("visibility", "hidden");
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
    var chanFiltSingleDiv = document.getElementById("chanFiltSingleDiv");
    var chanFiltRangeDiv = document.getElementById("chanFiltRangeDiv");
    var chanFiltNumEl = document.getElementById("chanFiltSlider");
    var dDownEl = document.getElementById("chanFiltString");

    var colDropElement = $("#chanSelect");
    var colText = colDropElement.children("option:selected").text();
    var filterEl = $("#filterUsing");
    
    var columnSelect = column - 1;

    // Clear to start
    // $(chanFiltNumEl).empty();
    $(filterEl).empty();
    $(dDownEl).empty();

    $.each(window.tableUnique[columnSelect], function (val, text) {
        $(dDownEl).append(new Option(text, val));
    });
    //$(filterEl).html(window.tableUnique[columnSelect][0]);

    $(chanFiltSingleDiv).css("visibility", "visible");

    // If numeric then add filter slider
    if (window.tableSort[columnSelect] == true) {
        $(chanFiltRangeDiv).css("visibility", "visible");
        // Get min and max values
        var filtMin = Math.min.apply(Math, window.tableUnique[columnSelect]);
        filtMin = Math.floor(filtMin);
        var filtMax = Math.max.apply(Math, window.tableUnique[columnSelect]);
        filtMax = Math.floor(filtMax + 1);
        // Find # decimal places for slider
        var decPlaces = DecPlaces(window.tableUnique[columnSelect]);
        decPlaces = 1 / Math.pow(10, decPlaces);
        $(function () {
            $(chanFiltNumEl).slider({
                range: true,
                min: filtMin,
                max: filtMax,
                values: [filtMin, filtMax],
                // value: 250,
                step: decPlaces,
                slide: function (event, ui) {
                    var var1 = ui.values[0];
                    var var2 = ui.values[1];
                    UpdateFilterSelection(colText, filterEl, var1, var2);
                }
            });
        });
    }
    else {
        $(chanFiltRangeDiv).css("visibility", "hidden");
        // $("#filterSection").css("visibility", "visible");
    }
    SingleOptionDropdownListener(colText);
}

function SingleOptionDropdownListener(colText) {
    var dDownElement = $("#chanFiltString");
    var filterEl = $("#filterUsing");
    // Display filter options depending on column contents
    dDownElement.on("click", function () {
        var selection = dDownElement.children("option:selected").text();
        UpdateFilterSelection(colText, filterEl, selection);
    });
    dDownElement.on("change", function () {
        var selection = dDownElement.children("option:selected").text();
        UpdateFilterSelection(colText, filterEl, selection);
    });
};


// Places users choice of filter on screen
function UpdateFilterSelection(colText, filterEl, var1, var2) {
    filterEl.css("visibility", "visible");
    if (typeof (var2) == 'undefined') {
        filterEl.html(colText + " = " + var1);
        //filtMatch = var1;
        filtMin = var1;
        filtMax = "";
    }
    else {
        //filterEl.html(colText + " from " + var1 + " to " + var2);
        filterEl.html(var1 + " ≤ " + colText + " ≤ " + var2);
       // filtMatch = "";
        filtMin = var1;
        filtMax = var2;
    }
}

// Resets table filters
function ResetTableFilters() {
    var chanFiltSingleDiv = $("#chanFiltSingleDiv");
    var chanFiltRangeDiv = $("#chanFiltRangeDiv");
    var filterEl = $("#filterUsing");
    chanFiltSingleDiv.css("visibility", "hidden");
    chanFiltRangeDiv.css("visibility", "hidden");
    filterEl.css("visibility", "hidden");
}

// Returns max decimal places of array
function DecPlaces(inArray) {
    var maxPlaces = 0
    var tempPlaces;
    for (var i = 0; i < inArray.length; i++) {
        var thisVal = parseFloat(inArray[i]);
        if (Math.floor(thisVal) === thisVal) {
            tempPlaces = 0;
        }
        else {
            tempPlaces = thisVal.toString().split(".")[1].length || 0;
        }
        if (tempPlaces > maxPlaces) {
            maxPlaces = tempPlaces;
        }
    }
    return maxPlaces;
}