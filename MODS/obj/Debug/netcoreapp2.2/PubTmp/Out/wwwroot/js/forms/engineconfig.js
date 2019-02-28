//js functions to make div hiding and showing work on enter menu
function showUpdate() {
	var update = document.getElementById("entermenu_update");
	var edit = document.getElementById("entermenu_edit");
	if (update.style.display === "none") {
		if (edit.style.display != "none") {
			$(edit).slideToggle(500);
			setTimeout(function () { edit.style.display = "none"; }, 500);
		}
		$(update).slideToggle(500);
		update.style.display = "block";
		$("html, body").animate({ scrollTop: $("#update").offset().top }, 500);	//slowly scroll down to show table
	} else {
		$(update).slideToggle(500);
		setTimeout(function() { update.style.display = "none"; }, 500);
	}
}
function showEdit() {
	var edit = document.getElementById("entermenu_edit");
	var update = document.getElementById("entermenu_update");
	var check = false;
	if (edit.style.display === "none") {
		if (update.style.display != "none") {
			$(update).slideToggle(500);
			setTimeout(function () { update.style.display = "none"; }, 500);
			check = true;
		}
		$(edit).slideToggle(500);
		edit.style.display = "block";
		if (check) {
			setTimeout(function () { $("html, body").animate({ scrollTop: $("#edit").offset().top }, 500); }, 500)
		} else {
			$("html, body").animate({ scrollTop: $("#edit").offset().top }, 500);
		}
	} else {
		$(edit).slideToggle(500);
		setTimeout(function () { edit.style.display = "none"; }, 500);
	}
}

//js functions (not jquery as jquery doesn't work in this instance) to change input type based on filter selection

var sortOrder = [];
for (var i = 0; i < 100; i++) {
	sortOrder[i] = 1;
}

