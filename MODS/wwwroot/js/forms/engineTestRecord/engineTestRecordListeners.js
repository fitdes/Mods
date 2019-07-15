function engineTestRecordListeners() {
	//##### accordion menus #####
	for (var i = 0; i <= 6; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### checkboxes #####
	$("input[name='oilSampleCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			oilSampleInputs(false);
			noOilSamples(1);
		}
		else {
			oilSampleInputs(true);
			noOilSamples(0);
		}
	});
	$("input[name='oilServiceCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			oilServiceInputs(false);
		}
		else {
			oilServiceInputs(true);
		}
	});
	$("input[name='healthChecksCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			//set cylinder number as value for cylinders
			engineTestRecordCylNo();
			healthChecksInputs(false);
		}
		else {
			engineTestRecordCylNo(true);
			healthChecksInputs(true);
		}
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
			setTimeout(function () {
				if ($("input[name='healthChecksCheck']:checkbox").prop("checked")) {
					engineTestRecordCylNo();
				}
			}, 500);
			//test record history table --> unhide container and send ajax call
			$("#engineTestRecord_testRecordHistoryDropDown").val("Test Records Only").change();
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
}