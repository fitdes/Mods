function camLoad(formType, typeValue) {
	if (formType == "edt") {
		conditionalDropDown('newCam', 'pn', 'type', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newCam', 'description', 'pn', 0); }, 100);
		$("#newCam_type_dropDown").prop("disabled", true);
		$("#newCam_partNo_input").prop("readonly", true);
		$("#newCam_partNo_input").removeClass("input");
		$("#newCam_partNo_input").addClass("readonlyInput");
		$("#newCam_description_input").prop("readonly", true);
		$("#newCam_description_input").removeClass("input");
		$("#newCam_description_input").addClass("readonlyInput");
	}
	else if (formType == "upd" || formType == "edt") {
		$("#newCam_type_dropDown").val(typeValue);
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