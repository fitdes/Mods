function camLoad(formType, typeValue) {
	if (formType == "upd" || formType == "edt") {
		$("#newCam_type_dropDown").val(typeValue);
	}
	if (formType == "edt") {
		conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newCam', 'description', 'pn', 0); }, 100);
	}
	if (formType == "upd") {
		$("#newCam_type_dropDown").prop("disabled", true);
		$("#newCam_pn_input").prop("readonly", true);
		$("#newCam_pn_input").removeClass("formInput");
		$("#newCam_pn_input").addClass("fI_readOnly");
		$("#newCam_description_input").prop("readonly", true);
		$("#newCam_description_input").removeClass("formInput");
		$("#newCam_description_input").addClass("fI_readOnly");
		$("#newCam_duration_input").prop("readonly", true);
		$("#newCam_duration_input").removeClass("formInput");
		$("#newCam_duration_input").addClass("fI_readOnly");
		$("#newCam_maxLift_input").prop("readonly", true);
		$("#newCam_maxLift_input").removeClass("formInput");
		$("#newCam_maxLift_input").addClass("fI_readOnly");
	}
}
function camListeners(formType) {
	//##### conditional dropdowns #####
	$("#newCam_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
			setTimeout(function () { conditionalAutoFill('newCam', 'description', 'pn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### autofills #####
	$("#newCam_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalAutoFill('newCam', 'description', 'pn', 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newCam_type_dropDown").prop("disabled", false);});
}