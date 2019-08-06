//js functions controlling behaviour of engine configuration form (only the form, not enter/viewmenu) during page runtime

//function to make sure all data gets loaded into the right places/form settings are set correctly on page load
function engineConfigLoad(boostNo, camNo, headNo, injectorNo, pistonNo, formType) {	//add extra parameters for injectorNo etc.
	accordionMenu(0);
	if (formType == "upd" || formType == "edt") {
		//
		//capacity
		//
		capacityCalculated();
		var cylinderNo = $("#engineConfigCylNumInput").val();
		//
		//oil
		//
		conditionalDropDown('engineConfig_oil', 'range', 'manufacturer', null, null, 0);
		setTimeout(function () { conditionalDropDown('engineConfig_oil', 'grade', 'manufacturer', 'range', null, 0) }, 1000);
		//
		//coolant
		//
		conditionalDropDown('engineConfig_coolant', 'ratio', 'type', null, null, 0);
		//
		//head
		//
		if (headNo > 0) {
			//counter
			$("input:radio[name='Head_Count.Count'][value=" + headNo + "]").prop("checked", true);
			//dropdowns
			for (var i = 1; i <= headNo; i++) {
				let j = i;	//block-scoped variable
				conditionalDropDown('engineConfig_head', 'partNo', 'manufacturer', null, null, j);	
				setTimeout(function () {
					conditionalDropDown('engineConfig_head', 'serialNo', 'manufacturer', 'partNo', null, j);
					conditionalAutoFill('engineConfig_head', 'description', 'partNo', j);
				}, 1000);
			}
			//css/disable inputs
			componentNo('engineConfig_head', headNo, true);
		} else {
			//counter
			$("input:radio[name='Head_Count.Count'][value=1]").prop("checked", true);
			//css/inputs
			componentNo('engineConfig_head', 1, false);
		}
		//
		//cams
		//
		if (camNo > 0) {
			$("input:radio[name='Cam_Count.Count'][value=" + camNo + "]").prop("checked", true);
			for (var i = 1; i <= camNo; i++) {
				let j = i;
				conditionalDropDown('engineConfig_cam', 'partNo', 'type', null, null, j);
				setTimeout(function () {
					conditionalDropDown('engineConfig_cam', 'serialNo', 'type', 'partNo', null, j);
					conditionalAutoFill('engineConfig_cam', 'description', 'partNo', j);
				}, 1000);
			}
			componentNo('engineConfig_cam', camNo, true);
		} else {
			$("input:radio[name='Cam_Count.Count'][value=1]").prop("checked", true);
			componentNo('engineConfig_cam', 1, false);
		}
		//
		//piston
		//
		if (pistonNo > 0) {
			$("input:radio[name='Piston_Count.Count'][value=" + pistonNo + "]").prop("checked", true);
			for (var i = 1; i <= pistonNo; i++) {
				let j = i;
				conditionalDropDown('engineConfig_piston', 'partNo', 'manufacturer', null, null, j);
				setTimeout(function () {
					conditionalDropDown('engineConfig_piston', 'serialNo', 'manufacturer', 'partNo', null, j);
					conditionalAutoFill('engineConfig_piston', 'description', 'partNo', j);
				}, 1000);
			}
			componentNo('engineConfig_piston', pistonNo, true);
		} else {
			componentNo('engineConfig_piston', 0, false);
		}
		//
		//injector
		//
		if (injectorNo > 0) {
			var injectorsPerCylinder = Math.ceil(injectorNo / cylinderNo);
			$("input:radio[name='Injector_ConfigData.PerCylinder'][value=" + injectorsPerCylinder + "]").prop("checked", true);
			for (var i = 1; i <= injectorNo; i++) {
				let j = i;
				conditionalDropDown('engineConfig_injector', 'partNo', 'type', 'manufacturer', null, j);
				setTimeout(function () {
					conditionalDropDown('engineConfig_injector', 'serialNo', 'type', 'manufacturer', 'partNo', j);
				}, 1000);
			}
			componentNo('engineConfig_injector', injectorNo, true);
		} else {
			$("input:radio[name='Injector_ConfigData.PerCylinder'][value=1]").prop("checked", true);
			componentNo('engineConfig_injector', 0, false);
		}
		//
		//boost
		//
		if (boostNo > 0) {
			$("input:radio[name='Boost_Count.Count'][value=" + boostNo + "]").prop("checked", true);
			for (var i = 1; i <= boostNo; i++) {
				let j = i;
				conditionalDropDown('engineConfig_boost', 'customerPartNo', 'type', 'manufacturer', null, j);
				setTimeout(function () {
					conditionalDropDown('engineConfig_boost', 'serialNo', 'type', 'manufacturer', 'customerPartNo', j);
					conditionalAutoFill('engineConfig_boost', 'manufacturerPartNo', 'customerPartNo', j);
				}, 1000);
			}
			componentNo('engineConfig_boost', boostNo, true);
		} else {
			$("input:radio[name='Boost_Count.Count'][value=0]").prop("checked", true);
			componentNo('engineConfig_boost', 0, false);
		}
	} else {
		//radio button values
		$("input:radio[name='Head_Count.Count'][value=1]").prop("checked", true);
		$("input:radio[name='Cam_Count.Count'][value=1]").prop("checked", true);
		$("input:radio[name='Injector_ConfigData.PerCylinder'][value=1]").prop("checked", true);
		$("input:radio[name='Boost_Count.Count'][value=0]").prop("checked", true);
		//input enable/css
		componentNo('engineConfig_head', 1, false);
		componentNo('engineConfig_cam', 1, false);
		componentNo('engineConfig_piston', 0, false);	//componentNo input not used --> calculated in function for pistons and injectors
		componentNo('engineConfig_injector', 0, false);
		componentNo('engineConfig_boost', 0, false);	//no boost units initially
	}
}

