function newBoostEnterMenuListeners() {
	//##### buttons #####
	//update
	$(".entermenu_updatebutton").on("click", function () {
		showUpdate();
	});
	//edit
	$(".entermenu_editbutton").on("click", function () {
		showEdit();
	});
	//##### accordion buttons (filter menus) #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
	//update
	$("#fS_updateSubmit").on("click", function () {
		tableFilterSort('filterRow', 'update');
		accordionMenu(0);
	});
	$("#fS_updateReset").on("click", function () {
		tableFilterSort('resetFilterRow', 'update');
		accordionMenu(0);
	});
	//edit
	$("#fS_editSubmit").on("click", function () {
		tableFilterSort('filterRow', 'edit');
		accordionMenu(1);
	});
	$("#fS_editReset").on("click", function () {
		tableFilterSort('resetFilterRow', 'edit');
		accordionMenu(1);
	});
	//##### filter radio buttons #####
	//update
	$("#fS_updateReset").on("click", function () {
		filterInput_hideall('entermenu_updatefilter_value_container');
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
		filterInput_hideall('entermenu_editfilter_value_container');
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