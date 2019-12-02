// Highlight row on click

// Include in page
// Inputs:  - Table element ID

function tableRowHighlighter(elementId) {
    var tabEl, rows, rowsNotSelected, i;
    // Set element
    tabEl = document.getElementById(elementId);
    rows = tabEl.rows;
    // Row click handler (plotData)
    for (i = 1; i < rows.length; i++) {
        rows[i].onclick = function () {
            return function () {
                rowsNotSelected = tabEl.getElementsByTagName('tr');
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