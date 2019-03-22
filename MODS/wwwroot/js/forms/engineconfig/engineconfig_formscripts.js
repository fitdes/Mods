//js functions controlling behaviour of engine configuration form (only the form, not enter/viewmenu) during page runtime

//ajax call to function to make dropdown box html for conditional dropdowns
function conditionalDropDown(formArea, target, condition1, condition2, componentNo) {
	//get target and conditions
	var condition1Element;
	var condition1Value;
	var condition2Element;
	var condition2Value;
	var targetElement;
	var maxComponentNo = 0;
	switch (formArea) {	//special cases
		case "boost":
			maxComponentNo = $("input:radio[name='Turbo_Count.Count']:checked").val()
			switch (target) {
				case "boostcust":
					condition1Element = document.getElementById("boost" + componentNo + "type");
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					targetElement = document.getElementById("boost" + componentNo + "cust");
					break;
				case "boostsn":
					condition1Element = document.getElementById("boost" + componentNo + "type");
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					condition2Element = document.getElementById("boost" + componentNo + "cust");
					condition2Value = $(condition2Element).val();
					targetElement = document.getElementById("boost" + componentNo + "sn");
					break;
				default:
					condition1Element = document.getElementById(condition1);
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					if (condition2 != null) {
						condition2Element = condition2Element = document.getElementById(condition2);
						condition2Value = condition2Element.options[condition2Element.selectedIndex].text;
					} else {
						condition2Value = null;
					}
					targetElement = document.getElementById(target);
					break;
			}
			break;
		case "cam":
			maxComponentNo = $("input:radio[name='Cam_Count.Count']:checked").val()
			switch (target) {
				case "camsn":
					condition1Element = document.getElementById("cam" + componentNo + "type");
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					targetElement = document.getElementById("cam" + componentNo + "sn");
					break;
				default:
					condition1Element = document.getElementById(condition1);
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					if (condition2 != null) {
						condition2Element = condition2Element = document.getElementById(condition2);
						condition2Value = condition2Element.options[condition2Element.selectedIndex].text;
					} else {
						condition2Value = null;
					}
					targetElement = document.getElementById(target);
					break;
			}
			break;
		case "inj":
			var cylNo = $("#cylinders").val();
			var perCyl = $("input:radio[name='Inj_ConfigData.PerCylinder']:checked").val();
			if (!cylNo) {
				maxComponentNo = perCyl;	//perCyl set on load so it always has a value when componentNo is called
			} else {
				maxComponentNo = cylNo * perCyl;
			}
			switch (target) {
				case "injsn":
					condition1Element = document.getElementById("inj_type");
					condition1Value = condition1Element.options[condition1Element.selectedIndex].value;
					targetElement = document.getElementById("inj" + componentNo + "sn");
					break;
				default:
					condition1Element = document.getElementById(condition1);
					condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
					if (condition2 != null) {
						condition2Element = condition2Element = document.getElementById(condition2);
						condition2Value = condition2Element.options[condition2Element.selectedIndex].text;
					} else {
						condition2Value = null;
					}
					targetElement = document.getElementById(target);
					break;
			}
			break;
		default:
			condition1Element = document.getElementById(condition1);
			condition1Value = condition1Element.options[condition1Element.selectedIndex].text;
			if (condition2 != null) {
				condition2Element = condition2Element = document.getElementById(condition2);
				condition2Value = condition2Element.options[condition2Element.selectedIndex].text;
			} else {
				condition2Value = null;
			}
			targetElement = document.getElementById(target);
			break;
	}
	//ajax call vars
	var pathname = window.location.pathname;
	var handler = "?handler=ConditionalDropDown";
	var actionpath = pathname + handler;
	//jquery ajax call
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'POST',
		headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
		//data as { parameter: value }
		data: {
			type: target,	//make sure target value (html element id of target) is same as switch/case statement value on server side
			condition1: condition1Value,
			condition2: condition2Value,
			componentNo: componentNo,
			maxComponentNo: maxComponentNo
		},
		success: function (data) {
			//set data as html (even if null --> no options)
			targetElement.removeAttribute("disabled");
			$(targetElement).html(data);
			targetElement.activate;
			switch (formArea) {
				case "engineData":
					switch (target) {	//ensure inputs depending on output of null dropdowns are cleared too, enable menu options as required
						case "oiltype":
							document.getElementById("oilgrade").innerHTML = null;
							break;
						default:
							break;
					}
					break;
				case "boost":
					switch (target) {
						case "boostcust":
							$("input:radio[name='boost" + componentNo + "_pnchoice'][value='existing']").prop("checked", true);
							componentNew("boost", componentNo, "existing");
							$(".boost" + componentNo + "_pnchoice_radio").prop("disabled", false);
							$("#boost" + componentNo + "existing_pn_label").css({ "color": "black" });
							$("#boost" + componentNo + "new_pn_label").css({ "color": "black" });
							document.getElementById("boost" + componentNo + "sn").innerHTML = null;
							break;
						default:
							break;
					}
					break;
				case "cam":
					switch (target) {
						case 'camsn':
							$("input:radio[name='cam" + componentNo + "_snchoice'][value='existing']").prop("checked", true);
							componentNew("cam", componentNo, "existing");
							$(".cam" + componentNo + "_snchoice_radio").prop("disabled", false);
							$("#cam" + componentNo + "existing_sn_label").css({ "color": "black" });
							$("#cam" + componentNo + "new_sn_label").css({ "color": "black" });
							break;
						default:
							break;
					}
					break;
				case "inj":
					switch (target) {
						case "injsn":
							$("input:radio[name='inj" + componentNo + "_snchoice'][value='existing']").prop("checked", true);
							componentNew("inj", componentNo, "existing");
							$(".inj" + componentNo + "_snchoice_radio").prop("disabled", false);
							$("#inj" + componentNo + "existing_sn_label").css({ "color": "black" });
							$("#inj" + componentNo + "new_sn_label").css({ "color": "black" });
							break;
						default:
							break;
					}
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
function engineConfigPageLoad(boostNo, camNo, headNo, injNo, pistNo, formType) {	//add extra parameters for injectorNo etc.
	accordionmenu(0);
	if (formType == "upd" || formType == "edt") {
		//turbo data
		if (boostNo > 0) {
			//enable as many options as required
			$("input:radio[name='Turbo_Count.Count'][value=" + boostNo + "]").prop("checked", true);
			//fill in menu options
			for (var i = 1; i <= boostNo; i++) {
				componentNew("boost", boostNo, "existing");
				conditionalDropDown('boost', 'boostcust', 'boosttype', null, i);
				switch (i) {	//doesn't work outside of case statement????
					case 1:
						setTimeout(function () {
							conditionalDropDown('boost', 'boostsn', 'boosttype', 'boostcust', 1);
						}, 500);
						break;
					case 2:
						setTimeout(function () {
							conditionalDropDown('boost', 'boostsn', 'boosttype', 'boostcust', 2);
						}, 500);
						break;
					case 3:
						setTimeout(function () {
							conditionalDropDown('boost', 'boostsn', 'boosttype', 'boostcust', 3);
						}, 500);
						break;
					case 4:
						setTimeout(function () {
							conditionalDropDown('boost', 'boostsn', 'boosttype', 'boostcust', 4);
						}, 500);
						break;
				}
			}
			componentNo('boost', boostNo, true);	//disables inputs which aren't required
		} else {
			componentNo('boost', 0, false);
		}
		//cam data
		if (camNo > 0) {
			$("input:radio[name='Cam_Count.Count'][value=" + camNo + "]").prop("checked", true);
			for (var i = 1; i <= camNo; i++) {
				componentNew("cam", camNo, "existing");
				conditionalDropDown('cam', 'camsn', 'camtype', null, i);	//only one dropdown for cam
			}
			componentNo('cam', camNo, true);
		} else {
			componentNo('cam', 1, false);	//can't have zero cams --> set to 1 empty cam
		}
		//head
		if (headNo > 0) {
			$("input:radio[name='Head_Count.Count'][value=" + headNo + "]").prop("checked", true);
			for (var i = 1; i <= headNo; i++) {
				componentNew("head", headNo, "existing");
			}
			componentNo('head', headNo, true);
		} else {
			componentNo('head', 1, false);
		}
		//injectors
		if (injNo > 0) {
			var cylNo = $("#cylinders").val();
			$("input:radio[name='Inj_ConfigData.PerCylinder'][value=" + (injNo/cylNo) + "]").prop("checked", true);
			for (var i = 1; i <= injNo; i++) {
				componentNew("inj", injNo, "existing");
			}
			componentNo('inj', 0, true);	//in the case of injectors, componentNo function calculates injNo and calls dropdown function
		} else {
			$("input:radio[name='Inj_ConfigData.PerCylinder'][value=1]").prop("checked", true);
			componentNo('inj', 0, false);
		}
		//pistons
		if (pistNo > 0) {
			for (var i = 1; i <= pistNo; i++) {
				componentNew("pist", pistNo, "existing");
			}
			componentNo('pist', 0, true);
		} else {
			componentNo('pist', 0, false);
		}
		//other engine data (oil + coolant)
		conditionalDropDown('engineData', 'oiltype', 'oilman', null, 0);
		setTimeout(function () {	//use settimeout to give html some time to update --> it's supposed to be instantaneous but of course it doesn't work like that
			conditionalDropDown('engineData', 'oilgrade', 'oilman', 'oiltype', 0);
		}, 501);
		conditionalDropDown('engineData', 'cltratio', 'clttype', null, 0)
		//calculate engine capacity
		capacityCalculated();
	}
	else {
		$("input:radio[name='Turbo_Count.Count'][value=0]").prop("checked", true);
		componentNo('boost', 0, false);
		$("input:radio[name='Cam_Count.Count'][value=1]").prop("checked", true);
		componentNo('cam', 1, false);
		$("input:radio[name='Head_Count.Count'][value=1]").prop("checked", true);
		componentNo('head', 1, false);
		$("input:radio[name='Inj_ConfigData.PerCylinder'][value=1]").prop("checked", true);
		componentNo('inj', 0, false);
		componentNo('pist', 0, false);
	}
}
//js function to show and hide elements of boost system section on form
function componentNo(formArea, componentNo, load) {	//optional load input avoids clearing location inputs on load
	switch (formArea) {
		case "boost":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					//activate inputs and do css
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
					$("input:radio[name='boost" + i + "_pnchoice'][value='existing']").prop("checked", true);
					componentNew("boost", i, "existing");
					$(".boost" + i + "_pnchoice_radio").prop("disabled", true);
					//type dropdown
					$("#boost" + i + "type option[value='Single Scroll Turbo']").prop("selected", true);
					//inputs
					$("#boost" + i + "type").prop("disabled", true);
					$("#boost" + i + "cust").html("");
					$("#boost" + i + "cust").prop("disabled", true);
					$("#boost" + i + "sn").html("");
					$("#boost" + i + "sn").prop("disabled", true);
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
			break;
		case "cam":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					$("#cam" + i + "heading").css({ "color": "red" });
					$("#cam" + i + "type").prop("disabled", false);
					$("#cam" + i + "mop").prop("disabled", false);
					$("#cam" + i + "loc").prop("disabled", false);
					$("#cam" + i + "sn_red").css({ "color": "red" });
					$(".cam" + i + "asterisk").css({ "color": "red" });
				} else {
					$("#cam" + i + "heading").css({ "color": "grey" });
					$("#cam" + i + "existing_sn_label").css({ "color": "grey" });
					$("#cam" + i + "new_sn_label").css({ "color": "grey" });
					$("input:radio[name='cam" + i + "_snchoice'][value='existing']").prop("checked", true);
					componentNew("cam", i, "existing");
					$(".cam" + i + "_snchoice_radio").prop("disabled", true);
					$("#cam" + i + "type option[value='Intake']").prop("selected", true);
					$("#cam" + i + "type").prop("disabled", true);
					$("#cam" + i + "sn").html("");
					$("#cam" + i + "sn").prop("disabled", true);
					if (!load) {
						$("#cam" + i + "mop").val("");
						$("#cam" + i + "loc").val("");
					}
					$("#cam" + i + "mop").prop("disabled", true);
					$("#cam" + i + "loc").prop("disabled", true);
					$("#cam" + i + "sn_red").css({ "color": "grey" });
					$(".cam" + i + "asterisk").css({ "color": "grey" });
				}
			}
			break;
		case "head":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					$("#head" + i + "heading").css({ "color": "red" });
					$("#head" + i + "existing_sn_label").css({ "color": "black" });
					$("#head" + i + "new_sn_label").css({ "color": "black" });
					$(".head" + i + "_snchoice_radio").prop("disabled", false);
					$("#head" + i + "sn").prop("disabled", false);
					$("#head" + i + "loc").prop("disabled", false);
					$("#head" + i + "sn_red").css({ "color": "red" });
					$(".head" + i + "asterisk").css({ "color": "red" });
				} else {
					$("#head" + i + "heading").css({ "color": "grey" });
					$("#head" + i + "existing_sn_label").css({ "color": "grey" });
					$("#head" + i + "new_sn_label").css({ "color": "grey" });
					$("input:radio[name='head" + i + "_snchoice'][value='existing']").prop("checked", true);
					componentNew("head", i, "existing");
					$(".head" + i + "_snchoice_radio").prop("disabled", true);
					$("#head" + i + "sn").prop("disabled", true);
					if (!load) {
						$("#head" + i + "loc").val("");
					}
					$("#head" + i + "loc").prop("disabled", true);
					$("#head" + i + "sn_red").css({ "color": "grey" });
					$(".head" + i + "asterisk").css({ "color": "grey" });
				}
			}
			break;
		case "inj":	//gets called when cylNo, injectors per cylinder, or injector type (for dropdown) changes, and on load
			var cylNo = $("#cylinders").val();
			var perCyl = $("input:radio[name='Inj_ConfigData.PerCylinder']:checked").val();
			var injNo;
			if (!cylNo) {
				$("#inj_message").show();
				$("#inj_selection").hide();
				if (document.getElementById("inj_panel").style.maxHeight) {
					document.getElementById("inj_panel").style.maxHeight = document.getElementById("inj_panel").scrollHeight + 20 + "px";
				}
				break;
			} else {
				$("#inj_message").hide();
				$("#inj_selection").show();
				injNo = cylNo * perCyl;
			}
			for (var i = 1; i <= 24; i++) {
				if (i <= injNo) {
					//show div
					$("#inj" + i + "container").show();
					//enable inputs etc.
					$("#inj" + i + "heading").css({ "color": "red" });
					$("#inj" + i + "existing_sn_label").css({ "color": "black" });
					$("#inj" + i + "new_sn_label").css({ "color": "black" });
					$(".inj" + i + "_snchoice_radio").prop("disabled", false);
					$("#inj" + i + "sn").prop("disabled", false);
					$("#inj" + i + "loc").prop("disabled", false);
					//automatically fill in injector location (cylinder) if not already entered
					if (!($("#inj" + i + "loc").val() && $("#inj" + i + "loc").val() != "Cylinder " + i)) {
						if (perCyl == 1) {
							$("#inj" + i + "loc").val("Cylinder " + i);
						} else if (perCyl == 2) {
							var roundedCylNo = Math.ceil(i / 2).toString();
							$("#inj" + i + "loc").val("Cylinder " + roundedCylNo);
						}
					}
					$("#inj" + i + "sn_red").css({ "color": "red" });
					$(".inj" + i + "asterisk").css({ "color": "red" });
					//dropdown
					var injType = $("#inj_type").val();
					conditionalDropDown("inj", "injsn", injType, null, i);
				} else {
					//hide div first
					$("#inj" + i + "container").hide();
					$("#inj" + i + "heading").css({ "color": "grey" });
					$("#inj" + i + "existing_sn_label").css({ "color": "grey" });
					$("#inj" + i + "new_sn_label").css({ "color": "grey" });
					$("input:radio[name='inj" + i + "_snchoice'][value='existing']").prop("checked", true);
					componentNew("inj", i, "existing");
					$(".inj" + i + "_snchoice_radio").prop("disabled", true);
					$("#inj" + i + "sn option:first").prop("selected", true);
					$("#inj" + i + "sn").prop("disabled", true);
					$("#inj" + i + "loc").prop("disabled", true);
					$("#inj" + i + "sn_red").css({ "color": "grey" });
					$(".inj" + i + "asterisk").css({ "color": "grey" });
				}
			}
			//resize accordion container to fit
			if (document.getElementById("inj_panel").style.maxHeight) {
				document.getElementById("inj_panel").style.maxHeight = document.getElementById("inj_panel").scrollHeight + "px";
			}
			break;
		case "pist":
			var cylNo = $("#cylinders").val();
			if (!cylNo) {
				$("#pist_message").show();
				$("#pist_selection").hide();
				if (document.getElementById("pist_panel").style.maxHeight) {
					document.getElementById("pist_panel").style.maxHeight = document.getElementById("pist_panel").scrollHeight + 20 + "px";
				}
				break;
			} else {
				$("#pist_message").hide();
				$("#pist_selection").show();
			}
			for (var i = 1; i <= 12; i++) {
				if (i <= cylNo) {
					//show div
					$("#pist" + i + "container").show();
					//enable inputs etc.
					$("#pist" + i + "heading").css({ "color": "red" });
					$("#pist" + i + "existing_sn_label").css({ "color": "black" });
					$("#pist" + i + "new_sn_label").css({ "color": "black" });
					$(".pist" + i + "_snchoice_radio").prop("disabled", false);
					$("#pist" + i + "sn").prop("disabled", false);
					$("#pist" + i + "loc").prop("disabled", false);
					//automatically fill in location (cylinder) if not already entered (changed by user)
					if (!($("#pist" + i + "loc").val() && $("#pist" + i + "loc").val() != "Cylinder " + i)) {
						$("#pist" + i + "loc").val("Cylinder " + i);
					}
					$("#pist" + i + "sn_red").css({ "color": "red" });
					$(".pist" + i + "asterisk").css({ "color": "red" });
				} else {
					//hide div first
					$("#pist" + i + "container").hide();
					$("#pist" + i + "heading").css({ "color": "grey" });
					$("#pist" + i + "existing_sn_label").css({ "color": "grey" });
					$("#pist" + i + "new_sn_label").css({ "color": "grey" });
					$("input:radio[name='pist" + i + "_snchoice'][value='existing']").prop("checked", true);
					componentNew("pist", i, "existing");
					$(".pist" + i + "_snchoice_radio").prop("disabled", true);
					$("#pist" + i + "sn option:first").prop("selected", true);
					$("#pist" + i + "sn").prop("disabled", true);
					$("#pist" + i + "loc").prop("disabled", true);
					$("#pist" + i + "sn_red").css({ "color": "grey" });
					$(".pist" + i + "asterisk").css({ "color": "grey" });
				}
			}
			if (document.getElementById("pist_panel").style.maxHeight) {
				document.getElementById("pist_panel").style.maxHeight = document.getElementById("pist_panel").scrollHeight + "px";
			}
			break;
		default:
			break;
	}
}
function componentNew(formArea, number, type) {	//script to hide/show form elements when user selects new or existing boost unit
	switch (formArea) {
		case "boost":
			if (type == "new") {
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
				$("#boost" + number + "cust_link").prop("hidden", false);
			} else if (type == "existing") {
				$("#boost" + number + "loc").prop("disabled", false);	//only re-enable location text input --> pn and sn dropdowns re-enabled by selecting values from previous dropdowns
				$("#boost" + number + "cust").prop("hidden", false);
				$("#boost" + number + "sn").prop("hidden", false);
				$("#boost" + number + "sn_label").prop("hidden", false);
				$("#boost" + number + "loc").prop("hidden", false);
				$("#boost" + number + "loc_label").prop("hidden", false);
				$("#boost" + number + "cust_link").prop("hidden", true);	//link
			}
			break;
		case "cam":
			if (type == "new") {
				//clear inputs
				$("#cam" + number + "sn").html("");
				$("#cam" + number + "mop").html("");
				$("#cam" + number + "loc").val("");
				//disable inputs
				$("#cam" + number + "sn").prop("disabled", true);
				$("#cam" + number + "mop").prop("disabled", true);
				$("#cam" + number + "loc").prop("disabled", true);
				//hide inputs
				$("#cam" + number + "sn").prop("hidden", true);
				$("#cam" + number + "sn_label").prop("hidden", true);
				$("#cam" + number + "mop").prop("hidden", true);
				$("#cam" + number + "mop_label").prop("hidden", true);
				$("#cam" + number + "loc").prop("hidden", true);
				$("#cam" + number + "loc_label").prop("hidden", true);
				//show link
				$("#cam" + number + "sn_link").prop("hidden", false);
			} else if (type == "existing") {
				//enable inputs --> not sn dropdown --> enabled when selecting cam type from previosu dropdown (conditionalDropDown fn)
				$("#cam" + number + "mop").prop("disabled", false);
				$("#cam" + number + "loc").prop("disabled", false);
				//show inputs
				$("#cam" + number + "sn").prop("hidden", false);
				$("#cam" + number + "sn_label").prop("hidden", false);
				$("#cam" + number + "mop").prop("hidden", false);
				$("#cam" + number + "mop_label").prop("hidden", false);
				$("#cam" + number + "loc").prop("hidden", false);
				$("#cam" + number + "loc_label").prop("hidden", false);
				//hide link
				$("#cam" + number + "sn_link").prop("hidden", true);
			}
			break;
		case "head":
			if (type == "new") {
				$("#head" + number + "sn").prop("disabled", true);
				$("#head" + number + "sn").prop("hidden", true);
				$("#head" + number + "loc").val("");
				$("#head" + number + "loc").prop("disabled", true);
				$("#head" + number + "loc").prop("hidden", true);
				$("#head" + number + "loc_label").prop("hidden", true);
				$("#head" + number + "sn_link").prop("hidden", false);
			} else if (type == "existing") {
				$("#head" + number + "sn").prop("disabled", false);
				$("#head" + number + "sn").prop("hidden", false);
				$("#head" + number + "loc").prop("disabled", false);
				$("#head" + number + "loc").prop("hidden", false);
				$("#head" + number + "loc_label").prop("hidden", false);
				$("#head" + number + "sn_link").prop("hidden", true);
			}
			break;
		case "inj":
			if (type == "new") {
				$("#inj" + number + "sn").prop("disabled", true);
				$("#inj" + number + "sn").prop("hidden", true);
				$("#inj" + number + "loc").val("");
				$("#inj" + number + "loc").prop("disabled", true);
				$("#inj" + number + "loc").prop("hidden", true);
				$("#inj" + number + "loc_label").prop("hidden", true);
				$("#inj" + number + "sn_link").prop("hidden", false);
			} else if (type == "existing") {
				$("#inj" + number + "sn").prop("disabled", false);
				$("#inj" + number + "sn").prop("hidden", false);
				$("#inj" + number + "loc").prop("disabled", false);
				$("#inj" + number + "loc").prop("hidden", false);
				$("#inj" + number + "loc_label").prop("hidden", false);
				$("#inj" + number + "sn_link").prop("hidden", true);
				$("#inj" + number + "sn option:first").prop("selected", true);
			}
			break;
		case "pist":
			if (type == "new") {
				$("#pist" + number + "sn").prop("disabled", true);
				$("#pist" + number + "sn").prop("hidden", true);
				$("#pist" + number + "loc").val("");
				$("#pist" + number + "loc").prop("disabled", true);
				$("#pist" + number + "loc").prop("hidden", true);
				$("#pist" + number + "loc_label").prop("hidden", true);
				$("#pist" + number + "sn_link").prop("hidden", false);
			} else if (type == "existing") {
				$("#pist" + number + "sn").prop("disabled", false);
				$("#pist" + number + "sn").prop("hidden", false);
				$("#pist" + number + "loc").prop("disabled", false);
				$("#pist" + number + "loc").prop("hidden", false);
				$("#pist" + number + "loc_label").prop("hidden", false);
				$("#pist" + number + "sn_link").prop("hidden", true);
				$("#pist" + number + "sn option:first").prop("selected", true);
			}
			break;
		default:
			break;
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
function enableInputs() {
	//open accordion menus if not already open --> make sure 
	var accordion_panels = document.querySelectorAll(".accordion_panel:not(.accordion_panel_active)")
	var accordion_buttons = document.querySelectorAll(".accordion_button:not(.accordion_button_active)")
	for (var i = 0; i < accordion_panels.length; i++) {
		accordion_panels[i].classList.toggle("accordion_panel_active");
		accordion_panels[i].style.maxHeight = accordion_panels[i].scrollHeight + 20 + "px";
		accordion_buttons[i].classList.toggle("accordion_button_active");
	}
	//enable inputs (engine data dropdowns)
	$("#oiltype").prop("disabled", false);
	$("#oilgrade").prop("disabled", false);
	$("#cltratio").prop("disabled", false);

	//enable boost unit inputs as required
	var boostNo = $("input:radio[name='Turbo_Count.Count']:checked").val();
	for (var i = 1; i <= boostNo; i++) {
		$("#boost" + i + "cust").prop("disabled", false);
		$("#boost" + i + "sn").prop("disabled", false);
		$("#boost" + i + "loc").prop("disabled", false);
	}

	//enable cam inputs as required
	var camNo = $("input:radio[name='Cam_Count.Count']:checked").val();
	for (var i = 1; i <= camNo; i++) {
		$("#cam" + i + "sn").prop("disabled", false);
		$("#cam" + i + "mop").prop("disabled", false);
		$("#cam" + i + "loc").prop("disabled", false);
	}

	//head
	var headNo = $("input:radio[name='Head_Count.Count']:checked").val();
	for (var i = 1; i <= headNo; i++) {
		$("#head" + i + "loc").prop("disabled", false);
	}

	//injectors
	var injNo = $("#cylinders").val() * $("input:radio[name='Inj_ConfigData.PerCylinder']:checked").val();
	for (var i = 1; i <= injNo; i++) {
		$("#inj" + i + "loc").prop("disabled", false);
	}

	//pistons
	var pistNo = $("#cylinders").val();
	for (var i = 1; i <= pistNo; i++) {
		$("#pist" + i + "loc").prop("disabled", false);
	}
}