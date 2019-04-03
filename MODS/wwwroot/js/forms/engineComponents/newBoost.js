//function to manage hiding select dropdowns and showing text inputs for relevant inputs
function boostListeners() {
	//##### new or existing inputs #####
	//customer pn
	$("#newBoost_customerPn_newButton").on("click", function () { newExistingValue('newBoost', 'customerPn', 'new') });
	$("#newBoost_customerPn_existingButton").on("click", function () { newExistingValue('newBoost', 'customerPn', 'existing') });

	//##### conditional dropdowns #####
	$("#newBoost_type_dropDown").on("click", function () {
		conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
		setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
	});
	$("#newBoost_manufacturer_dropDown").on("click", function () {
		conditionalDropDown('newBoost', 'customerPn', 'type', 'manufacturer', null, 0);
		setTimeout(function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0); }, 100);
	});

	//##### conditional autofill #####
	//manufacturer pn
	$("#newBoost_customerPn_dropDown").on("click", function () { conditionalAutoFill('newBoost', 'manufacturerPn', 'customerPn', 0) });

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { formSubmit() });
}