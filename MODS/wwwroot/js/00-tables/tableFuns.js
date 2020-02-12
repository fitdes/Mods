// Global variables
// Prevents double-loading (of search box)
var hasLoaded = false;
// Table name
var dataTableId;// = "viewTable";
// Stores sort order
var colSortOrder;
// Stores filter level
var filtLevel = "";//;"01";

// Holds table sort info
window.tableSort = new Object();
// Holds unique values from each column
window.tableUnique = new Object();
// Holds row-filter values
window.filterEngRows = new Object();
window.filterRecRows = new Object();

// Call barebones functions
//function BuildBasicTable(retData, tableId, clickFun, callBack) {
//    dataTableId = tableId;
//    JsonToHtmlTable(retData); //, tableId);
//    //HighlightClickedRow();
//    AddClickHandlers(clickFun);
//    AddSearch();
//    if (callBack) {
//        callBack(tableId);
//    }
//}
function BuildBasicTableJson(params) {
    tableId = params.table_element;
    var filterObjectName = tableId + "_filtRows";
    window[filterObjectName] = new Object();
    JsonToHtmlTable(params.data, tableId, params.fixedHeaders); //, tableId);
    //HighlightClickedRow();
    AddClickHandlers(params.on_click_event, tableId);
    SearchParams = {
        tableId: tableId
    }
    AddSearchJson(SearchParams);
    if (params.callBack) {
        params.callBack(tableId);
    }
}

// Call all functions
function FilterTableFun(tableId) {
    //AddSearch();
    //setTimeout(function () {
    dataTableId = tableId;
    FilterOptions();
    //}, 350)
}

// *************************************************************
// ********************                     ********************
// ******************** STANDARD COMPONENTS ********************
// ********************                     ********************
// *************************************************************
function JsonToHtmlTable(json, tableId, fixedHeaders) {//{, elementId) {
    // Set element
    var tabEl = document.getElementById(tableId);
    // Clear current contents
    tabEl.innerHTML = '';
    // https://www.geeksforgeeks.org/how-to-convert-json-data-to-a-html-table-using-javascript-jquery/
    // Get column names
    var cols = JsonHeaders(json, tabEl, fixedHeaders);
    // Parsing the JSON table content

    // Copying ID column and to class (will ensure always visible despite location of Id column)

    for (var i = 0; i < json.length; i++) {
        var row = $('<tr/>');

        for (var colIndex = 0; colIndex < cols.length; colIndex++) {
            var val = json[i][cols[colIndex]];

            if (val == null) val = '';
            row.append($('<td/>').html(val));
        }
        // Add Id to classname to use for link handling
        if (json[i].Id != null) {
            row[0].className += 'Id_' + json[i].Id
        }
        if ((json[i].sameLA) && (json[i].sameLS) && (json[i].sameHA) && (json[i].sameHS)) {
            row[0].className += ' allSame';
        }
        // Get engine # and project from columns
        if (json[i].Engine_Number) {

        }
        if (json[i].Project_Code) {

        }
        // Add row to table
        $(tabEl).append(row);
    }
    $(tabEl).append("</tbody>");
}

function JsonHeaders(json, elementId, fixedHeaders) {
    var columns = [];
    var header = $('<tr/>');
    for (var i = 0; i < json.length; i++) {
        var row = json[i];
        for (var k in row) {
            if ($.inArray(k, columns) == -1 && (k != 'Id') && (k.indexOf('same') == -1)) {
                columns.push(k);
                // Creating the header
                header.append($('<th/>').html(k.replace(/_/g, ' ')));
            }
        }
    }

    //for (var x = 0; x < columns.length; x++) {
    //    if (fixedHeaders) {
    //        header.append($('<th/>').html(fixedHeaders[x]));
    //    } else {
    //        header.append($('<th/>').html(columns[x].replace(/_/g, ' ')));
    //    }
    //}

    $(elementId).append(header);
    return columns;
}

