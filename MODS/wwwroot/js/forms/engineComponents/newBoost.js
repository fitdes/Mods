//load
function boostLoad(formType) {
	if (formType == "edt") {
		$("#newBoost_manufacturerPn_input").prop("readonly", true);
		$("#newBoost_manufacturerPn_input").addClass("fI_readOnly");
		conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
		setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0, false, false); }, 100);
	}
	else if (formType == "upd") {
		$("#newBoost_type_dropDown").prop("disabled", true);
		$("#newBoost_type_dropDown").addClass("fI_readOnly");
		$("#newBoost_manufacturer_dropDown").prop("disabled", true);
		$("#newBoost_manufacturer_dropDown").addClass("fI_readOnly");
		$("#newBoost_customerPn_input").prop("readonly", true);
		$("#newBoost_customerPn_input").addClass("fI_readOnly");
		$("#newBoost_manufacturerPn_input").prop("readonly", true);
		$("#newBoost_manufacturerPn_input").addClass("fI_readOnly");
	}
}

//function to manage hiding select dropdowns and showing text inputs for relevant inputs
function boostListeners(formType) {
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
		$("#newBoost_type_dropDown").on("change", function () {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			//trigger listener for other dropdown after a short delay (to allow the DOM values to update)
			setTimeout(function () { ("#newBoost_customerPn_dropDown").trigger("change"); }, 100);
		});
		$("#newBoost_manufacturer_dropDown").on("change", function () {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { ("#newBoost_customerPn_dropDown").trigger("change"); }, 100);
		});
		//##### conditional autofill #####
		$("#newBoost_customerPn_dropDown").on("change", function () {
			conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0, false, false);
		});
	}

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () {
		$("#newBoost_type_dropDown").prop("disabled", false);
		$("#newBoost_manufacturer_dropDown").prop("disabled", false);
	});
}