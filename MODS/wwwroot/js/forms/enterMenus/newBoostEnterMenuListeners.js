function newBoostEnterMenuListeners() {
	//##### filter radio buttons #####
	//update
	$("#fS_updateReset").on("click", function () {
		filterInputHideAll('fS_update');
	});
	$("#fS_updateBoostingType").on("click", function () {
		filterInputDropDown(1, "Update");
	});
	$("#fS_updateManufacturer").on("click", function () {
		filterInputDropDown(2, "Update");
	});
	$("#fS_updateCustomerPn").on("click", function () {
		filterInputDropDown(3, "Update");
	});
	$("#fS_updateManufacturerPn").on("click", function () {
		filterInputDropDown(4, "Update");
	});
	//edit
	$("#fS_editReset").on("click", function () {
		filterInputHideAll('fS_edit');
	});
	$("#fS_editBoostingType").on("click", function () {
		filterInputDropDown(1, "Edit");
	});
	$("#fS_editManufacturer").on("click", function () {
		filterInputDropDown(2, "Edit");
	});
	$("#fS_editCustomerPn").on("click", function () {
		filterInputDropDown(3, "Edit");
	});
	$("#fS_editManufacturerPn").on("click", function () {
		filterInputDropDown(4, "Edit");
	});
	$("#fS_editSerialNo").on("click", function () {
		filterInputDropDown(5, "Edit");
	});
	$("#fS_editDate").on("click", function () {
		filterInputDropDown(6, "Edit");
	});
}