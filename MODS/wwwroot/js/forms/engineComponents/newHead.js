function headListeners() {
	//##### new/existing buttons #####
	$("#newHead_pn_newButton").on("click", function () {
		newExistingValue('newHead', 'pn', 'new');
		$(".newcomponent_radio").prop("disabled", false);
		$(".newcomponent_radio").prop("hidden", false);
		$(".newcomponent_radiotext").prop("hidden", false);
		$("#newhead_radiotitle").prop("hidden", false);
		$("input:radio[name='HeadMeasCheck'][value='no']").prop("checked", true);
		for (var i = 1; i <= 12; i++) {
			$("#newhead_cylindertitle" + i).prop("hidden", true);
			$("#newhead_cylvol" + i).prop("disabled", true);
			$("#newhead_cylvol" + i).prop("hidden", true);
			$("#newhead_cylvol" + i).val("");
		}
	});
	$("#newHead_pn_existingButton").on("click", function () {
		newExistingValue('newHead', 'pn', 'existing');
		conditionalAutoFill('newHead', 'description', 'pn', 0);
		$(".newcomponent_radio").prop("disabled", true);
		$(".newcomponent_radio").prop("hidden", true);
		$(".newcomponent_radiotext").prop("hidden", true);
		$("#newhead_radiotitle").prop("hidden", true);
	});

	//##### headmeas inputs #####
	//enter data

	//cyl no

	//##### conditional dropdowns #####
	$("#newHead_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newHead', 'pn', 'manufacturer', null, null, 0);
			setTimeout(function () { conditionalAutoFill('newHead', 'description', 'pn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### autofills #####
	$("#newHead_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalAutoFill('newHead', 'description', 'pn', 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { formSubmit() });
}