function AddEngineColumns(tableId) {
    iter = 0;
    var linkString1 = "<td><a class='formTableLink' href='/Services/EngineConfiguration/EngineConfigurationForm/";
    var linkString2edit = "'>Correct</a></td>";
    var linkString2update = "'>Update</a></td>";
    $("#" + tableId).find('tr').each(function () {
        var trow = $(this);
        if (trow.index() === 0) {
            trow.prepend('<th>' + "Correct" + '</th>');
            trow.prepend('<th>' + "Update" + '</th>');
        } else {
            var engId = trow[0].className.match(/Id_\d+/);
            if (engId) {
                engId = engId[0].substring(3, engId[0].length)
                trow.prepend(linkString1 + "edt/" + engId + linkString2edit);
                trow.prepend(linkString1 + "upd/" + engId + linkString2update);
            }
            else {
                trow.prepend(linkString1 + "edt/0" + linkString2edit);
                trow.prepend(linkString1 + "upd/0" + linkString2update);
            }
        }
    });
    iter += 1;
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

// Adds search for table TABLEID
// ***************************************************************************
// *************************** Search box template ***************************
//              <div class="filterSortDiv">
//                  <div class="accordionTextDiv" id="TABLEID_search"></div>
//              </div>
// *************************** Search box template ***************************
// ***************************************************************************
function AddSearch(tableId) {
    // Only load on page load
    if (hasLoaded === false) {
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#searchAll").on("keyup", function () {
                var value = $(this).val().toLowerCase();
                $("#" + tableId + " tr").not(":first").filter(function () {
                    // Filters rows not already filtered preventing "unhiding"
                    $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window.filterEngRows[$(this).closest("tr").index()] != true)
                });
            });
        });
        // Add search box html to filterTable div
        var filterTableHtml = "<input class='formInput fullWidth search' id='searchAll' type='text' placeholder='Quick table search...'><br>";
        // Add html to search section
        $("#filterTable").append(filterTableHtml);
    }
    hasLoaded = true;
}

function AddSearchJson(params) {
    //var filterRows = window.filterEngRows;
    
    var tableId = params.tableId;
    var filterObjectName = tableId + "_filtRows";
    var searchId = tableId + "_searchId";
    var searchElement = tableId + "_search";
    // Only load if element is absent
    var isEl = document.getElementById(searchId);
    //if (hasLoaded === false) {
    if(!isEl){
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#" + searchId).on("keyup", function () {
               // searchFunction(tableId, this);
                var value = $(this).val().toLowerCase();
                $("#" + tableId + " tr").not(":first").filter(function () {
                    // Filters rows not already filtered preventing "unhiding"
                    //$(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && filterRows[$(this).closest("tr").index()] != true)
                   $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window[filterObjectName][$(this).closest("tr").index()] != true)
                });
            });
            //$("#" + searchId).click(function () { })
        });
        // Add search box html to filterTable div
        var filterTableHtml = "<input class='formInput fullWidth search' id=" + searchId + " type='text' placeholder='Quick table search...'><br>";
        // Add html to search section
        $("#" + searchElement).append(filterTableHtml);
    }
    //hasLoaded = true;
}

//function searchFunction(tableId, el) {
//    var value = $(el).val().toLowerCase();
//    $("#" + tableId + " tr").not(":first").filter(function () {
//        // Filters rows not already filtered preventing "unhiding"
//        $(el).toggle(($(el).text().toLowerCase().indexOf(value) > -1) && window.filterEngRows[$(el).closest("tr").index()] != true)
//    });
//}

// ***************************************************************
// ********************                       ********************
// ******************** TABLE CLICK LISTENERS ********************
// ********************                       ********************
// ***************************************************************
// Rejoined with other click handler // Shades selected row blue
//function HighlightClickedRow() {
//    // Set element
//    var tabEl = document.getElementById(dataTableId);
//    var rows = tabEl.rows;
//    // Header click handler (sort)
//    var headCells = rows[0].getElementsByTagName('th');
//    for (var i = 0; i < headCells.length; i++) {
//        // New array to hold unique entries
//        var colArray = [];
//        // Simple sort function
//        headCells[i].onclick = function () {
//            return function () {
//                var col = this.cellIndex;
//                SortTable(tabEl, col);
//            };
//        }(headCells[i]);
//    }
//    // Add highlight
//    for (i = 1; i < rows.length; i++) {
//        rows[i].onclick = function () {
//            return function () {
//                var rowsNotSelected = tabEl.getElementsByTagName('tr');
//                for (var row = 0; row < rowsNotSelected.length; row++) {
//                    rowsNotSelected[row].style.backgroundColor = "";
//                    rowsNotSelected[row].classList.remove('selected');
//                }
//                this.style.backgroundColor = "lightblue";
//                this.className += " selected";
//            };
//        }(rows[i]);
//    }
//}

