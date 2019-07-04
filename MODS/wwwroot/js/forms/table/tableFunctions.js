//add functions for table sorting and filtering inc. listeners
//function to generate sort/filter options
function generateSortFilter() {
	//get table element
	var table = $("#dataViewerTable")[0];
	//get table headers
	var headerList = [];
	for (var i = 0; i < table.rows[0].cells.length; i++) {
		headerList.push(table.rows[0].cells[i].innerHTML);
	}
	//get sort and filter divs and inner html
	//add radio buttons to div html (ADD not REPLACE)
	//add listener
}