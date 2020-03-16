// Global variables
// Prevents double-loading (of search box)
var hasLoaded = false;
// Table name
var dataTableId;// = "viewTable";
// Stores sort order
var colSortOrder;
// Stores filter level
//var filtLevel = "";//;"01";

// Stores last index
var lastIndex = "";

// Holds table sort info
window.tableSort = new Object();
// Holds unique values from each column
window.tableUnique = new Object();
// Holds row-filter values
window.filterEngRows = new Object();
window.filterRecRows = new Object();





function BuildBasicTableJson(params) {
    var tableJson = params.data;
    tableElement = params.tableElement;
    window.tableStore[tableElement] = params;
    var filterObjectName = tableElement + "_filtRows";
    window[filterObjectName] = new Object();
    JsonToHtmlTable(params.data, tableElement, params.sortColData);
    AddClickHandlers(params);
    AddSearchJson(params);
    if (params.callBack) {
        params.callBack(params);
    }
}

function FilterTableFunJson(tableElement) {
    FilterOptions(tableElement);
}

//var table = window.tableStore[(params.tableElement)]["data"];
//var colName = (Object.keys(table[0]))[column].replace(/ /g, "_");//.Name;

function JsonToHtmlTable(json, tableElement, sortColData) {//{, elementId) {
    // Set element
    var tabEl = document.getElementById(tableElement);
    // Clear current contents
    tabEl.innerHTML = '';
    // https://www.geeksforgeeks.org/how-to-convert-json-data-to-a-html-table-using-javascript-jquery/
    // Get column names
    var cols = JsonHeaders(json, tabEl);
    // Parsing the JSON table content
    // Copying ID column and to class (will ensure always visible despite location of Id column)
    for (var iTemp = 0; iTemp < json.length - 1; iTemp++) {
        var row = $('<tr/>');
        var i;
        if (sortColData) {
            i = sortColData[iTemp][0];
        }
        else {
            i = iTemp;
        }
        for (var colIndex = 0; colIndex < cols.length; colIndex++) {
            var val = json[i][cols[colIndex]];
            // Replace null values with empty values
            if (val == null) val = '';
            // Replace UNIX time with a space to remove 'T'
            //if (val.) {

            //}
            row.append($('<td/>').html(val));
        }
        // Add Id to classname to use for link handling
        if (json[i].Id != null) {
            row[0].className += ' id_' + json[i].Id
        }
        if ((json[i].sameLA) && (json[i].sameLS) && (json[i].sameHA) && (json[i].sameHS)) {
            row[0].className += ' allSame';
        }
        if (json[i].id != null) {
            row[0].className += ' id_' + json[i].id
        }
        if (json[i].type_Id != null) {
            row[0].className += ' typeId_' + json[i].type_Id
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
            if ($.inArray(k, columns) == -1 && (k != 'Id') && (k != 'id') && (k != 'type_Id') && (k.indexOf('same') == -1)) {
                columns.push(k);
                // Creating the header
                header.append($('<th/>').html(k.replace(/_/g, ' ')));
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

function AddSearchJson(params) {
    //var tableElement = params.tableElement;
    var tableElement = params.tableElement;
    //var filterObjectName = tableElement + "_filtRows";
    var searchId = tableElement + "_searchId";
    var searchElement = tableElement + "_search";
    //window.tableStore[tableElement].showRows = window.tableStore[tableElement].showRows || [];
    // Only load if element is absent
    var isEl = document.getElementById(searchId);
    if (!isEl) {
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#" + searchId).on("keyup", function () {
                // searchFunction(tableElement, this);
                var value = $(this).val().toLowerCase();
                $("#" + tableElement + " tr").not(":first").filter(function () {
                    // Filters rows not already filtered preventing "unhiding"
                    //$(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window[filterObjectName][$(this).closest("tr").index()] != true)
                    $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window.tableStore[tableElement].showRows[$(this).closest("tr").index()] === true)
                });
            });
        });
        // Add search box html to filterTable div
        var filterTableHtml = "<input class='formInput fullWidth search' id=" + searchId + " type='text' placeholder='Search table...'><br>";
        // Add html to search section
        $("#" + searchElement).append(filterTableHtml);
    }
}

