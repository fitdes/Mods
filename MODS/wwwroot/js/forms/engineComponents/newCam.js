function camLoad(formType, typeValue) {
	if (formType == "upd" || formType == "edt") {
		$("#newCam_type_dropDown").val(typeValue);
	}
	if (formType == "edt") {
		$("#newCam_description_input").prop("readonly", true);
		$("#newCam_description_input").addClass("fI_readOnly");
		$("#newCam_duration_input").prop("readonly", true);
		$("#newCam_duration_input").addClass("fI_readOnly");
		$("#newCam_maxLift_input").prop("readonly", true);
		$("#newCam_maxLift_input").addClass("fI_readOnly");
		conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
		setTimeout(function () {
			conditionalAutoFill('newCam', 'description', 'pn', 0, false, false);
			conditionalAutoFill('newCam', 'duration', 'pn', 0, false, false);
			conditionalAutoFill('newCam', 'maxLift', 'pn', 0, false, false);
		}, 100);
	}
	if (formType == "upd") {
		$("#newCam_type_dropDown").prop("disabled", true);
		$("#newCam_type_dropDown").addClass("fI_readOnly");
		$("#newCam_pn_input").prop("readonly", true);
		$("#newCam_pn_input").addClass("fI_readOnly");
		$("#newCam_description_input").prop("readonly", true);
		$("#newCam_description_input").addClass("fI_readOnly");
		$("#newCam_duration_input").prop("readonly", true);
		$("#newCam_duration_input").addClass("fI_readOnly");
		$("#newCam_maxLift_input").prop("readonly", true);
		$("#newCam_maxLift_input").addClass("fI_readOnly");
	}
}
function camListeners(formType) {
	//##### add focus event to dropdowns #####
	//$("select.formInput").on("focus", function () {
	//	$(this).data("previousValue", $(this).val());
	//	$(this).prop("selectedIndex", -1);
	//});
	//$("select.formInput").on("focusout", function () {
	//	if ($(this).prop("selectedIndex") == -1) {
	//		$(this).val($(this).data("previousValue"));
	//	}
	//});
	if (formType == "edt") {
		//##### conditional dropdowns #####
		$("#newCam_type_dropDown").on("change", function () {
			conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
			setTimeout(function () { $("#newCam_pn_dropDown").trigger("change") }, 100);
		});

		//##### autofills #####
		$("#newCam_pn_dropDown").on("change", function () {
			conditionalAutoFill('newCam', 'description', 'pn', 0, false, false);
			conditionalAutoFill('newCam', 'duration', 'pn', 0, false, false);
			conditionalAutoFill('newCam', 'maxLift', 'pn', 0, false, false);
		});
	}

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newCam_type_dropDown").prop("disabled", false);});
}