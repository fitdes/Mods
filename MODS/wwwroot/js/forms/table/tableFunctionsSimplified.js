// Various features to allow interaction with html tables

// Store variables to recall sort order here:
var colSortOrder;

// Puts functions onto the headers for sorting and the rows for a custom event - in this case plotting residency data
function AddClickHandlers(tabEl) {
    var rows = tabEl.rows;
    // Header sort click handler
    var headCells = rows[0].getElementsByTagName('th');
    for (var i = 0; i < headCells.length; i++) {
        headCells[i].onclick = function () {
            return function () {
                var id = this.innerHTML;
                var col = this.cellIndex;
                //    alert('Header:' + id);
                TableSort(tabEl, col);
            };
        }(headCells[i]);
    }
    // Row plot click handler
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

                //if (x.innerHTML.toLowerCase() > y.innerHTML.toLowerCase()) {
                //    shouldSwitch = true;
                //    break;
                //}
            }
            else {
                if (CustomSort(yInner, xInner)) {
                    shouldSwitch = true;
                    break;
                }
                //if (x.innerHTML.toLowerCase() < y.innerHTML.toLowerCase()) {
                //    shouldSwitch = true;
                //    break;
                //}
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

function CustomSort(a, b) {
    // Determines order of strings and numbers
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

function isDecimal(n) {
    if (n == "") {
        return false;
    }

    var strCheck = "0123456789";
    var strDecCheck = "0123456789.";
    var i;

    for (i in n) {
        if (strCheck.indexOf(n[i]) > -1) {
            return true;
        }
        else {
            if (strDecCheck.indexOf(n[i]) > -1) {
                return true;
            }
            else {
                return false;
            }
        }
    }
}