// Adds click handlers to headers and rows
function AddClickHandlers(tableElement) {//clickFun, tableElement) {
    // Set element
    var _tabEl = document.getElementById(tableElement);
    var _rows = _tabEl.rows;
    // Header click handler (sort)
    var headCells = _rows[0].getElementsByTagName('th');
    for (var i = 0; i < headCells.length; i++) {
        // New array to hold unique entries
        var colArray = [];
        // Simple sort function
        headCells[i].onclick = function () {
            return function () {
                var column = this.cellIndex;
                SortTable(tableElement, column);
            };
        }(headCells[i]);
        // Add filter fields from header names
        var colIsDec = true;
        // Checks if anything in column isn't a decimal (filter by absolute value (decimal or string) or range/greatThan/lessThan (decimal))
        for (r = 1; r < _rows.length; r++) {
            var cellVal = _rows[r].cells[i].innerText;

            // Add to colArray if doesn't exist
            if (colArray.indexOf(cellVal) == -1) {
                colArray.push(cellVal);
            }
            if (!isDecimal(cellVal)) {
                colIsDec = false;
            }
        }
        // Stores indicator for filter function type
        window.tableSort[i] = colIsDec; // DELETE
        window.tableStore[params.tableElement].colIsNumeric = window.tableStore[params.tableElement].colIsNumeric || [];
        window.tableStore[params.tableElement].colIsNumeric[i] = colIsDec;
        // Stores unique options in an array
        colArray = SortArray(colArray);
        window.tableUnique[i] = colArray; // DELETE
        window.tableStore[params.tableElement].uniqueValues = window.tableStore[params.tableElement].uniqueValues || [];
        window.tableStore[params.tableElement].uniqueValues[i] = colArray;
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
                var id = this.className.match(/id_\d+/);
                if (id) {
                    id = id[0].substring(3, id[0].length)
                }
                // If table is tableElement: "projViewTable"
                if (params.tableElement === "engine_viewTable") { // Weak point and will break if table is arranged differently
                    // Get 5 and 6th cells to put into vars for new table history
                    var engProjParams = {
                        engNum: this.cells[2].textContent,
                        project: this.cells[4].textContent
                    }
                    SetHttpContextValues(engProjParams);
                }
                // Post waiting message
                var engSelEl = document.getElementById("engSelect");
                $(engSelEl).empty();
                var engMesEl = document.getElementById("engMessage");
                $(engMesEl).empty();
                $(engMesEl).append("Searching database, please wait...");
                //if (clickFun !== "" || typeof clickFun !== 'undefined') {
                if (!$(thisCell.target).hasClass("formTableLink")) { // Prevents row click event when cell contains link
                    if (params.onClickEvent) {
                        params.onClickEvent(id);
                    }
                }
            };
        }(rows[i]);
    }
}

// *************************************************************
// ********************  Delete Code Above  ********************
// ********************    New Code Below   ********************
// ********************                     ********************
// *************************************************************
window.tableStore = new Object();

var tableElement;

function TableObject(tableParams) {
    this.data = tableParams.data;
    this.dataSource = tableParams.sqlTable;
    this.tableElement = tableParams.tableElement;
    this.engineId = tableParams.engineId;
    this.onClickEvent = tableParams.onClickEvent;
    this.callBack = tableParams.callBack;
    this.colIsNumeric = tableParams.colIsNumeric;
    this.uniqueValues = tableParams.uniqueValues;
    this.sortColData = [];
    this.showRows = [];
}

// File entry point
function TableInit(params) {
    // Html table element name
    tableElement = params.tableElement;
    if (tableElement != null) {
        // Checks if data in columns are numeric and stores unique values
        params = ColumnAnalysis(params);
        // Store data in memory
        window.tableStore[tableElement] = new TableObject(params);
        
        
        BuildTable(tableElement);
        // Only run when data exists
        if (params.data.length > 0) {
            // Add search box
            AddSearch(tableElement);
            // Add row click handler
            AddRowClickers(tableElement);
            // Add table filter
            AddFilterItems(tableElement);
            if (params.callBack) {
                params.callBack(tableElement);
            }
        }
    }
}

