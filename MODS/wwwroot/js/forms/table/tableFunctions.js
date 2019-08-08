//static listeners
function tableListeners(editUpdate) {
    if (editUpdate == "single" || editUpdate == "edit" || editUpdate == "view") {	//to prevent two listeners getting attached to the same event
		//##### accordion menus #####
		for (var i = 0; i <= 1; i++) {
			var accordion = $(".accordionButton").eq(i);
			let j = i;
			$(accordion).on("click", function () { accordionMenu(j) });
		}
	}
	//##### submit/reset buttons #####
	switch (editUpdate) {
		case "edit":
	    case "update":
	    case "view":
			$("#fS_" + editUpdate + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', editUpdate);
				accordionMenu(n = (editUpdate != "edit") ? 0 : 1);
			});
			$("#fS_" + editUpdate + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', editUpdate);
				accordionMenu(n = (editUpdate != "edit") ? 0 : 1);
			});
			break;
		case "single":
		default:
			$("#fS_" + editUpdate + "SortSubmit").on("click", function () {
				tableFilterSort('sort', editUpdate);
				accordionMenu(0);
			});
			$("#fS_" + editUpdate + "SortReset").on("click", function () {
				tableFilterSort('resetSort', editUpdate);
				accordionMenu(0);
			});
			$("#fS_" + editUpdate + "FilterSubmit").on("click", function () {
				tableFilterSort('filter', editUpdate);
				accordionMenu(1);
			});
			$("#fS_" + editUpdate + "FilterReset").on("click", function () {
				tableFilterSort('resetFilter', editUpdate);
				accordionMenu(1);
			});
			break;
	}
	//##### filter radio buttons #####
	$("#" + editUpdate + "Filter").on("click", "#" + editUpdate + "Default", function () {
		filterDropDownHide(editUpdate);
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
function generateSortFilter(editUpdate, sort) {
	if (sort === undefined) {
		sort = false;
	}
	//get table element
	var table = $("#" + editUpdate + "Table")[0];
	//get sort and filter div inner html
	if (sort == true) {
		var sortHtml = $("#" + editUpdate + "Sort").html();
	}
	var filterHtml = $("#" + editUpdate + "Filter").html();
	for (var i = 0; i < table.rows[0].cells.length; i++) {
		//get value
		var header = table.rows[0].cells[i].innerHTML;
		if (header != "Link") {
		    //remove % signs
		    //header = header.replace("%", "PCT");
			//add html and set
			if (sort == true) {
				sortHtml += "<label><input class=\"filterSortRadio\" name=\"" + editUpdate + "SortInputs\" type=\"radio\" value=\"" + header + "\" />" + header + "</label><br />";
				$("#" + editUpdate + "Sort").html(sortHtml);
			}
			filterHtml += "<label><input class=\"filterSortRadio\" id=\"" + editUpdate + header.replace(/ /g, "") + "\" name=\"" + editUpdate + "FilterInputs\" type=\"radio\" value=\"" + header + "\" />" + header.replace(/^ /, "") + "</label > <br />";
			$("#" + editUpdate + "Filter").html(filterHtml);	
		}
	}
	//add listeners to the (filtering) radio buttons to make dropdowns appear/change dropdown values
	setTimeout(function () {
		for (var i = 0; i < table.rows[0].cells.length; i++) {
			//add listener for (filter) radio buttons
		    var header = table.rows[0].cells[i].innerHTML;
		    header = header.replace("%", "PCT");
			let j = i;
			$("#" + editUpdate + "Filter").on("click", "#" + editUpdate + header.replace(/ /g, ""), function () {
				filterDropDown(j, editUpdate);
			});
		}
	}, 1000);
}

//function to show filter dropdown
function filterDropDown(columnNo, editUpdate) {
	//set dom elements based on table type --> try to use ids already listed here instead of adding more cases --> css will also apply
	var container = document.getElementById('fS_' + editUpdate);
	var dropdown = document.getElementById('fS_' + editUpdate + 'Select');
	var table = document.getElementById(editUpdate + 'Table');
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
function filterDropDownHide(editUpdate) {
	var container = document.getElementById("fS_" + editUpdate);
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