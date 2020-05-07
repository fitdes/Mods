window.tableStore = new Object();
var colSortOrder;
var lastIndex;

function TableObject(tableParams) {
    this.data = tableParams.data;
    this.dataSource = tableParams.sqlTable;
    this.tableElement = tableParams.tableElement;
    this.engineId = tableParams.engineId;
    this.project = tableParams.project;
    this.onClickEvent = tableParams.onClickEvent;
    this.callBack = tableParams.callBack;
    this.colIsNumeric = tableParams.colIsNumeric;
    this.uniqueValues = tableParams.uniqueValues;
    this.sortColData = [];
    this.rowHighlight = [];
    this.showRows = tableParams.showRows;
    this.rowIndex = tableParams.rowIndex;
    this.tableFilter = Object.keys(window.tableStore).length == 0 ? true : false;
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
        // Aways call BuildTable - it clears current table in case of no new data
        BuildTable(tableElement);
        // Only run when data exists
        if (params.data.length > 0) {
            // Add search box
            AddSearch(tableElement);
            // Add table filter to first table only.
            if (window.tableStore[tableElement].tableFilter) {
                AddFilterItems(tableElement)
            }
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
    // Add row click handler
    AddRowClickHandler(tableElement);
}

function ColumnAnalysis(params) {
    // Determines if column contains all numbers and stores unique values
    // Used for filter and sort features
    // Also initialises .showRows and .rowIndex objects
    params.colIsNumeric = [];
    params.uniqueValues = [];
    params.showRows = [];
    params.rowIndex = [];
    if (params.data.length > 0) {
        var _columnNames = Object.keys(params.data[0]);
        for (var _rows = 0; _rows < params.data.length; _rows++) {
            params.showRows[_rows] = true;
            params.rowIndex[_rows] = _rows;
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
                        if (!IsDecimal(_cellVal)) {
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
    //params.uniqueValues[_cols] = SortArray(params.uniqueValues[_cols]);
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
        for (var _r = 0; _r < _data.length; _r++) {
            // Get row # from rowIndex
            var r = window.tableStore[tableElement].rowIndex[_r];
            var _row = $('<tr/>');
            // Loop through columns
            for (var c = 0; c < _columns.length; c++) {
                var _thisColumn = _columns[c];
                //if ((_thisColumn != 'Id') && (_thisColumn != 'id') && (_thisColumn != 'type_Id') && (_thisColumn.indexOf('same') == -1)) {
                if ((_thisColumn != 'type_Id') && (_thisColumn.indexOf('same') == -1)) {
                    var _value = _data[r][_thisColumn] || '';
                    _row.append($('<td/>').html(_value));
                }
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
        $(_tabEl).append("</tbody>");
    }
    ApplyTableFilter(tableElement);
}

function ColumnHeaders(columns, tableElement) {
    var _columns = [];
    var _header = $('<tr/>');
    for (var i = 0; i < columns.length; i++) {
        var _col = columns[i];
        //if ($.inArray(_col, _columns) == -1 && (_col != 'Id') && (_col != 'id') && (_col != 'type_Id') && (_col.indexOf('same') == -1)) {
        if ($.inArray(_col, _columns) == -1 && (_col != 'type_Id') && (_col.indexOf('same') == -1)) {
            _columns.push(_col);
            _header.append($('<th/>').html(_col.replace(/_/g, ' ')));
        }
    }
    $(document.getElementById(tableElement)).append(_header);
}

// Adds search for table with name "tableElement"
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
                    $(this).toggle(($(this).text().toLowerCase().indexOf(value) > -1) && window.tableStore[tableElement].showRows[$(this).closest("tr").index() - 1] === true)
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

function AddRowClickHandler(tableElement) {
    // Set element
    var tabEl = document.getElementById(tableElement);
    var rows = tabEl.rows;
    for (var i = 0; i < rows.length; i++) {
        rows[i].onclick = function () {
            return function (thisCell) {
                var rowsFromDOM = tabEl.getElementsByTagName('tr');
                for (var row = 0; row < rowsFromDOM.length; row++) {
                    rowsFromDOM[row].style.backgroundColor = "";
                    rowsFromDOM[row].classList.remove('selected');
                }
                this.style.backgroundColor = "lightblue";
                this.className += " selected";
                var id = this.className.match(/id_\d+/i);
                if (id) {
                    id = id[0].substring(3, id[0].length)
                }
                // If table is tableElement: "projViewTable"
                if (tableElement === "engine_viewTable") {
                    // Only run if cells contain info
                    if (this.cells.length > 0) {
                        var _rIndex = this.rowIndex - 1;
                        var _dIndex = window.tableStore[tableElement].rowIndex[_rIndex];
                        var _engNum = window.tableStore[tableElement].data[_dIndex].EngNo;
                        var _project = (window.tableStore[tableElement].data[_dIndex].Project_Code) + " " + (window.tableStore[tableElement].data[_dIndex].Engine_Type);
                        // Get cell info to put into vars for new table history
                        var engProjParams = {
                            engNum: _engNum,
                            project: _project
                        }
                        SetHttpContextValues(engProjParams);
                    }
                }
                // Post waiting message
                var engSelEl = document.getElementById("engSelect");
                if (engSelEl) {
                    $(engSelEl).empty();
                    var engMesEl = document.getElementById("engMessage");
                    $(engMesEl).empty();
                    $(engMesEl).append("Searching database, please wait...");
                }

                if (!$(thisCell.target).hasClass("formTableLink")) { // Prevents row click event when cell contains link
                    if (window.tableStore[tableElement].onClickEvent) {
                        window.tableStore[tableElement].onClickEvent(id);
                    }
                }
            }
        }(rows[i]);
    }
}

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

function FilterTable(tableElement, filterElement, externalArgs) {
    var filter;
    if (!filterElement) {
        filter = document.getElementById("filterUsing").innerHTML;
    }
    else {
        filter = document.getElementById(filterElement).innerHTML;
    }

    if (filter != "") {
        if (externalArgs) {
            var colName = externalArgs.columnName;
            var matchLow = externalArgs.matchLow;
            var nChars = externalArgs.nChars;
        } else {
            var columnId = document.getElementById("chanSelect").selectedIndex;
            var colDropElement = document.getElementById("chanSelect");
            var colName = colDropElement.options[colDropElement.selectedIndex].text;
            var matchLow = window.tableStore[tableElement].matchLow;
            var matchHigh = window.tableStore[tableElement].matchHigh;
        }
        // Will match matchLow if matchHigh is undefined. If matchHigh is defined range is used
        var showRow = true;
        var _data = window.tableStore[tableElement].data;
        for (var io = 0; io < _data.length; io++) {
            showRow = true;
            if (typeof nChars === "undefined" || nChars === "") {
                if (_data[io][colName]) {
                    var cellVal = _data[io][colName].toString().toLowerCase();
                }
                else
                    var cellVal = "";
            }
            else {
                if (matchLow.length < nChars) {
                    var nCharsTemp = matchLow.length;
                }
                else {
                    var nCharsTemp = nChars;
                }
                var cellVal = window.tableStore[tableElement].data[io][colName].toLowerCase().substring(0, nCharsTemp);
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
            window.tableStore[tableElement].showRows[io] = showRow;
        }
        ApplyTableFilter(tableElement);
    } else {
        alert("Please choose filter value.")
    }
}

function ResetTableFilter(tableElement) {
    for (var i = 0; i < window.tableStore[tableElement].showRows.length; i++) {
        window.tableStore[tableElement].showRows[i] = true;
    }
    ApplyTableFilter(tableElement);
}

function ApplyTableFilter(tableElement) {
    var rows = document.getElementById(tableElement).rows;
    for (var r = 1; r < rows.length; r++) { // accounts for header being row 0 whilst other arrays ignore header row
        var actRow = (window.tableStore[tableElement].rowIndex[r - 1]);
        if (window.tableStore[tableElement].showRows[actRow]) {
            rows[r].style.display = '';
        } else {
            rows[r].style.display = 'none';
        }
    }
}

// Generates search inputs
// Uses element with ID chanSelect to populate dropdown and define search option
function FilterOptions(tableElement) {
    // Hide previously selected filter
    var filterEl = $("#filterUsing");
    filterEl.css("visibility", "hidden");
    // Select dropdown element
    var dDown = document.getElementById("chanSelect");
    // Clear any previous entries
    $(dDown).empty();
    var colHeaders = Object.keys(window.tableStore[tableElement].data[0]);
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
        FilterTable(tableElement);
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

    var colDropElement = document.getElementById("chanSelect");
    var colText = colDropElement.options[colDropElement.selectedIndex].text;
    var filterEl = $("#filterUsing");
    // Clear to start
    $(filterEl).empty();
    $(dDownEl).empty();

    let sortedArray = SortArray(window.tableStore[tableElement].uniqueValues[column], false);

    $.each(sortedArray, function (val, text) {
        $(dDownEl).append(new Option(text, val));
    });
    $(chanFiltSingleDiv).css("visibility", "visible");
    // If numeric then add filter slider
    if (window.tableStore[tableElement].colIsNumeric[column] === true) {
        $(chanFiltRangeDiv).css("visibility", "visible");
        // Get min and max values
        var filtMin = Math.min.apply(Math, window.tableStore[tableElement].uniqueValues[column]);
        filtMin = Math.floor(filtMin);
        var filtMax = Math.max.apply(Math, window.tableStore[tableElement].uniqueValues[column]);
        filtMax = Math.floor(filtMax + 1);
        document.getElementById("rangeTitle").innerHTML = "or Range (" + filtMin + " - " + filtMax + "):";
        // Find # decimal places for slider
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
                    UpdateFilterSelection(tableElement, colText, var1, var2);
                }
            });
        });
    }
    else {
        $(chanFiltRangeDiv).css("visibility", "hidden");
    }
    SingleOptionDropdownListener(tableElement, colText);
}

function SingleOptionDropdownListener(tableElement, colText) {
    var dDownElement = $("#chanFiltString");
    // Display filter options depending on column contents
    dDownElement.on("click", function () {
        var selection = dDownElement.children("option:selected").text();
        UpdateFilterSelection(tableElement, colText, selection);
    });
    dDownElement.on("change", function () {
        var selection = dDownElement.children("option:selected").text();
        UpdateFilterSelection(tableElement, colText, selection);
    });
};

// Sorts a table based on an input column
function SortTable(tableElement, column) {
    var switching, x, y, shouldSwitch, tempRow;
    var _thisData = window.tableStore[tableElement];
    var colName = (Object.keys(_thisData.data[0]))[column].replace(/ /g, "_");
    switching = true;
    // Get column to sort and number
    var sortColData = []; // Temp object to hold relevant data for sorting - speeds up process drastically (> x5)
    for (var i = 0; i < _thisData.data.length; i++) {
        sortColData[i] = [i, _thisData.data[i][colName], _thisData.showRows[i]];
    }
    // Loop until no switching required

    sortColData = SortArray(sortColData, colSortOrder == column ? true: false);
    //while (switching) {
    //    switching = false;
    //    for (var i2 = 0; i2 < sortColData.length - 1; i2++) {
    //        x = sortColData[i2][1];
    //        y = sortColData[i2 + 1][1];
    //        // Determine sort order
    //        if (colSortOrder === column) {
    //            if (CustomSort(y, x)) {
    //                shouldSwitch = true;
    //                break;
    //            }
    //        }
    //        else {
    //            if (CustomSort(x, y)) {
    //                shouldSwitch = true;
    //                break;
    //            }
    //        }
    //    }
    //    if (shouldSwitch) {
    //        shouldSwitch = false;
    //        switching = true;
    //        tempRow = sortColData[i2];
    //        sortColData[i2] = sortColData[i2 + 1];
    //        sortColData[i2 + 1] = tempRow;
    //    }
    //}
    // Set sort order for subsequent click
    colSortOrder = (colSortOrder === column) ? -1 : column;
    // Update table order
    for (var i3 = 0; i3 < sortColData.length; i3++) {
        window.tableStore[tableElement].rowIndex[i3] = sortColData[i3][0];
    }
    BuildTable(tableElement);
}

function SortArray(array, direction) {
    let sortOrder = direction || false;
    let switching = true;
    var shouldSwitch;
    while (switching) {
        switching = false;
        for (var i = 0; i < array.length - 1; i++) {
            x = array[i];
            y = array[i + 1];
            // Determine sort order
            if (sortOrder) {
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
            tempRow = array[i];
            array[i] = array[i + 1];
            array[i + 1] = tempRow;
        }
    }
    return array;
}

// Places users choice of filter on screen
function UpdateFilterSelection(tableElement, colText, var1, var2) {
    var filterEl = $("#filterUsing");
    filterEl.css("visibility", "visible");
    var matchLow;
    var matchHigh;
    if (typeof (var2) == 'undefined') {
        filterEl.html(colText + " = " + var1);
        matchLow = var1;
        matchHigh = "";
    }
    else {
        filterEl.html(var1 + " ≤ " + colText + " ≤ " + var2);
        matchLow = var1;
        matchHigh = var2;
    }
    window.tableStore[tableElement].matchLow = matchLow;
    window.tableStore[tableElement].matchHigh = matchHigh;
}

// Determines order of strings and numbers
function CustomSort(a, b) {
    if (IsDecimal(a) && IsDecimal(b)) {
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

// Efficient method to find if object is an integer or decimal -- modified from https://stackoverflow.com/questions/18082/validate-decimal-numbers-in-javascript-isnumeric
function IsDecimal(obj) {
    if (typeof obj === 'undefined' || obj == "" || obj === null) {
        return true;
    }
    var realStringObj = obj && obj.toString();
    if (typeof obj != 'number') {
        obj = obj.replace(/,/g, "."); // Replaces all commas with decimal places if present
    }
    return !jQuery.isArray(obj) && (realStringObj - parseFloat(realStringObj) + 1) >= 0;
}

// Returns max decimal places of array
function DecPlaces(inArray) {
    var tempPlaces;
    var maxPlaces = 0;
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