// Core build functions
function BuildTable(tableElement) {
    // Build html from data
    DataToHtml(tableElement);
    // Click column to sort
    ClickColumnToSort(tableElement);
}

function ColumnAnalysis(params) {
    // Determines if column contains all numbers and stores unique values
    // Used for filter and sort features
    params.colIsNumeric = [];
    params.uniqueValues = [];
    if (params.data.length > 0) {
        var _columnNames = Object.keys(params.data[0]);
        for (var _rows = 0; _rows < params.data.length; _rows++) {
            for (var _cols = 0; _cols < _columnNames.length; _cols++) {
                var _cellVal = params.data[_rows][_columnNames[_cols]];
                if (_cellVal != null) {
                    if (isNaN(_cellVal)) {
                        // Browser compatible trim()
                        _cellVal = _cellVal.replace(/^\s\s*/, '').replace(/\s\s*$/, '');
                    }
                    params.uniqueValues[_cols] = params.uniqueValues[_cols] || [];
                    if (params.uniqueValues[_cols].indexOf(_cellVal) == -1) {
                        params.uniqueValues[_cols].push(_cellVal);
                        // Only need to check new values
                        if (!isDecimal(_cellVal)) {
                            params.colIsNumeric[_cols] = false;
                        }
                        else {
                            // Only set to true if not already set to false
                            if (params.colIsNumeric[_cols] != false) {
                                params.colIsNumeric[_cols] = true;
                            }
                        }
                    }
                }
            }
        }
    }
    return params;
}

function DataToHtml(tableElement) {
    // Grab element
    var _tabEl = document.getElementById(tableElement);
    // Clear current contents
    _tabEl.innerHTML = '';
    // Pull data for easy referencing
    var _data = window.tableStore[tableElement].data;
    // Only build if there are data
    if (_data.length > 0) {
        // Get column names
        var _columns = Object.keys(_data[0]);
        // Create table headers
        ColumnHeaders(_columns, tableElement);
        // Loop through rows
        // Default to show row
        var showRow = true;
        var hasSorted = Object.keys(window.tableStore[tableElement].sortColData).length;
        for (var _r = 0; _r < _data.length; _r++) {
            var r = _r;
            if (hasSorted > 0) {
                showRow = window.tableStore[tableElement].showRows[r];
                r = window.tableStore[tableElement].sortColData[r][0];
            }
            // If row hasn't been hidden
            if (showRow) {
                var _row = $('<tr/>');
                // Loop through columns
                for (var c = 0; c < _columns.length; c++) {
                    var _thisColumn = _columns[c];
                    var _value = _data[r][_thisColumn] || '';
                    _row.append($('<td/>').html(_value));
                }
                // Add page-specific classes
                if (_data[r].Id != null) {
                    _row[0].className += ' id_' + _data[r].Id;
                }
                if ((_data[r].sameLA) && (_data[r].sameLS) && (_data[r].sameHA) && (_data[r].sameHS)) {
                    _row[0].className += ' allSame';
                }
                if (_data[r].id != null) {
                    _row[0].className += ' id_' + _data[r].id
                }
                if (_data[r].type_Id != null) {
                    _row[0].className += ' typeId_' + _data[r].type_Id
                }
                // Append info
                $(_tabEl).append(_row);
            }
        }
        $(_tabEl).append("</tbody>");
    }
    window.tableStore[tableElement].sortColData = '';
}

function ColumnHeaders(columns, tableElement) {
    var _columns = [];
    var _header = $('<tr/>');
    for (var i = 0; i < columns.length; i++) {
        var _col = columns[i];
        if ($.inArray(_col, _columns) == -1 && (_col != 'Id') && (_col != 'id') && (_col != 'type_Id') && (_col.indexOf('same') == -1)) {
            _columns.push(_col);
            _header.append($('<th/>').html(_col.replace(/_/g, ' ')));
        }
    }
    $(document.getElementById(tableElement)).append(_header);
}

