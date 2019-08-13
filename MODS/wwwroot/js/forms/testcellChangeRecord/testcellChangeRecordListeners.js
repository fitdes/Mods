function testcellChangeRecordListeners() {
	//##### item listener #####
    $('#testcellChangelog_workType_dropDown').on("change", function () {
     //   var dropDownClicks = $(this).data("dropDownClicks");
   //     if (dropDownClicks) {
            conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0)
            displayPIDinputs()
   //     };
     //   $(this).data("dropDownClicks", !dropDownClicks);
    });

    

	// ##### engine config form #####
	$("input[name='hardwareChangeCheck']:radio").on("click", function () {
		if ($(this).val() == "yes") {
			redirectEngineConfig();
		}
	});
	// ##### dropdowns and autofills #####
	$("#engineTestRecord_project_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('engineTestRecord', 'engNum', 'project', null, null, 0)
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#engineTestRecord_engNum_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			//engine data autofills
			conditionalAutoFill('engineTestRecord', 'engType', 'engNum', 0, false, false);
			conditionalAutoFill('engineTestRecord', 'cylNum', 'engNum', 0, false, false);
			//test record autofill
			conditionalAutoFill('engineTestRecord', 'emsCal', 'engNum', 0, false);
			conditionalAutoFill('engineTestRecord', 'location', 'engNum', 0, false, false);
			//form submit button and associated text etc.
			$("#engineTestRecord_submit_div").prop("hidden", false);
			$("#submit_hr").prop("hidden", false);
			$("#required_div").prop("hidden", false);
			//show test record div and open it
			$("#testRecordDiv").prop("hidden", false);
			accordionMenu(1);
			setTimeout(function () {
				if ($("input[name='healthChecksCheck']:checkbox").prop("checked")) {
					engineTestRecordCylNo();
				}
				//re-disable location input
				$("#engineTestRecord_location_input").prop("disabled", true);
			}, 500);
			//test record history table --> unhide container and send ajax call
			$("#engineTestRecord_testRecordHistoryDropDown").val("Test Records Only").change();
			$("#oilSamplesWarning").prop("hidden", true);
			tableTestRecord($(this).val());
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#engineTestRecord_testRecordHistoryDropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			tableTestRecord($("#engineTestRecord_engNum_dropDown").val());
			if ($(this).val() == "Oil Samples") {
				$("#oilSamplesWarning").prop("hidden", false);
			}
			else {
				$("#oilSamplesWarning").prop("hidden", true);
			}
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	// ##### number of oil samples #####
	$("input[name='noOilSamples']:radio").on("change", function () {
		noOilSamples($(this).val());
	});

	// ##### fuel tank #####
	$("#engineTestRecord_tank_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			testRecordTankCheck();
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	// ##### submit button #####
	$("#engineTestRecord_submit").on("click", function () {
		$("#engineTestRecord_location_input").prop("disabled", false);
	});
}