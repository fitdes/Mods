function injListeners() {
	//##### new or existing inputs #####
	$("#newInj_pn_newButton").on("click", function () {
		newExistingValue('newInj', 'pn', 'new');
		$("#newInj_qstat").prop("disabled", false);
		$("#newInj_qstat").prop("hidden", false);
		$("#newInj_qstattitle").prop("hidden", false);
		$("#newInj_maxpress").prop("disabled", false);
		$("#newInj_maxpress").prop("hidden", false);
		$("#newInj_maxpresstitle").prop("hidden", false);
		$("#newInj_nozcnt").prop("disabled", false);
		$("#newInj_nozcnt").prop("hidden", false);
		$("#newInj_nozcnttitle").prop("hidden", false);
	});
	$("#newInj_pn_existingButton").on("click", function () {
		newExistingValue('newInj', 'pn', 'existing');
		$("#newInj_qstat").prop("disabled", true);
		$("#newInj_qstat").prop("hidden", true);
		$("#newInj_qstattitle").prop("hidden", true);
		$("#newInj_maxpress").prop("disabled", true);
		$("#newInj_maxpress").prop("hidden", true);
		$("#newInj_maxpresstitle").prop("hidden", true);
		$("#newInj_nozcnt").prop("disabled", true);
		$("#newInj_nozcnt").prop("hidden", true);
		$("#newInj_nozcnttitle").prop("hidden", true);
	});

	//##### conditional dropdowns #####
	$("#newInj_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newInj_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { formSubmit() });
}