function filterInput_hideall() {
	var container = document.getElementById('filter_value_container');
	if (container.style.display != 'none') {
		container.style.display = 'none';
	}
}
function filterInput_dropdown(column, tabletype) {
	//set dom elements based on table type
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
	//if hidden, unhide div
	if (container.style.display == 'none') {
		container.style.display = 'inline-block';
	}
	//if hidden, unhide dropdown
	if (dropdown.style.display != 'inline-block') {
		dropdown.style.display = 'inline-block';
	}
	//clear old options from dropdown
	for (var x = dropdown.options.length - 1; x >= 0; x--) {
		dropdown.remove(x)
	}
	//add new options to dropdown (from table)	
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

//js function to show and hide elements of boost system section on form
function boostNo(number) {
	for (var i = 1; i <= 4; i++) {
		if (i <= number) {
			//activate inputs
			$("#boost" + i + "heading").css({"color": "red"});
			$("#boost" + i + "type").prop("disabled", false);
		} else {
			//deactivate inputs and reset to original state
			//heading colour
			$("#boost" + i + "heading").css({ "color": "grey" });
			//radio buttons
			$("#boost" + i + "existing_pn_label").css({ "color": "grey" });
			$("#boost" + i + "new_pn_label").css({ "color": "grey" });
			$("#boost" + i + "existing_sn_label").css({ "color": "grey" });
			$("#boost" + i + "new_sn_label").css({ "color": "grey" });
			$("input:radio[name='boost" + i + "_pnchoice'][value='existing']").prop("checked", true);
			$("input:radio[name='boost" + i + "_snchoice'][value='existing']").prop("checked", true);
			boostNew("pn", "existing", i);
			boostNew("sn", "existing", i);
			$(".boost" + i + "_pnchoice_radio").prop("disabled", true);
			$(".boost" + i + "_snchoice_radio").prop("disabled", true);
			//type dropdown
			$("#boost" + i + "type option[value='Single Scroll Turbo']").prop("selected", true);
			//inputs
			$("#boost" + i + "type").prop("disabled", true);
			$("#boost" + i + "cust").html("");
			$("#boost" + i + "cust").prop("disabled", true);
			$("#boost" + i + "sn").html("");
			$("#boost" + i + "sn").prop("disabled", true);
			$("#boost" + i + "cust_text").val("");
			$("#boost" + i + "cust_text").prop("disabled", true);
			$("#boost" + i + "sn_text").val("");
			$("#boost" + i + "sn_text").prop("disabled", true);
		}
	}
}
function boostHide() {	//for aspiration selection dropdown
	var asp_value = $("#aspiration").val();
	if (asp_value == "NA") {
		$("#boost_selection_container").hide();
		//disable all inputs and reset to original state --> allows input validation to work properly
		$("input:radio[name='Boost_No.Number'][value='1']").prop("checked", true);
		$(".boost_radio").prop("disabled", true);
		boostNo(0);
	} else {
		$("#boost_selection_container").show();
		$(".boost_radio").prop("disabled", false);
		$("#boost1type").prop("disabled", false);
	}
}
function boostNew(type, value, number) {	//type = part no or serial no input, value = new or existing, number = boost unit no
	if (value == "new") {
		if (type == "pn") {
			//disable and hide dropdowns
			$("#boost" + number + "cust").prop("disabled", true);
			$("#boost" + number + "sn").prop("disabled", true);
			$("#boost" + number + "cust").prop("hidden", true);
			$("#boost" + number + "sn").prop("hidden", true);
			//set serial number input to new and disable option
			$("input:radio[name='boost" + number + "_snchoice'][value='new']").prop("checked", true);
			$(".boost" + number + "_snchoice_radio").prop("disabled", true);
			$("#boost" + number + "existing_sn_label").css({ "color": "grey" });
			$("#boost" + number + "new_sn_label").css({ "color": "grey" });
			//enable and show text inputs
			$("#boost" + number + "cust_text").prop("disabled", false);
			$("#boost" + number + "sn_text").prop("disabled", false);
			$("#boost" + number + "cust_text").prop("hidden", false);
			$("#boost" + number + "sn_text").prop("hidden", false);
		} else if (type == "sn") {
			$("#boost" + number + "sn").prop("disabled", true);
			$("#boost" + number + "sn").prop("hidden", true);
			$("#boost" + number + "sn_text").prop("disabled", false);
			$("#boost" + number + "sn_text").prop("hidden", false);
		}
	} else if (value == "existing") {
		if (type == "pn") {
			$("#boost" + number + "cust").prop("disabled", false);
			$("#boost" + number + "cust").prop("hidden", false);
			$("#boost" + number + "sn").prop("hidden", false);
			$("input:radio[name='boost" + number + "_snchoice'][value='existing']").prop("checked", true);
			$("#boost" + number + "cust_text").prop("disabled", true);
			$("#boost" + number + "sn_text").prop("disabled", true);
			$("#boost" + number + "cust_text").prop("hidden", true);
			$("#boost" + number + "sn_text").prop("hidden", true);
		} else if (type == "sn") {
			$("#boost" + number + "sn").prop("disabled", false);
			$("#boost" + number + "sn").prop("hidden", false);
			$("#boost" + number + "sn_text").prop("disabled", true);
			$("#boost" + number + "sn_text").prop("hidden", true);
		}
	}
}
function enableInputs() {	//enables all inputs on form which are both required and potentially disabled based on user input --> on form submit
							//ensures all required inputs will be validated --> alert user to fill them in if they haven't already
	$("#oiltype").prop("disabled", false);
	$("#oilgrade").prop("disabled", false);
	$("#cltratio").prop("disabled", false);
	//enable boost unit inputs as required
	var boost = $("input:radio[name='Boost_No.Number']:checked").val();
	for (var i = 1; i <= boost; i++) {
		if ($("input:radio[name='boost" + i + "_pnchoice']:checked").val() == "existing") {
			$("#boost" + i + "cust").prop("disabled", false);
			$("#boost" + i + "cust_text").prop("disabled", true);
		} else {
			$("#boost" + i + "cust_text").prop("disabled", false);
			$("#boost" + i + "cust").prop("disabled", true);
		}
		if ($("input:radio[name='boost" + i + "_snchoice']:checked").val() == "existing") {
			$("#boost" + i + "sn").prop("disabled", false);
			$("#boost" + i + "sn_text").prop("disabled", true);
		} else {
			$("#boost" + i + "sn_text").prop("disabled", false);
			$("#boost" + i + "sn").prop("disabled", true);
		}
		//open accordions
	}
}

//function to make sure all data gets loaded into the right places/form settings are set correctly on page load
function engineConfigPageLoad(iBoost, formType) {
	accordionmenu(0);
	if (formType == "upd" || formType == "edt") {
		accordionmenu(1);
		if (iBoost > 0) {
			//set dropdown
			$("#aspiration option[value='FI']").prop("selected", true);
			//show boost menu
			boostHide();
			accordionmenu(2);
			//enable as many options as required
			$("input:radio[name='Boost_No.Number'][value=" + iBoost + "]").prop("checked", true);
			boostNo(iBoost);
			//fill in menu options
			for (var i = 1; i <= iBoost; i++) {
				boostNew("existing", iBoost);
				conditionalDropDown('boostcust', 'boosttype', null, i, true);
				switch (i) {	//i love javascript also i cry myself to sleep at night
					case 1:
						setTimeout(function () {	//not sure why it's not working like the others --> need to add this timeout (and the case statement...) to make loading data work properly
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 1, true);
						}, 200);
						break;
					case 2:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 2, true);
						}, 200);
						break;
					case 3:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 3, true);
						}, 200);
						break;
					case 4:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 4, true);
						}, 200);
						break;
				}
			}
		}
		//fill conditional dropdown menus for oil + coolant
		conditionalDropDown('oiltype', 'oilman', null, 0)
		$("body").on("DOMSubtreeModified", "#oiltype", function () {
			conditionalDropDown('oilgrade', 'oilman', 'oiltype', 0)
		});
		conditionalDropDown('cltratio', 'clttype', null, 0)
		//calculate engine capacity
		capacityCalculated();
	}
}
function capacityCalculated() {
	var bore = $("#bore").val();
	var stroke = $("#stroke").val();
	var cylinders = $("#cylinders").val();
	if (bore > 0 && stroke > 0 && cylinders > 0) {
		var capacity = (Math.PI * Math.pow((bore / 2), 2) * stroke * cylinders) * 0.001;
		capacity = capacity.toFixed(1);
		$("#capacitycalculated").val(capacity); 
	}
}