//static listeners
function tableListeners(tableType) {
	//##### accordion menus #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
	switch (tableType) {
		case "edit":
		case "update":
			$("#fS_" + tableType + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', null);
				accordionMenu(n = (tableType != "edit") ? 0 : 1);
			});
			$("#fS_" + tableType + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', null);
				accordionMenu(n = (tableType != "edit") ? 0 : 1);
			});
			break;
		case "single":
		default:
			$("#fS_" + tableType + "SortSubmit").on("click", function () {
				tableFilterSort('sort', null);
				accordionMenu(0);
			});
			$("#fS_" + tableType + "SortReset").on("click", function () {
				tableFilterSort('resetSort', null);
				accordionMenu(0);
			});
			$("#fS_" + tableType + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', null);
				accordionMenu(1);
			});
			$("#fS_" + tableType + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', null);
				accordionMenu(1);
			});
			break;
	}
	//##### filter radio buttons #####
	$("#" + tableType + "Filter").on("click", "#" + tableType + "Default", function () {
		filterDropDownHide(tableType);
	});
}

//function to generate sort/filter options
function generateSortFilter(tableType, sort) {
	if (sort === undefined) {
		sort = false;
	}
	//get table element
	var table = $("#" + tableType + "Table")[0];
	//get sort and filter div inner html
	if (sort == true) {
		var sortHtml = $("#" + tableType + "Sort").html();
	}
	var filterHtml = $("#" + tableType + "Filter").html();
	for (var i = 0; i < table.rows[0].cells.length; i++) {
		//get value
		var header = table.rows[0].cells[i].innerHTML;
		//add html and set
		if (sort == true) {
			sortHtml += "<label><input class=\"filterSortRadio\" name=\"Sort_Inputs.Type\" type=\"radio\" value=\"" + header + "\" />" + header + "</label><br />";
			$("#" + tableType + "Sort").html(sortHtml);
		}
		filterHtml += "<label><input class=\"filterSortRadio\" id=\"" + tableType + header.replace(" ", "") + "\" name=\"Filter_Inputs.Type\" type=\"radio\" value=\"" + header + "\" />" + header + "</label > <br />";
		$("#" + tableType + "Filter").html(filterHtml);		
	}
	setTimeout(function () {
		for (var i = 0; i < table.rows[0].cells.length; i++) {
			//add listener for (filter) radio buttons
			var header = table.rows[0].cells[i].innerHTML;
			let j = i;
			$("#" + tableType + "Filter").on("click", "#" + tableType + header.replace(" ", ""), function () {
				filterDropDown(j, tableType);
			});
		}
	}, 1000);
}

//function to show filter dropdown
function filterDropDown(columnNo, tableType) {
	//set dom elements based on table type --> try to use ids already listed here instead of adding more cases --> css will also apply
	var container = document.getElementById('fS_' + tableType);
	var dropdown = document.getElementById('fS_' + tableType + 'Select');
	var table = document.getElementById(tableType + 'Table');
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
		var value = table.rows[r].cells[columnNo].innerHTML;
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
function filterDropDownHide(tableType) {
	var container = document.getElementById("fS_" + tableType);
	if (container.style.display != 'none') {
		container.style.display = 'none';
	}
}

//filtering functions
function arrayContains(array, value) {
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