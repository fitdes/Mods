function injLoad(formType, injType) {
	if (formType == "upd") {
		$("#newInj_type_dropDown").val(injType);
		$("#newInj_type_dropDown").prop("disabled", true);
		$("#newInj_type_dropDown").addClass("fI_readOnly");
		$("#newInj_manufacturer_dropDown").prop("disabled", true);
		$("#newInj_manufacturer_dropDown").addClass("fI_readOnly");
		$("#newInj_pn_input").prop("readonly", true);
		$("#newInj_pn_input").addClass("fI_readOnly");
		$("#newInj_nozzleCount_input").prop("readonly", true);
		$("#newInj_nozzleCount_input").addClass("fI_readOnly");
		$("#newInj_qStatRefPress_input").prop("readonly", true);
		$("#newInj_qStatRefPress_input").addClass("fI_readOnly");
		$("#newInj_maxPress_input").prop("readonly", true);
		$("#newInj_maxPress_input").addClass("fI_readOnly");
	}
	else if (formType == "edt") {
		$("#newInj_nozzleCount_input").prop("readonly", true);
		$("#newInj_nozzleCount_input").addClass("fI_readOnly");
		$("#newInj_qStatRefPress_input").prop("readonly", true);
		$("#newInj_qStatRefPress_input").addClass("fI_readOnly");
		$("#newInj_maxPress_input").prop("readonly", true);
		$("#newInj_maxPress_input").addClass("fI_readOnly");
		$("#newInj_type_dropDown").val(injType);
		conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		setTimeout(function () {
			conditionalAutoFill('newInj', 'nozzleCount', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'qStatRefPress', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'maxPress', 'pn', 0, false, false);
		}, 100);
	}
}

function injListeners(formType) {
	//##### conditional dropdowns #####
	$("#newInj_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
			setTimeout(function () {
				conditionalAutoFill('newInj', 'nozzleCount', 'pn', 0, false, false);
				conditionalAutoFill('newInj', 'qStatRefPress', 'pn', 0, false, false);
				conditionalAutoFill('newInj', 'maxPress', 'pn', 0, false, false);
			}, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newInj_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
			setTimeout(function () {
				conditionalAutoFill('newInj', 'nozzleCount', 'pn', 0, false, false);
				conditionalAutoFill('newInj', 'qStatRefPress', 'pn', 0, false, false);
				conditionalAutoFill('newInj', 'maxPress', 'pn', 0, false, false);
			}, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//conditional autofills
	$("#newInj_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalAutoFill('newInj', 'nozzleCount', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'qStatRefPress', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'maxPress', 'pn', 0, false, false);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () {
		$("#newInj_type_dropDown").prop("disabled", false);
		$("#newInj_manufacturer_dropDown").prop("disabled", false);
	});
}