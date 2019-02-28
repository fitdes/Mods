//js functions controlling behaviour of engine configuration form (only the form, not enter/viewmenu) ...
//... during page runtime

//includes both normal js functions and ajax calls to c# handler methods

//ajax call to function to make dropdown box html for conditional dropdowns
function conditionalDropDown(target, cond1, cond2, iboost, load = false) {
	//get target and conditions
	var cond1_element;
	var cond1_value;
	var cond2_element;
	var cond2_value;
	var target_element;
	switch (target) {
		case "boostcust":
			cond1_element = document.getElementById("boost" + iboost + "type");
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			//cond2 null
			target_element = document.getElementById("boost" + iboost + "cust");
			break;
		case "boostsn":
			cond1_element = document.getElementById("boost" + iboost + "type");
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			cond2_element = document.getElementById("boost" + iboost + "cust");
			cond2_value = $(cond2_element).val();
			target_element = document.getElementById("boost" + iboost + "sn");
			break;
		default:
			cond1_element = document.getElementById(cond1);
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			if (cond2 != null) {
				cond2_element = cond2_element = document.getElementById(cond2);
				cond2_value = cond2_element.options[cond2_element.selectedIndex].text;
			} else {
				cond2_value = null;
			}
			target_element = document.getElementById(target);
			break;
	}
	var maximum_boostno = $("input:radio[name='Boost_No.Number']:checked").val()
	//ajax call vars
	var pathname = window.location.pathname;
	var handler = "?handler=ConditionalDD";
	var actionpath = pathname + handler;
	//jquery ajax call
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'GET',
		//data as { parameter: value }
		data: {
			type: target,	//make sure target value (html element id of target) is same as switch/case statement value on server side
			condition1: cond1_value,
			condition2: cond2_value,
			boostno: iboost,
			maxboost: maximum_boostno,
			loadbool: load
		},
		//send verification token
		beforeSend: function (xhr) {
			xhr.setRequestHeader("XSRF-TOKEN",
				$('input:hidden[name="__RequestVerificationToken"]').val());
		},
		success: function (data) {
			//set data as html (even if null --> no options)
			target_element.removeAttribute("disabled");
			$(target_element).html(data);
			target_element.activate;
			switch (target) {	//ensure inputs depending on output of null dropdowns are cleared too, enable menu options as required
				case "oiltype":
					document.getElementById("oilgrade").innerHTML = null;
					break;
				case "boostcust":
					$("input:radio[name='boost" + iboost + "_pnchoice'][value='existing']").prop("checked", true);
					boostNew("pn", "existing", iboost);
					$(".boost" + iboost + "_pnchoice_radio").prop("disabled", false);
					$("#boost" + iboost + "existing_pn_label").css({ "color": "black" });
					$("#boost" + iboost + "new_pn_label").css({ "color": "black" });
					document.getElementById("boost" + iboost + "sn").innerHTML = null;
					break;
				case "boostsn":
					$("input:radio[name='boost" + iboost + "_snchoice'][value='existing']").prop("checked", true);
					boostNew("sn", "existing", iboost);
					$(".boost" + iboost + "_snchoice_radio").prop("disabled", false);
					$("#boost" + iboost + "existing_sn_label").css({ "color": "black" });
					$("#boost" + iboost + "new_sn_label").css({ "color": "black" });
					break;
				default:
					break;
			}
		},
		error: function () {
			alert("AJAX Request Failed, Contact Support");
		}
	});
}

//function to make sure all data gets loaded into the right places/form settings are set correctly on page load
function engineConfigPageLoad(iBoost, formType) {
	accordionmenu(0);
	boostNo(1, true);
	if (formType == "upd" || formType == "edt") {
		if (iBoost > 0) {
			//set dropdown
			$("#aspiration option[value='FI']").prop("selected", true);
			//show boost menu
			boostHide();
			//enable as many options as required
			$("input:radio[name='Boost_No.Number'][value=" + iBoost + "]").prop("checked", true);
			boostNo(iBoost);
			//fill in menu options
			for (var i = 1; i <= iBoost; i++) {
				boostNew("existing", iBoost);
				conditionalDropDown('boostcust', 'boosttype', null, i, true);
				switch (i) {	//i love javascript also i cry myself to sleep at night --> doesn't work without case statement (why)
					case 1:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 1, true);
						}, 500);
						break;
					case 2:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 2, true);
						}, 500);
						break;
					case 3:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 3, true);
						}, 500);
						break;
					case 4:
						setTimeout(function () {
							conditionalDropDown('boostsn', 'boosttype', 'boostcust', 4, true);
						}, 500);
						break;
				}
			}
		}
		//fill conditional dropdown menus for oil + coolant
		conditionalDropDown('oiltype', 'oilman', null, 0)
		setTimeout(function () {	//use settimeout to give html some time to update --> it's supposed to be instantaneous but of course it doesn't work like that
			conditionalDropDown('oilgrade', 'oilman', 'oiltype', 0);
		}, 500);
		conditionalDropDown('cltratio', 'clttype', null, 0)
		//calculate engine capacity
		capacityCalculated();
	}
}

