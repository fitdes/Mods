//function to manage hiding select dropdowns and showing text inputs for relevant inputs
function boostListeners() {
	//##### new or existing inputs #####
	//customer pn
	$("#newBoost_customerPn_newButton").on("click", function () { newExistingValue('newBoost', 'customerPn', 'new') });
	$("#newBoost_customerPn_existingButton").on("click", function () {
		newExistingValue('newBoost', 'customerPn', 'existing');
		conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0);
	});

	//##### conditional dropdowns #####
	$("#newBoost_type_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});
	$("#newBoost_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
			setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### conditional autofill #####
	//manufacturer pn
	$("#newBoost_customerPn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks) {
			conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0)
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { formSubmit() });
}