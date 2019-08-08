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
	//##### conditional dropdowns #####
	$("#newBoost_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0, false, false); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newBoost_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0, false, false); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### conditional autofill #####
	//manufacturer pn
	if (formType == "edt") {
		$("#newBoost_customerPn_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0, false, false)
			}
			$(this).data("dropDownClicks", !dropDownClicks);
		});
	}

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () {
		$("#newBoost_type_dropDown").prop("disabled", false);
		$("#newBoost_manufacturer_dropDown").prop("disabled", false);
	});
}