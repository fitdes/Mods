function engineTestRecordListeners() {
	//##### accordion menus #####
	for (var i = 0; i <= 6; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### checkboxes #####
	$("input[name='testRecordCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			$("#testRecordDiv").prop("hidden", false);
			//also enable/disable inputs --> function in engineTestRecord.js
		}
		else {
			$("#testRecordDiv").prop("hidden", true);
		}
	});
	$("input[name='oilSampleCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			$("#oilSampleDiv").prop("hidden", false);
		}
		else {
			$("#oilSampleDiv").prop("hidden", true);
		}
	});
	$("input[name='oilServiceCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			$("#oilServiceDiv").prop("hidden", false);
		}
		else {
			$("#oilServiceDiv").prop("hidden", true);
		}
	});
	$("input[name='healthChecksCheck']:checkbox").on("click", function () {
		if ($(this).prop("checked")) {
			$("#healthChecksDiv").prop("hidden", false);
		}
		else {
			$("#healthChecksDiv").prop("hidden", true);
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
			conditionalAutoFill('engineTestRecord', 'engNum', 'engType', j);
			conditionalAutoFill('engineTestRecord', 'engNum', 'cylNum', j);
			//set cylinder number as value for cylinders
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	// ##### cylinder no #####
}