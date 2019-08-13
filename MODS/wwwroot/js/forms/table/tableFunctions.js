//static listeners
function tableListeners(tableName) {
    if (tableName == "single" || tableName == "edit" || tableName == "view") {	//to prevent two listeners getting attached to the same event
		//##### accordion menus #####
		for (var i = 0; i <= 1; i++) {
			var accordion = $(".accordionButton").eq(i);
			let j = i;
			$(accordion).on("click", function () { accordionMenu(j) });
		}
	}
	//##### submit/reset buttons #####
	switch (tableName) {
		case "edit":
	    case "update":
	    case "view":
			$("#fS_" + tableName + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', tableName);
				accordionMenu(n = (tableName != "edit") ? 0 : 1);
			});
			$("#fS_" + tableName + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', tableName);
				accordionMenu(n = (tableName != "edit") ? 0 : 1);
			});
			break;
		case "single":
		default:
			$("#fS_" + tableName + "SortSubmit").on("click", function () {
				tableFilterSort('sort', tableName);
				accordionMenu(0);
			});
			$("#fS_" + tableName + "SortReset").on("click", function () {
				tableFilterSort('resetSort', tableName);
				accordionMenu(0);
			});
			$("#fS_" + tableName + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', tableName);
				accordionMenu(1);
			});
			$("#fS_" + tableName + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', tableName);
				accordionMenu(1);
			});
			break;
	}
	//##### filter radio buttons #####
	$("#" + tableName + "Filter").on("click", "#" + tableName + "Default", function () {
		filterDropDownHide(tableName);
	});
}

function tableListenersOilCoolant() {
	$("#editButton").on("click", function () {
		showEditOnly();
	});

	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}

	$("#fS_editFilterSubmit").on("click", function () {
		tableFilterSort('filter', "edit");
		accordionMenu(0);
	});
	$("#fS_editFilterReset").on("click", function () {
		tableFilterSort('resetFilter', "edit");
		accordionMenu(0);
	});

	$("#editFilter").on("click", "#editDefault", function () {
		filterDropDownHide("edit");
	});
};

//function to generate sort/filter options
function generateSortFilter(tableName, sort) {
	if (sort === undefined) {
		sort = false;
	}
	//get table element
	var table = $("#" + tableName + "Table")[0];
	//get sort and filter div inner html
	if (sort == true) {
		var sortHtml = $("#" + tableName + "Sort").html();
	}
	var filterHtml = $("#" + tableName + "Filter").html();
	for (var i = 0; i < table.rows[0].cells.length; i++) {
		//get value
		var header = table.rows[0].cells[i].innerHTML;
		if (header != "Link") {
		    //remove % signs
		    //header = header.replace("%", "PCT");
			//add html and set
			if (sort == true) {
				sortHtml += "<label><input class=\"filterSortRadio\" name=\"" + tableName + "SortInputs\" type=\"radio\" value=\"" + header + "\" />" + header + "</label><br />";
				$("#" + tableName + "Sort").html(sortHtml);
			}
			filterHtml += "<label><input class=\"filterSortRadio\" id=\"" + tableName + header.replace(/ /g, "") + "\" name=\"" + tableName + "FilterInputs\" type=\"radio\" value=\"" + header + "\" />" + header.replace(/^ /, "") + "</label > <br />";
			$("#" + tableName + "Filter").html(filterHtml);	
		}
	}
	//add listeners to the (filtering) radio buttons to make dropdowns appear/change dropdown values
	setTimeout(function () {
		for (var i = 0; i < table.rows[0].cells.length; i++) {
			//add listener for (filter) radio buttons
		    var header = table.rows[0].cells[i].innerHTML;
		    header = header.replace("%", "PCT");
			let j = i;
			$("#" + tableName + "Filter").on("click", "#" + tableName + header.replace(/ /g, ""), function () {
				filterDropDown(j, tableName);
			});
		}
	}, 1000);

	//add listeners to the table headers such that you can sort table by clicking on them
	addHeaderListeners(tableName, "ASC");
}

//add table listeners
function addHeaderListeners(tableName) {
	var table = $("#" + tableName + "Table")[0];
	for (var i = 0; i < table.rows[0].cells.length; i++) {
		let j = i;
		$(table.rows[0].cells[j]).on("click", function () {
			//sort the table
			tableFilterSort('sort', tableName, $(this).html());
		});
	}
}

//function to show filter dropdown
function filterDropDown(columnNo, tableName) {
	//set dom elements based on table type --> try to use ids already listed here instead of adding more cases --> css will also apply
	var container = document.getElementById('fS_' + tableName);
	var dropdown = document.getElementById('fS_' + tableName + 'Select');
	var table = document.getElementById(tableName + 'Table');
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
function filterDropDownHide(tableName) {
	var container = document.getElementById("fS_" + tableName);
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