//js function to show and hide elements of boost system section on form
function componentNo(formArea, componentNo, load) {	//optional load input avoids clearing location inputs on load
	switch (formArea) {
		case "engineConfig_head":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "red" });
					$("." + formArea + "_asterisk" + i).css({ "color": "red" });
					$("." + formArea + "_label" + i).css({ "color": "red" });
					//enable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", false);
					//add readonly class
					$("#" + formArea + "_partNo" + i + "_dropDown").addClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").addClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").addClass("fI_readOnly");
				} else {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "grey" });
					$("." + formArea + "_asterisk" + i).css({ "color": "grey" });
					$("." + formArea + "_label" + i).css({ "color": "grey" });
					//clear inputs
					$("#" + formArea + "_partNo" + i + "_dropDown").html("");
					$("#" + formArea + "_description" + i + "_input").val("");
					$("#" + formArea + "_serialNo" + i + "_dropDown").html("");
					if (!load) {
						$("#" + formArea + "_location" + i + "_input").val("");
					}
					//disable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_partNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_description" + i + "_input").prop("disabled", true);
					$("#" + formArea + "_serialNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", true);
					//remove readonly class (consistent disabled appearance)
					$("#" + formArea + "_partNo" + i + "_dropDown").removeClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").removeClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
				}
			}
			break;
		case "engineConfig_cam":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "red" });
					$("." + formArea + "_asterisk" + i).css({ "color": "red" });
					$("." + formArea + "_label" + i).css({ "color": "red" });
					//enable inputs
					$("#" + formArea + "_type" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", false);
					$("#" + formArea + "_mop" + i + "_input").prop("disabled", false);
					//add readonly class
					$("#" + formArea + "_partNo" + i + "_dropDown").addClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").addClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").addClass("fI_readOnly");
				} else {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "grey" });
					$("." + formArea + "_asterisk" + i).css({ "color": "grey" });
					$("." + formArea + "_label" + i).css({ "color": "grey" });
					//clear inputs
					$("#" + formArea + "_partNo" + i + "_dropDown").html("");
					$("#" + formArea + "_description" + i + "_input").val("");
					$("#" + formArea + "_serialNo" + i + "_dropDown").html("");
					if (!load) {
						$("#" + formArea + "_mop" + i + "_input").val("");
						$("#" + formArea + "_location" + i + "_input").val("");
					}
					//disable inputs
					$("#" + formArea + "_type" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_partNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_description" + i + "_input").prop("disabled", true);
					$("#" + formArea + "_serialNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_mop" + i + "_input").prop("disabled", true);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", true);
					//remove readonly class (consistent disabled appearance)
					$("#" + formArea + "_partNo" + i + "_dropDown").removeClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").removeClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
				}
			}
			break;
		case "engineConfig_piston":
			var cylNo = $("#engineConfigCylNumInput").val();
			if (!cylNo) {
				$("#engineConfig_piston_cylinderNoMessage").show();
				$("#engineConfig_piston_dataContainer").hide();
				if (document.getElementById("engineConfig_piston_accordionPanel").style.maxHeight) {
					document.getElementById("engineConfig_piston_accordionPanel").style.maxHeight = document.getElementById("engineConfig_piston_accordionPanel").scrollHeight + 20 + "px";
				}
				break;
			} else {
				$("#engineConfig_piston_cylinderNoMessage").hide();
				$("#engineConfig_piston_dataContainer").show();
			}
			for (var i = 1; i <= 12; i++) {
				if (i <= cylNo) {
					//show div
					$("#" + formArea + "_container" + i).show();
					//enable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", false);
					//automatically fill in location (cylinder) if not already entered by user
					if (!($("#" + formArea + "_location" + i + "_input").val()
						&& $("#" + formArea + "_location" + i + "_input").val() != "Cylinder " + i)) {
						$("#" + formArea + "_location" + i + "_input").val("Cylinder " + i);
					}
					//add readonly class
					$("#" + formArea + "_partNo" + i + "_dropDown").addClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").addClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").addClass("fI_readOnly");
				} else {
					//hide div first
					$("#" + formArea + "_container" + i).hide();
					//clear inputs
					$("#" + formArea + "_partNo" + i + "_dropDown").html("");
					$("#" + formArea + "_description" + i + "_input").val("");
					$("#" + formArea + "_serialNo" + i + "_dropDown").html("");
					if (!load) {
						$("#" + formArea + "_location" + i + "_input").val("");
					}
					//disable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_partNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_description" + i + "_input").prop("disabled", true);
					$("#" + formArea + "_serialNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", true);
					//remove readonly class (consistent disabled appearance)
					$("#" + formArea + "_partNo" + i + "_dropDown").removeClass("fI_readOnly");
					$("#" + formArea + "_description" + i + "_input").removeClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
				}
			}
			if (document.getElementById("engineConfig_piston_accordionPanel").style.maxHeight) {
				document.getElementById("engineConfig_piston_accordionPanel").style.maxHeight = document.getElementById("engineConfig_piston_accordionPanel").scrollHeight + 20 + "px";
			}
			break;
		case "engineConfig_injector":
			var cylNo = $("#engineConfigCylNumInput").val();
			var perCyl = $("input:radio[name='Injector_ConfigData.PerCylinder']:checked").val();
			var injNo;
			if (!cylNo) {
				$("#engineConfig_injector_cylinderNoMessage").show();
				$("#engineConfig_injector_dataContainer").hide();
				if (document.getElementById("engineConfig_injector_accordionPanel").style.maxHeight) {
					document.getElementById("engineConfig_injector_accordionPanel").style.maxHeight = document.getElementById("engineConfig_injector_accordionPanel").scrollHeight + 20 + "px";
				}
				break;
			} else {
				$("#engineConfig_injector_cylinderNoMessage").hide();
				$("#engineConfig_injector_dataContainer").show();
				injNo = cylNo * perCyl;
			}
			for (var i = 1; i <= 24; i++) {
				if (i <= injNo) {
					//show div
					$("#" + formArea + "_container" + i).show();
					//enable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", false);
					//automatically fill in location (cylinder) if not already entered by user
					if (!($("#" + formArea + "_location" + i + "_input").val()
						&& $("#" + formArea + "_location" + i + "_input").val() != "Cylinder " + i)) {
						$("#" + formArea + "_location" + i + "_input").val("Cylinder " + i);
					}
					//automatically fill in injector location (cylinder) if not already entered
					if (!($("#" + formArea + "_location" + i + "_input").val() && $("#" + formArea + "_location" + i + "_input").val() != "Cylinder " + i)) {
						if (perCyl == 1) {
							$("#" + formArea + "_location" + i + "_input").val("Cylinder " + i);
						} else if (perCyl == 2) {
							var roundedCylNo = Math.ceil(i / 2).toString();
							$("#" + formArea + "_location" + i + "_input").val("Cylinder " + roundedCylNo);
						}
					}
					//add readonly class
					$("#" + formArea + "_partNo" + i + "_dropDown").addClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").addClass("fI_readOnly");
				} else {
					//hide div first
					$("#" + formArea + "_container" + i).hide();
					//clear inputs
					$("#" + formArea + "_partNo" + i + "_dropDown").html("");
					$("#" + formArea + "_serialNo" + i + "_dropDown").html("");
					if (!load) {
						$("#" + formArea + "_location" + i + "_input").val("");
					}
					//disable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_partNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_serialNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", true);
					//remove readonly class (consistent disabled appearance)
					$("#" + formArea + "_partNo" + i + "_dropDown").removeClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
				}
			}
			//resize accordion container to fit
			if (document.getElementById("engineConfig_injector_accordionPanel").style.maxHeight) {
				document.getElementById("engineConfig_injector_accordionPanel").style.maxHeight =
					document.getElementById("engineConfig_injector_accordionPanel").scrollHeight + 20 + "px";
			}
			break;
		case "engineConfig_boost":
			for (var i = 1; i <= 4; i++) {
				if (i <= componentNo) {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "red" });
					$("." + formArea + "_asterisk" + i).css({ "color": "red" });
					$("." + formArea + "_label" + i).css({ "color": "red" });
					//enable inputs
					$("#" + formArea + "_type" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", false);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", false);
					//add readonly class
					$("#" + formArea + "_customerPartNo" + i + "_dropDown").addClass("fI_readOnly");
					$("#" + formArea + "_manufacturerPartNo" + i + "_input").addClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").addClass("fI_readOnly");
				} else {
					//headings
					$("#" + formArea + "_heading" + i).css({ "color": "grey" });
					$("." + formArea + "_asterisk" + i).css({ "color": "grey" });
					$("." + formArea + "_label" + i).css({ "color": "grey" });
					//clear inputs
					$("#" + formArea + "_customerPartNo" + i + "_dropDown").html("");
					$("#" + formArea + "_manufacturerPartNo" + i + "_input").val("");
					$("#" + formArea + "_serialNo" + i + "_dropDown").html("");
					if (!load) {
						$("#" + formArea + "_location" + i + "_input").val("");
					}
					//disable inputs
					$("#" + formArea + "_manufacturer" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_type" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_customerPartNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_manufacturerPartNo" + i + "_input").prop("disabled", true);
					$("#" + formArea + "_serialNo" + i + "_dropDown").prop("disabled", true);
					$("#" + formArea + "_location" + i + "_input").prop("disabled", true);
					//remove readonly class (consistent disabled appearance)
					$("#" + formArea + "_customerPartNo" + i + "_dropDown").removeClass("fI_readOnly");
					$("#" + formArea + "_manufacturerPartNo" + i + "_input").removeClass("fI_readOnly");
					$("#" + formArea + "_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
				}
			}
			break;
		default:
			break;
	}
	//modularize!!!
}