// *************************************************************
// ********************                     ********************
// ******************** STANDARD COMPONENTS ********************
// ********************                     ********************
// *************************************************************

// Adds search for table tableElement
// ***************************************************************************
// *************************** Search box template ***************************
//              <div class="filterSortDiv">
//                  <div class="accordionTextDiv" id="tableElement_search"></div>
//              </div>
// *************************** Search box template ***************************
// ***************************************************************************

function AddSearch(tableElement) {
    var searchId = tableElement + "_searchId";
    var searchElement = tableElement + "_search";
    // Only load if element is absent
    var isEl = document.getElementById(searchId);
    if (!isEl) {
        $(document).ready(function () { // "$(document).ready(..." runs when page is ready (not necessarily loaded)
            $("#" + searchId).on("keyup", function () {
                var value = $(this).val().toLowerCase();
                $("#" + tableElement + " tr").not(":first").filter(function () {
                    // Filters rows not already filtered preventing "unhiding"
                    $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window.tableStore[tableElement].showRows[$(this).closest("tr").index()] === true)
                });
            });
        });
        // Add search box html to filterTable div
        var filterTableHtml = "<input class='formInput fullWidth search' id=" + searchId + " type='text' placeholder='Search table...'><br>";
        // Add html to search section
        $("#" + searchElement).append(filterTableHtml);
    }
}

// Click column to sort
function ClickColumnToSort(tableElement) {
    // Set element
    var _tabEl = document.getElementById(tableElement);
    var _rows = _tabEl.rows;
    // Only run if there are rows
    if (_rows.length > 0) {
        // Header click handler (sort)
        var headCells = _rows[0].getElementsByTagName('th');
        for (var i = 0; i < headCells.length; i++) {
            // New array to hold unique entries
            var colArray = [];
            // Simple sort function
            headCells[i].onclick = function () {
                return function () {
                    var column = this.cellIndex;
                    SortTable(tableElement, column);
                };
            }(headCells[i]);
        }
    }
}

