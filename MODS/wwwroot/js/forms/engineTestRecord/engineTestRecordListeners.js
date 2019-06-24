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
	//##### engine config form #####
	$("input[name='hardwareChangeCheck']:radio").on("change", function () {
		if ($(this).val() == "yes") {
			redirectEngineConfig();
		}
	});
}