//function to calculate engine capacity
function capacityCalculated() {
	var bore = $("#engineConfig_bore").val();
	var stroke = $("#engineConfig_stroke").val();
	var cylinders = $("#engineConfigCylNumInput").val();
	if (bore > 0 && stroke > 0 && cylinders > 0) {
		var capacity = (Math.PI * Math.pow((bore / 2), 2) * stroke * cylinders) * 0.001;
		capacity = capacity.toFixed(1);
		$("#engineConfig_capacityCalculated").val(capacity);
	}
}

//function to enable all inputs on form submit so that validation can be applied to them
function enableInputs() {
	//open accordion menus if not already open --> make sure 
	var accordion_panels = document.querySelectorAll(".accordionPanelDiv:not(.aP_active)")
	var accordion_buttons = document.querySelectorAll(".accordionButton:not(.aB_active)")
	for (var i = 0; i < accordion_panels.length; i++) {
		accordion_panels[i].classList.toggle("aP_active");
		accordion_panels[i].style.maxHeight = accordion_panels[i].scrollHeight + 20 + "px";
		accordion_buttons[i].classList.toggle("aB_active");
	}
	//oil and coolant
	$("#engineConfig_oil_range_dropDown").prop("disabled", false);
	$("#engineConfig_oil_grade_dropDown").prop("disabled", false);
	$("#engineConfig_coolant_ratio_dropDown").prop("disabled", false);
	//+ remove class
	$("#engineConfig_oil_range_dropDown").removeClass("fI_readOnly");
	$("#engineConfig_oil_grade_dropDown").removeClass("fI_readOnly");
	$("#engineConfig_coolant_ratio_dropDown").removeClass("fI_readOnly");
	//head
	var headNo = $("input:radio[name='Head_Count.Count']:checked").val();
	for (var i = 1; i <= headNo; i++) {
		$("#engineConfig_head_partNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_head_description" + i + "_input").prop("disabled", false);
		$("#engineConfig_head_serialNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_head_location" + i + "_input").prop("disabled", false);
		//remove class
		$("#engineConfig_head_partNo" + i + "_dropDown").removeClass("fI_readOnly");
		$("#engineConfig_head_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
	}
	//cam
	var camNo = $("input:radio[name='Cam_Count.Count']:checked").val();
	for (var i = 1; i <= camNo; i++) {
		$("#engineConfig_cam_partNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_cam_description" + i + "_input").prop("disabled", false);
		$("#engineConfig_cam_serialNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_cam_mop" + i + "_input").prop("disabled", false);
		$("#engineConfig_cam_location" + i + "_input").prop("disabled", false);
		//remove class
		$("#engineConfig_cam_partNo" + i + "_dropDown").removeClass("fI_readOnly");
		$("#engineConfig_cam_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
	}
	//pistons
	var pistNo = $("#engineConfigCylNumInput").val();
	for (var i = 1; i <= pistNo; i++) {
		$("#engineConfig_piston_partNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_piston_serialNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_piston_location" + i + "_input").prop("disabled", false);
		//remove class
		$("#engineConfig_piston_partNo" + i + "_dropDown").removeClass("fI_readOnly");
		$("#engineConfig_piston_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
	}
	//injectors
	var injNo = $("#engineConfigCylNumInput").val() * $("input:radio[name='Injector_ConfigData.PerCylinder']:checked").val();
	for (var i = 1; i <= injNo; i++) {
		$("#engineConfig_injector_partNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_injector_serialNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_injector_location" + i + "_input").prop("disabled", false);
		//remove class
		$("#engineConfig_injector_partNo" + i + "_dropDown").removeClass("fI_readOnly");
		$("#engineConfig_injector_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
	}
	//boost
	var boostNo = $("input:radio[name='Boost_Count.Count']:checked").val();
	for (var i = 1; i <= boostNo; i++) {
		$("#engineConfig_boost_customerPartNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_boost_serialNo" + i + "_dropDown").prop("disabled", false);
		$("#engineConfig_boost_location" + i + "_input").prop("disabled", false);
		//remove class
		$("#engineConfig_boost_customerPartNo" + i + "_dropDown").removeClass("fI_readOnly");
		$("#engineConfig_boost_serialNo" + i + "_dropDown").removeClass("fI_readOnly");
	}
}