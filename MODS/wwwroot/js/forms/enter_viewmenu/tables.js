//functions to make entermenu/viewmenu table filtering work

function filterInput_hideall(target) {
	var container = document.getElementById(target);
	if (container.style.display != 'none') {
		container.style.display = 'none';
	}
}
function filterInput_dropdown(column, tabletype) {
	//function allows user to filter a table based on the values contained in a given column of the table
	//actually applying filters to sql tables when they load, and storing/stacking filters, is handled by server-side functions
	
	//set dom elements based on table type --> try to use ids already listed here instead of adding more cases --> css will also apply
	switch (tabletype) {
		case "Viewmenu":
			var container = document.getElementById('viewmenu_filter_value_container');
			var dropdown = document.getElementById('viewmenu_filter_value_select');
			var table = document.getElementById('viewmenu_table');
			break;
		case "Entermenu Update":
			var container = document.getElementById('entermenu_updatefilter_value_container');
			var dropdown = document.getElementById('entermenu_updatefilter_value_select');
			var table = document.getElementById('entermenu_updatetable');
			break;
		case "Entermenu Edit":
			var container = document.getElementById('entermenu_editfilter_value_container');
			var dropdown = document.getElementById('entermenu_editfilter_value_select');
			var table = document.getElementById('entermenu_edittable');
			break;
	}
	//if hidden, unhide div containing dropdowns
	if (container.style.display == 'none') {
		container.style.display = 'inline-block';
	}
	//if hidden, unhide dropdown box itself
	if (dropdown.style.display != 'inline-block') {
		dropdown.style.display = 'inline-block';
	}
	//clear old options from dropdown
	for (var x = dropdown.options.length - 1; x >= 0; x--) {
		dropdown.remove(x)
	}
	//add new options to dropdown (from table) --> value selected by user is sent to server when form is submitted, used to build sql query for table
	var options = [];
	var i = 0;
	for (var r = 1, n = table.rows.length; r < n; r++) {	//start at row 1 to avoid header row (0)
		//window.alert(table.rows[r].cells[column].innerHTML);
		var value = table.rows[r].cells[column].innerHTML;
		//check if value is already displayed
		if (arrayContains(options, value) != true) {
			//if not, add to array
			options[i] = value;
			i++;
		}
	}
	//sort array in numerical/alphabetical order
	options.sort(naturalCompare);
	for (var u = 0; u < options.length; u++) {
		//create dropdown option
		var valueOption = document.createElement('option');
		valueOption.text = options[u];
		valueOption.value = options[u];
		dropdown.add(valueOption);
	}
}

//extra functions to make filtering work
function arrayContains(array, value) {
	//check if array co
	var i = array.length;
	while (i--) {
		if (array[i] === value) {
			return true;
		}
	}
	return false;
}
function naturalCompare(a, b) { //sort arrays of numbers or strings using regular expressions --> no, i don't know how it works either
	var ax = [], bx = [];
	a.replace(/(\d+)|(\D+)/g, function (_, $1, $2) { ax.push([$1 || Infinity, $2 || ""]) });
	b.replace(/(\d+)|(\D+)/g, function (_, $1, $2) { bx.push([$1 || Infinity, $2 || ""]) });
	while (ax.length && bx.length) {
		var an = ax.shift();
		var bn = bx.shift();
		var nn = (an[0] - bn[0]) || an[1].localeCompare(bn[1]);
		if (nn) return nn;
	}
	return ax.length - bx.length;
}