// Adds click handlers to headers and rows
function AddClickHandlers(clickFun, tableId) {
    // Set element
    var tabEl = document.getElementById(tableId);

    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');

    //// Holds table sort info
    //window.tableSort = new Object();
    //// Holds unique values from each column
    //window.tableUnique = new Object();
    //// Holds row-filter values
    //window.filterEngRows = new Object();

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
    // Row click handler with plotResData action
    for (i = 1; i < rows.length; i++) {
        rows[i].onclick = function () {

            //rows[i]:not('formTableLink').onclick = function () {
            return function (thisCell) {
                var rowsNotSelected = tabEl.getElementsByTagName('tr');
                for (var row = 0; row < rowsNotSelected.length; row++) {
                    rowsNotSelected[row].style.backgroundColor = "";
                    rowsNotSelected[row].classList.remove('selected');
                }
                this.style.backgroundColor = "lightblue";
                this.className += " selected";

                var id = this.className.match(/Id_\d+/);
                if (id) {
                    id = id[0].substring(3, id[0].length)
                }

                // If table is table_element: "projViewTable"
                // var cellVal = rows[i].cells[columnId].textContent.toLowerCase();
                if (tableId === "projViewTable") {
                    // Get 5 and 6th cells to put into vars for new table history

                    //var engNum = this.cells[2].textContent;
                    //var projCode = this.cells[4].textContent;
                    //if (engNum && projCode) {
                        var engProjParams = {
                            engNum: this.cells[2].textContent,
                            project: this.cells[4].textContent
                        }
                        SetHttpContextValues(engProjParams);
                    //}
                }

                // Post waiting message
                var engSelEl = document.getElementById("engSelect");
                $(engSelEl).empty();
                var engMesEl = document.getElementById("engMessage");
                $(engMesEl).empty();
                $(engMesEl).append("Please wait...");
                //if (clickFun !== "" || typeof clickFun !== 'undefined') {
                if (!$(thisCell.target).hasClass("formTableLink")) {
                    if (clickFun) {
                        clickFun(id);
                    }
                }
            };
        }(rows[i]);
    }
}

// ****************************************************************
// ********************                        ********************
// ******************** TABLE FILTER FUNCTIONS ********************
// ********************                        ********************
// ****************************************************************
function AddFilterLevel(tableId) {
    var filter = document.getElementById("filterUsing").innerHTML;
    if (filter != "") {
        var filtColumn = document.getElementById("chanSelect" + filtLevel).selectedIndex;
        filtJson = {
            match_low: filtMin,
            match_high: filtMax,
            match_column: filtColumn,
            table: tableId
        }
        //FilterTable(filtMin, filtColumn, filtMax);
        FilterTableJson(filtJson);
        //document.querySelector("#applyFilter").innerHTML = "Update filter";
    }
    else {
        alert("Please define filter.")
    }
}

function FilterEngTable() {

}

