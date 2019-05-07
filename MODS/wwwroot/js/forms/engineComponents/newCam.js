function camListeners() {
	//##### new/existing buttons #####
	$("#newCam_pn_newButton").on("click", function () {
		newExistingValue('newCam', 'pn', 'new');
		$("#newCam_duration_input").prop("disabled", false);
		$("#newCam_duration_input").prop("hidden", false);
		$("#newCam_duration_title").prop("hidden", false);
		$("#newCam_maxLift_input").prop("disabled", false);
		$("#newCam_maxLift_input").prop("hidden", false);
		$("#newCam_maxLift_title").prop("hidden", false);
		$("#newCam_profile_input").prop("disabled", false);
		$("#newCam_profile_input").prop("hidden", false);
		$("#newCam_profile_title").prop("hidden", false);
	});
	$("#newCam_pn_existingButton").on("click", function () {
		newExistingValue('newCam', 'pn', 'existing');
		$("#newCam_duration_input").prop("disabled", true);
		$("#newCam_duration_input").prop("hidden", true);
		$("#newCam_duration_title").prop("hidden", true);
		$("#newCam_maxLift_input").prop("disabled", true);
		$("#newCam_maxLift_input").prop("hidden", true);
		$("#newCam_maxLift_title").prop("hidden", true);
		$("#newCam_profile_input").prop("disabled", true);
		$("#newCam_profile_input").prop("hidden", true);
		$("#newCam_profile_title").prop("hidden", true);
		conditionalAutoFill('newCam', 'description', 'pn', 0);
	});

	//##### conditional dropdowns #####
	$("#newCam_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
			setTimeout(function () { conditionalAutoFill('newCam', 'description', 'pn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### autofills #####
	$("#newCam_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalAutoFill('newCam', 'description', 'pn', 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { formSubmit() });
}