function AddRowClickers(tableElement) {
    // Set element
    var tabEl = document.getElementById(tableElement);
    var rows = tabEl.rows;
    for (var i = 0; i < rows.length; i++) {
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
                var id = this.className.match(/id_\d+/);
                if (id) {
                    id = id[0].substring(3, id[0].length)
                }
                // If table is tableElement: "projViewTable"
                if (tableElement === "engine_viewTable") { // Weak point and will break if table is arranged differently
                    // Only run if cells contain info
                    if (this.cells.length > 0) {
                        // Get cell info to put into vars for new table history
                        var engProjParams = {
                            engNum: this.cells[2].textContent,
                            project: this.cells[4].textContent
                        }
                        SetHttpContextValues(engProjParams);
                    }
                }
                // Post waiting message
                var engSelEl = document.getElementById("engSelect");
                $(engSelEl).empty();
                var engMesEl = document.getElementById("engMessage");
                $(engMesEl).empty();
                $(engMesEl).append("Searching database, please wait...");
                //if (clickFun !== "" || typeof clickFun !== 'undefined') {
                if (!$(thisCell.target).hasClass("formTableLink")) { // Prevents row click event when cell contains link
                    if (window.tableStore[tableElement].onClickEvent) {
                        window.tableStore[tableElement].onClickEvent(id);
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
function AddFilterItems(tableElement) {
    // Only run if filter elements are found
    var chanFiltSingleDiv = document.getElementById("chanFiltSingleDiv");
    var chanFiltRangeDiv = document.getElementById("chanFiltRangeDiv");
    var chanFiltNumEl = document.getElementById("chanFiltSlider");
    var dDownEl = document.getElementById("chanFiltString");
    if (chanFiltSingleDiv != null && chanFiltRangeDiv != null && chanFiltNumEl != null && dDownEl != null) {
        FilterOptions(tableElement);
    }
}

function AddFilterLevel(tableElement) {
    var filter = document.getElementById("filterUsing").innerHTML;
    if (filter != "") {
        var filtColumn = document.getElementById("chanSelect").selectedIndex;
        filtParams = {
            matchLow: filtMin,
            matchHigh: filtMax,
            matchColumn: filtColumn,
            tableElement: tableElement
        }
        FilterTable(filtParams);
    }
    else {
        alert("Please define filter.")
    }
}

function FilterTable(params) {
    var tableElement = params.tableElement;
    var matchLow = params.matchLow;
    var matchHigh = params.matchHigh;
    var columnId = params.matchColumn;
    var nChars = params.matchChars;
    var filterObjectName = tableElement + "_filtRows";
    // Will match matchLow if matchHigh is undefined, else range
    var rows = document.getElementById(tableElement).rows;
    for (var i = 1; i < rows.length; i++) {
        var showRow = true;
        if (typeof columnId === "undefined" || columnId === "") { // assume engId class filter
            var id = rows[i].className.match(/Id_\d+/);
            if (id) {
                var cellVal = id[0].substring(3, id[0].length)
            }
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
                showRow = false;
            }
        }
        else { // Use range
            if (cellVal < matchLow || cellVal > matchHigh) {
                showRow = false;
            }
        }
      //  window[filterObjectName][i] = hideRow; // DELETE
        window.tableStore[tableElement].showRows[i-1] = showRow;
    }
    ApplyTableFilter(tableElement);
}

function ResetTableFilter(tableElement) {
    for (var i = 0; i < window.tableStore[tableElement].showRows.length; i++) {
        window.tableStore[tableElement].showRows[i] = true;
    }
    ApplyTableFilter(tableElement);
}

function ApplyTableFilter(tableElement) {
    var rows = document.getElementById(tableElement).rows;
    //var filterObjectName = tableElement + "_filtRows";
    for (var i = 0; i < rows.length-1; i++) {
        var showRow = window.tableStore[tableElement].showRows[i];
        if (showRow) {
            rows[i+1].style.display = '';
        } else {
            rows[i+1].style.display = 'none';
        }
    }
}

// Generates search inputs
// Uses element with ID chanSelect to populate dropdown and define search option
function FilterOptions(tableElement) {
    // Hide previously selected filter
    var filterEl = $("#filterUsing");
    filterEl.css("visibility", "hidden");
    // Variable for header names;
    var colHeaders = [];
    // Select dropdown element
    var dDown = document.getElementById("chanSelect");
    // Clear any previous entries
    $(dDown).empty();
    var tabEl = document.getElementById(tableElement);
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
    // Set listeners for filter inputs
    var dDownElement = document.getElementById("chanSelect");
    // Display filter options depending on column contents
    $(dDownElement).on("change", function () {
        var selection = dDownElement.selectedIndex;
        $("#tableFilterRight").css("visibility", "visible");
        if (selection != lastIndex) {
            FilterOn(selection, tableElement);
        }
        lastIndex = selection;
    });
    //##### table filter #####
    $("#applyFilter").on("click", function () {
        AddFilterLevel(tableElement);
    });
    //##### reset table filter #####
    $("#resetFilter").on("click", function () {
        ResetTableFilter(tableElement);
    });
    // Pre-fill some info to make life easier
    FilterOn(0, tableElement);
}

// Creates filter inputs based on selected column of table element
function FilterOn(column, tableElement) {
    // Get elements
    var chanFiltSingleDiv = document.getElementById("chanFiltSingleDiv");
    var chanFiltRangeDiv = document.getElementById("chanFiltRangeDiv");
    var chanFiltNumEl = document.getElementById("chanFiltSlider");
    var dDownEl = document.getElementById("chanFiltString");

    //var colDropElement = $("#chanSelect" + filtLevel);
    var colDropElement = document.getElementById("chanSelect");
    var colText = colDropElement.options[colDropElement.selectedIndex].text;
    //var colText = colDropElement.children("option:selected").text();
    var filterEl = $("#filterUsing");
    // Clear to start
    $(filterEl).empty();
    $(dDownEl).empty();
    //$.each(window.tableUnique[column], function (val, text) {
    $.each(window.tableStore[tableElement].uniqueValues[column], function (val, text) {
        $(dDownEl).append(new Option(text, val));
    });
    $(chanFiltSingleDiv).css("visibility", "visible");
    // If numeric then add filter slider
    //if (window.tableSort[column] == true) {
    if (window.tableStore[tableElement].colIsNumeric[column] === true) {
        $(chanFiltRangeDiv).css("visibility", "visible");
        // Get min and max values
        //var filtMin = Math.min.apply(Math, window.tableUnique[column]);
        var filtMin = Math.min.apply(Math, window.tableStore[tableElement].uniqueValues[column]);
        filtMin = Math.floor(filtMin);
        //var filtMax = Math.max.apply(Math, window.tableUnique[column]);
        var filtMax = Math.max.apply(Math, window.tableStore[tableElement].uniqueValues[column]);
        filtMax = Math.floor(filtMax + 1);
        document.getElementById("rangeTitle").innerHTML = "or Range (" + filtMin + " - " + filtMax + "):";
        // Find # decimal places for slider
        //var decPlaces = DecPlaces(window.tableUnique[column]);
        var decPlaces = DecPlaces(window.tableStore[tableElement].uniqueValues[column]);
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
function SortTable(tableElement, column) { //onClickEvent, tableElement
    var rows, switching, i, x, y, shouldSwitch, tempRow;
    //var table = tabEl;  
    var _thisData = window.tableStore[tableElement];
    var colName = (Object.keys(_thisData.data[0]))[column].replace(/ /g, "_");//.Name;
    switching = true;
    // Get column to sort and number
    var sortColData = new Object(); // Temp object to hold relevant data for sorting
    for (var i = 0; i < _thisData.data.length; i++) {
        sortColData[i] = [i, _thisData.data[i][colName], _thisData.showRows[i]]
    }
    var loopLength = Object.keys(sortColData).length - 1;
    // Loop until no switching required
    while (switching) {
        switching = false;        
        for (var i = 0; i < loopLength ; i++) {
            x = sortColData[i][1];
            y = sortColData[i + 1][1];
            // Determine sort order
            if (colSortOrder === column) {
                if (CustomSort(y, x)) {
                    shouldSwitch = true;
                    break;
                }
            }
            else {
                if (CustomSort(x, y)) {
                    shouldSwitch = true;
                    break;
                }
            }
        }
        if (shouldSwitch) {
            shouldSwitch = false;
            switching = true;
            tempRow = sortColData[i];
            sortColData[i] = sortColData[i + 1];
            sortColData[i + 1] = tempRow;
        }
    }
    // Set sort order for subsequent click
    colSortOrder = (colSortOrder === column) ? -1 : column;
    // Rebuild table with new order
    window.tableStore[tableElement].sortColData = sortColData;
    // Fill in filter row values
    for (var i = 0; i < Object.keys(sortColData).length; i++) {
        // Get should hide or default true
        if (typeof sortColData[i][2] != 'undefined') {
            window.tableStore[tableElement].showRows[i] = sortColData[i][2];
        }else {
            window.tableStore[tableElement].showRows[i] = true;
        }
        
    }
    BuildTable(tableElement);
    //DataToHtml(tableElement);
    //SortColumn(tableElement);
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
    } else if (a === null) {
        return false;
    } else if (b === null) {
        return true;
    } else {
        if (a.toLowerCase() > b.toLowerCase()) {
            return true;
        }
    }
}

// Efficient method to find if object is an integer or decimal -- https://stackoverflow.com/questions/18082/validate-decimal-numbers-in-javascript-isnumeric
function isDecimal(obj) {
    if (typeof obj === 'undefined' || obj == "" || obj === null) {
        return true; // was 'false' but this meant columns with blank entries were treated as strings by default
    }
    var realStringObj = obj && obj.toString();
    if (typeof obj != 'number') {
        obj = obj.replace(/,/, "."); // Replaces all commas with decimal places if present
    }
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
}

// Returns max decimal places of array
function DecPlaces(inArray) {
    var maxPlaces = 0
    var tempPlaces;
    for (var i = 0; i < inArray.length; i++) {
        var thisVal = parseFloat(inArray[i]);
        if (thisVal) {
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
    }
    return maxPlaces;
}