function FilterTable(matchLow, columnId, matchHigh, nChars) {
    // Will match matchLow if matchHigh is undefined, else range
    //var rows = document.querySelector(dataTableId).rows;
    var rows = document.getElementById(dataTableId).rows;

    if (typeof columnId === "undefined" || columnId === "" ) {

    }

    for (var i = 1; i < rows.length; i++) {
        var hideRow = false;
        if (typeof columnId === "undefined" || columnId === "" ) { // assume engId class filter

            var id = rows[i].className.match(/Id_\d+/);
            if (id) {
                var cellVal = id[0].substring(3, id[0].length)
            }
            //var cellVal = rows.
        }
        else {
            if (typeof nChars === "undefined" || nChars === "") {
                var cellVal = rows[i].cells[columnId].textContent.toLowerCase();
            }
            else {
                if (matchLow.length < nChars) { // For arguments with shorter name than defined characters
                    var nCharsTemp = matchLow.length;
                }
                else {
                    var nCharsTemp = nChars;
                }
                var cellVal = rows[i].cells[columnId].textContent.toLowerCase().substring(0, nCharsTemp);
            }
        }
        // Exact or Range
        if (typeof matchHigh === 'undefined' || matchHigh === "") {
            if (cellVal !== matchLow.toLowerCase()) {
                hideRow = true;
            }
        }
        else { // Use range
            if (cellVal < matchLow || cellVal > matchHigh) {
                hideRow = true;
            }
        }
        if (typeof columnId === "undefined" || columnId === "") { // assume engId class filter
            window.filterRecRows[i] = hideRow;
        }
        else {
            window.filterEngRows[i] = hideRow;
        }
    }
    ApplyTableFilter();
}

function FilterTableJson(params) {
    var tableId = params.table;
    var matchLow = params.match_low;
    var matchHigh = params.match_high;
    var columnId = params.match_column;
    var nChars = params.match_chars;

    var filterObjectName = tableId + "_filtRows";

    // Will match matchLow if matchHigh is undefined, else range
    //var rows = document.querySelector(dataTableId).rows;
    var rows = document.getElementById(tableId).rows;

    for (var i = 1; i < rows.length; i++) {
        var hideRow = false;
        if (typeof columnId === "undefined" || columnId === "" ) { // assume engId class filter

            var id = rows[i].className.match(/Id_\d+/);
            if (id) {
                var cellVal = id[0].substring(3, id[0].length)
            }
            //var cellVal = rows.
        }
        else {
            if (typeof nChars === "undefined" || nChars === "") {
                var cellVal = rows[i].cells[columnId].textContent.toLowerCase();
            }
            else {
                if (matchLow.length < nChars) { // For arguments with shorter name than defined characters
                    var nCharsTemp = matchLow.length;
                }
                else {
                    var nCharsTemp = nChars;
                }
                var cellVal = rows[i].cells[columnId].textContent.toLowerCase().substring(0, nCharsTemp);
            }
        }
        // Exact or Range
        if (typeof matchHigh === 'undefined' || matchHigh === "") {
            if (cellVal !== matchLow.toLowerCase()) {
                hideRow = true;
            }
        }
        else { // Use range
            if (cellVal < matchLow || cellVal > matchHigh) {
                hideRow = true;
            }
        }
        //if (columnId === "" || typeof columnId === "undefined") { // assume engId class filter
        //    window.filterRecRows[i] = hideRow;
        //}
        //else {
        //    window.filterEngRows[i] = hideRow;
        //}
        window[filterObjectName][i] = hideRow;
    }
    ApplyTableFilter(params.table);
}

function ResetTableFilter(tableId) {
    var rows = document.getElementById(tableId).rows;

    var filterObjectName = tableId + "_filtRows";

    for (var i = 1; i < rows.length; i++) {
        //window.filterEngRows[i] = false;
        window[filterObjectName][i] = false;
    }
    ApplyTableFilter(tableId);
}

function ApplyTableFilter(tableId) {
    var rows = document.getElementById(tableId).rows;

    var filterObjectName = tableId + "_filtRows";

    for (var i = 1; i < rows.length; i++) {
        //if (tableId === "testRecHistViewTable") {
        //    var toHide = window.filterRecRows[i];
        //}
        //else {
        //    var toHide = window.filterEngRows[i];
        //}

        var toHide = window[filterObjectName][i];

        if (toHide) {
            rows[i].style.display = "none";
        } else {
            rows[i].style.display = "";
        }
    }
}

