// 

// Inputs:  - Table element ID, 

function tableSort(elementId) {
    var tabEl, rows, cell, rowsNotSelected, i, txtValue;
    // Set element
    var tabEl = document.getElementById(elementId);
    var rows = tabEl.rows;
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
            };
        }(rows[i]);
    }
}