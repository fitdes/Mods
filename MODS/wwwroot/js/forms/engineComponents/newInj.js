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
		$("#newInj_type_dropDown").on("change", function () {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { $("#newInj_pn_dropDown").trigger("change"); }, 100);
		});
		$("#newInj_manufacturer_dropDown").on("change", function () {
			conditionalDropDown('newInj', 'pn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { $("#newInj_pn_dropDown").trigger("change"); }, 100);
		});
		//conditional autofills
		$("#newInj_pn_dropDown").on("change", function () {
			conditionalAutoFill('newInj', 'nozzleCount', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'qStatRefPress', 'pn', 0, false, false);
			conditionalAutoFill('newInj', 'maxPress', 'pn', 0, false, false);
		});
	}
	
	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () {
		$("#newInj_type_dropDown").prop("disabled", false);
		$("#newInj_manufacturer_dropDown").prop("disabled", false);
	});
}