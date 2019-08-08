//listeners for form
function engineConfigListeners() {
	//##### capacity #####
	//cylinder no --> capacity and number of injectors/pistons
	$("#engineConfigCylNumInput").on("change", function () {
		capacityCalculated();
		componentNo('engineConfig_piston', 0, false);
		componentNo('engineConfig_injector', 0, false);
	})
	//bore and stroke --> capacity
	$("#engineConfig_bore").on("change", function () { capacityCalculated() });
	$("#engineConfig_stroke").on("change", function () { capacityCalculated() });

	//##### conditional dropdowns #####
	//oil
	$("#engineConfig_oil_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('engineConfig_oil', 'range', 'manufacturer', null, null, 0)
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#engineConfig_oil_range_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('engineConfig_oil', 'grade', 'manufacturer', 'range', null, 0)
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	//coolant
	$("#engineConfig_coolant_type_dropDown").on("click", function () {
		//dropDownClicks just makes sure function only runs once user has chosen a value (not on the first click to open the dropdown)
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			//coolant ratio options depend on which coolant type is chosen
			//run AJAX function
			//--> gets value of conditional dropdown
			//--> send to server
			//--> server queries database and returns html string with new options to client
			//--> sets html in target dropdown
			conditionalDropDown('engineConfig_coolant', 'ratio', 'type', null, null, 0)
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	//head
	for (var i = 1; i <= 4; i++) {
		let j = i;
		$("#engineConfig_head_manufacturer" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");	//odd-numbered clicks (i.e. exit click) only --> copy to all
			if (dropDownClicks) {
				//clear description first
				$("#engineConfig_head_description" + j + "_input").val("");
				//part no dropdown based on manufacturer value
				conditionalDropDown('engineConfig_head', 'partNo', 'manufacturer', null, null, j);
				//enable description textbox and get value based on part no (with setTimeout delay to allow part no to update)
				$("#engineConfig_head_description" + j + "_input").prop("disabled", false);	//#####CLICKS HERE TOO#####
				setTimeout(function () { conditionalAutoFill('engineConfig_head', 'description', 'partNo', j, false, false); }, 500);
				//clear and disable serial no dropdown
				$("#engineConfig_head_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_head_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);	//clicks
		});
		$("#engineConfig_head_partNo" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_head', 'serialNo', 'manufacturer', 'partNo', null, j);
				conditionalAutoFill('engineConfig_head', 'description', 'partNo', j, false, false);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}
	//cam
	for (var i = 1; i <= 4; i++) {
		let j = i;
		$("#engineConfig_cam_type" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_cam', 'partNo', 'type', null, null, j);
				$("#engineConfig_cam_description" + j + "_input").prop("disabled", false);
				setTimeout(function () { conditionalAutoFill('engineConfig_cam', 'description', 'partNo', j, false, false); }, 500);
				$("#engineConfig_cam_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_cam_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
		$("#engineConfig_cam_partNo" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_cam', 'serialNo', 'type', 'partNo', null, j);
				conditionalAutoFill('engineConfig_cam', 'description', 'partNo', j, false, false);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}
	//piston
	for (var i = 1; i <= 12; i++) {
		let j = i;
		$("#engineConfig_piston_manufacturer" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_piston', 'partNo', 'manufacturer', null, null, j);
				$("#engineConfig_piston_description" + j + "_input").prop("disabled", false);
				setTimeout(function () { conditionalAutoFill('engineConfig_piston', 'description', 'partNo', j, false, false); }, 500);
				$("#engineConfig_piston_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_piston_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
		$("#engineConfig_piston_partNo" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_piston', 'serialNo', 'manufacturer', 'partNo', null, j);
				setTimeout(function () { conditionalAutoFill('engineConfig_piston', 'description', 'partNo', j, false, false); }, 500);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}
	//injector
	$("#engineConfig_injector_type_dropDown").on("click", function () {
		var injNo = $("#engineConfigCylNumInput").val() * $("input:radio[name='Injector_ConfigData.PerCylinder']:checked").val();
		for (var i = 1; i <= injNo; i++) {	//change 24 to injector no
			let j = i;
			$("#engineConfig_injector_manufacturer" + j + "_dropDown").prop("disabled", false);
			$("#engineConfig_injector_partNo" + j + "_dropDown").html("");
			$("#engineConfig_injector_partNo" + j + "_dropDown").prop("disabled", true);
			$("#engineConfig_injector_serialNo" + j + "_dropDown").html("");
			$("#engineConfig_injector_serialNo" + j + "_dropDown").prop("disabled", true);
		}
	});
	for (var i = 1; i <= 24; i++) {
		let j = i;
		$("#engineConfig_injector_manufacturer" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_injector', 'partNo', 'type', 'manufacturer', null, j);
				$("#engineConfig_injector_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_injector_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
		$("#engineConfig_injector_partNo" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_injector', 'serialNo', 'type', 'manufacturer', 'partNo', j);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}
	//boost
	for (var i = 1; i <= 4; i++) {
		let j = i;
		$("#engineConfig_boost_type" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_boost', 'customerPartNo', 'type', 'manufacturer', null, j);
				$("#engineConfig_boost_manufacturerPartNo" + j + "_input").prop("disabled", false);
				setTimeout(function () { conditionalAutoFill('engineConfig_boost', 'manufacturerPartNo', 'customerPartNo', j, false, false); }, 500);
				$("#engineConfig_boost_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_boost_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
		$("#engineConfig_boost_manufacturer" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_boost', 'customerPartNo', 'type', 'manufacturer', null, j);
				$("#engineConfig_boost_manufacturerPartNo" + j + "_input").prop("disabled", false);
				setTimeout(function () { conditionalAutoFill('engineConfig_boost', 'manufacturerPartNo', 'customerPartNo', j, false, false); }, 500);
				$("#engineConfig_boost_serialNo" + j + "_dropDown").html("");
				$("#engineConfig_boost_serialNo" + j + "_dropDown").prop("disabled", true);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
		$("#engineConfig_boost_customerPartNo" + j + "_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalDropDown('engineConfig_boost', 'serialNo', 'type', 'manufacturer', 'customerPartNo', j);
				setTimeout(function () { conditionalAutoFill('engineConfig_boost', 'manufacturerPartNo', 'customerPartNo', j, false, false); }, 500);
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}

	//##### accordion menus #####
	for (var i = 0; i <= 6; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}

	//##### component no #####
	//head
	for (var i = 1; i <= 4; i++) {
		if (i == 3) { continue; }
		let j = i;
		$("#engineConfig_head_componentNoRadio" + i).on("click", function () { componentNo('engineConfig_head', j, false) });
	}
	//cam
	for (var i = 1; i <= 4; i++) {
		if (i == 3) { continue; }
		let j = i;
		$("#engineConfig_cam_componentNoRadio" + i).on("click", function () { componentNo('engineConfig_cam', j, false) });
	}
	//piston --> see cylinderNo input above
	//injector --> also cylinderNo
	for (var i = 1; i <= 2; i++) {
		let j = i;
		$("#engineConfig_injector_componentNoRadio" + i).on("click", function () { componentNo('engineConfig_injector', j, false) });
	}
	//boost
	for (var i = 0; i <= 4; i++) {
		let j = i;
		$("#engineConfig_boost_componentNoRadio" + i).on("click", function () { componentNo('engineConfig_boost', j, false) });
	}

	//##### new component buttons ####
	//head
	$("#engineConfig_head_addNewButton").on("click", function () { redirectComponents("engineConfig_head") });
	//cam
	$("#engineConfig_cam_addNewButton").on("click", function () { redirectComponents("engineConfig_cam") });
	//piston
	$("#engineConfig_piston_addNewButton").on("click", function () { redirectComponents("engineConfig_piston") });
	//injector
	$("#engineConfig_injector_addNewButton").on("click", function () { redirectComponents("engineConfig_injector") });
	//boost
	$("#engineConfig_boost_addNewButton").on("click", function () { redirectComponents("engineConfig_boost") });

	//##### submit button #####
	$("#engineConfig_submit").on("click", function () { enableInputs() });
}