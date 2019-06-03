//load
function boostLoad(formType) {
	if (formType == "edt") {
		conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
		setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
	}
	else if (formType == "upd") {
		$("#newBoost_type_dropDown").prop("disabled", true);
		$("#newBoost_manufacturer_dropDown").prop("disabled", true);
		$("#newBoost_customerPn_input").prop("readonly", true);
		$("#newBoost_customerPn_input").removeClass("input");
		$("#newBoost_customerPn_input").addClass("readonlyInput");
		$("#newBoost_manufacturerPn_input").prop("readonly", true);
		$("#newBoost_manufacturerPn_input").removeClass("input");
		$("#newBoost_manufacturerPn_input").addClass("readonlyInput");
	}
}
//function to manage hiding select dropdowns and showing text inputs for relevant inputs
function boostListeners(formType) {
	//##### conditional dropdowns #####
	$("#newBoost_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newBoost_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### conditional autofill #####
	//manufacturer pn
	if (formType == "edt") {
		$("#newBoost_customerPn_dropDown").on("click", function () {
			var dropDownClicks = $(this).data("dropDownClicks");
			if (dropDownClicks) {
				conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0)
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