//functions to make boost unit section of form work properly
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
//js function to show and hide elements of boost system section on form
function boostNo(number, load = false) {	//optional load input --> avoids clearing location inputs on load
	for (var i = 1; i <= 4; i++) {
		if (i <= number) {
			//activate inputs
			$("#boost" + i + "heading").css({ "color": "red" });
			$("#boost" + i + "type").prop("disabled", false);
			$("#boost" + i + "loc").prop("disabled", false);
			$("#boost" + i + "cust_red").css({ "color": "red" });
			$("#boost" + i + "sn_red").css({ "color": "red" });
			$(".boost" + i + "asterisk").css({ "color": "red" });
		} else {
			//deactivate inputs and reset to original state
			//heading colour
			$("#boost" + i + "heading").css({ "color": "grey" });
			//radio buttons --> colour changes etc. reversed when dropdowns selected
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
			$("#boost" + i + "sn_text").val("");
			$("#boost" + i + "sn_text").prop("disabled", true);
			//location
			if (!load) {	//calling boostNo(1) as part of update/edit page load clears location for i > 1, so avoid on load
				$("#boost" + i + "loc").val("");
			}
			$("#boost" + i + "loc").prop("disabled", true);
			//"enter x first" labels
			$("#boost" + i + "cust_red").css({ "color": "grey" });
			$("#boost" + i + "sn_red").css({ "color": "grey" });
			$(".boost" + i + "asterisk").css({ "color": "grey" });
		}
	}
}
function boostNew(value, number) {	//script to hide/show form elements when user selects new or existing boost unit
	if (value == "new") {
		//clear inputs
		$("#boost" + number + "cust").html("");
		$("#boost" + number + "sn").html("");
		$("#boost" + number + "loc").val("");
		//disable inputs
		$("#boost" + number + "cust").prop("disabled", true);
		$("#boost" + number + "sn").prop("disabled", true);
		$("#boost" + number + "loc").prop("disabled", true);
		//hide inputs
		$("#boost" + number + "cust").prop("hidden", true);
		$("#boost" + number + "sn").prop("hidden", true);
		$("#boost" + number + "sn_label").prop("hidden", true);
		$("#boost" + number + "loc").prop("hidden", true);
		$("#boost" + number + "loc_label").prop("hidden", true);
		//show link
		$("#boost" + number + "cust_text").prop("hidden", false);
	} else if (value == "existing") {
		$("#boost" + number + "loc").prop("disabled", false);
		$("#boost" + number + "cust").prop("hidden", false);
		$("#boost" + number + "sn").prop("hidden", false);
		$("#boost" + number + "sn_label").prop("hidden", false);
		$("#boost" + number + "loc").prop("hidden", false);
		$("#boost" + number + "loc_label").prop("hidden", false);
		$("#boost" + number + "cust_text").prop("hidden", true);
	}
}

//function to calculate engine capacity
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

//function to enable all inputs on form submit so that validation can be applied to them
function enableInputs() {	//enables all inputs on form which are both required and potentially disabled based on user input --> on form submit
	//ensures all required inputs will be validated --> alert user to fill them in if they haven't already

	//open accordion menus if not already open
	var accordion_panels = document.querySelectorAll(".accordion_panel:not(.accordion_panel_active)")
	var accordion_buttons = document.querySelectorAll(".accordion_button:not(.accordion_button_active)")
	for (var i = 0; i < accordion_panels.length; i++) {
		accordion_panels[i].classList.toggle("accordion_panel_active");
		accordion_panels[i].style.maxHeight = accordion_panels[i].scrollHeight + 20 + "px";
		accordion_buttons[i].classList.toggle("accordion_button_active");
	}
	//enable inputs
	$("#oiltype").prop("disabled", false);
	$("#oilgrade").prop("disabled", false);
	$("#cltratio").prop("disabled", false);

	//enable boost unit inputs as required
	if ($("#aspiration").val() == "FI") {	//if aspiration != NA
		var boost = $("input:radio[name='Boost_No.Number']:checked").val();
		for (var i = 1; i <= boost; i++) {
			$("#boost" + i + "cust").prop("disabled", false);
			$("#boost" + i + "sn").prop("disabled", false);
			$("#boost" + i + "loc").prop("disabled", false);
		}
	}
	else {	//if aspiration = NA, disable all
		for (var i = 1; i <= 4; i++) {
			$("#boost" + i + "type").prop("disabled", true);
			$("#boost" + i + "cust").prop("disabled", true);
			$("#boost" + i + "sn").prop("disabled", true);
			$("#boost" + i + "loc").prop("disabled", true);
		}
	}
}