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
		}
		else {
			oilSampleInputs(true);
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
			healthChecksInputs(false);
		}
		else {
			healthChecksInputs(true);
		}
	});
	// ##### engine config form #####
	$("input[name='hardwareChangeCheck']:radio").on("change", function () {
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
			conditionalAutoFill('engineTestRecord', 'engType', 'engNum', 0);
			conditionalAutoFill('engineTestRecord', 'cylNum', 'engNum', 0);
			//set cylinder number as value for cylinders
			setTimeout(function () { cylinderNo(); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
}