function injLoad(formType, injType) {
	if (formType == "upd") {
		$("#newInj_type_dropDown").val(injType);
		$("#newInj_type_dropDown").prop("disabled", true);
		$("#newInj_type_dropDown").addClass("fI_readOnly");
		$("#newInj_manufacturer_dropDown").prop("disabled", true);
		$("#newInj_manufacturer_dropDown").addClass("fI_readOnly");
		$("#newInj_pn_input").prop("readonly", true);
		$("#newInj_pn_input").addClass("fI_readOnly");
		$("#newInj_description_input").prop("readonly", true);
		$("#newInj_description_input").addClass("fI_readOnly");
	}
	else if (formType == "edt") {
		$("#newInj_type_dropDown").val(injType);
		conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
	}
}

function injListeners(formType) {
	//##### conditional dropdowns #####
	$("#newInj_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newInj_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () {
		$("#newInj_type_dropDown").prop("disabled", false);
		$("#newInj_manufacturer_dropDown").prop("disabled", false);
	});
}