// Generates search inputs
// Uses element with ID chanSelect to populate dropdown and define search option
function FilterOptions() {
    // Hide previously selected filter
    var filterEl = $("#filterUsing");
    filterEl.css("visibility", "hidden");
    // Variable for header names;
    var colHeaders = [];
    // Select dropdown element
    var dDown = document.getElementById("chanSelect" + filtLevel);
    // Clear any previous entries
    $(dDown).empty();
    var tabEl = document.getElementById(dataTableId);
    var rows = tabEl.rows;
    // Header click handler (sort)
    var headCells = rows[0].getElementsByTagName('th');
    // Make list of live headers
    for (var i = 0; i < headCells.length; i++) {
        colHeaders.push(headCells[i].innerHTML);
    };
    // Create drop-down of headers
    var _select = $('<select>');
    $.each(colHeaders, function (val, text) {
        $(dDown).append(new Option(text, val));
    });
    FilterOn(0);
}

// Creates filter inputs based on selected column of table element
function FilterOn(column) {
    // Get elements
    var chanFiltSingleDiv = document.getElementById("chanFiltSingleDiv");
    var chanFiltRangeDiv = document.getElementById("chanFiltRangeDiv");
    var chanFiltNumEl = document.getElementById("chanFiltSlider");
    var dDownEl = document.getElementById("chanFiltString");

    //var colDropElement = $("#chanSelect" + filtLevel);
    var colDropElement = document.getElementById("chanSelect" + filtLevel);
    var colText = colDropElement.options[colDropElement.selectedIndex].text;
    //var colText = colDropElement.children("option:selected").text();
    var filterEl = $("#filterUsing");

    // Clear to start
    $(filterEl).empty();
    $(dDownEl).empty();

    $.each(window.tableUnique[column], function (val, text) {
        $(dDownEl).append(new Option(text, val));
    });

    $(chanFiltSingleDiv).css("visibility", "visible");

    // If numeric then add filter slider
    if (window.tableSort[column] == true) {
        $(chanFiltRangeDiv).css("visibility", "visible");
        // Get min and max values
        var filtMin = Math.min.apply(Math, window.tableUnique[column]);
        filtMin = Math.floor(filtMin);
        var filtMax = Math.max.apply(Math, window.tableUnique[column]);
        filtMax = Math.floor(filtMax + 1);
        document.getElementById("rangeTitle").innerHTML = "or Range (" + filtMin + " - " + filtMax + "):";
        // Find # decimal places for slider
        var decPlaces = DecPlaces(window.tableUnique[column]);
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
                    DisplayFilterSelection(colText, filterEl, var1, var2);
                }
            });
        });
    }
    else {
        $(chanFiltRangeDiv).css("visibility", "hidden");
    }
    SingleOptionDropdownListener(colText);
}

function SingleOptionDropdownListener(colText) {
    var dDownElement = $("#chanFiltString");
    var filterEl = $("#filterUsing");
    // Display filter options depending on column contents
    dDownElement.on("click", function () {
        var selection = dDownElement.children("option:selected").text();
        DisplayFilterSelection(colText, filterEl, selection);
    });
    dDownElement.on("change", function () {
        var selection = dDownElement.children("option:selected").text();
        DisplayFilterSelection(colText, filterEl, selection);
    });
};

// *****************************************************************
// ********************                         ********************
// ******************** TABLE SORTING FUNCTIONS ********************
// ********************                         ********************
// *****************************************************************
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
                    if (CustomSort(yInner, xInner)) {
                        shouldSwitch = true;
                        break;
                    }
                }
                else {
                    if (CustomSort(xInner, yInner)) {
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
// Places users choice of filter on screen
function DisplayFilterSelection(colText, filterEl, var1, var2) {
    filterEl.css("visibility", "visible");
    if (typeof (var2) == 'undefined') {
        filterEl.html(colText + " = " + var1);
        filtMin = var1;
        filtMax = "";
    }
    else {
        filterEl.html(var1 + " ≤ " + colText + " ≤ " + var2);
        filtMin = var1;
        filtMax = var2;
    }
}

// *************************************************************
// ********************                     ********************
// ******************** MULTI-USE FUNCTIONS ********************
// ********************                     ********************
// *************************************************************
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
    if (typeof obj === 'undefined' || obj == "") {
        return true; // was 'false' but this meant columns with blank entries were treated as strings by default
    }
    var realStringObj = obj && obj.toString();
    obj = obj.replace(/,/, "."); // Replaces all commas with decimal places if present
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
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