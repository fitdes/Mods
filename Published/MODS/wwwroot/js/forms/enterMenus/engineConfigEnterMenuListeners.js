function engineConfigEnterMenuListeners() {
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
		var accordion = $(".accordion_button").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
		//update
	$("#updateSubmit").on("click", function () {
		tableFilterSort('filterRow', 'update');
		accordionMenu(0);
	});
	$("#updateReset").on("click", function () {
		tableFilterSort('resetFilterRow', 'update');
		accordionMenu(0);
	});
		//edit
	$("#editSubmit").on("click", function () {
		tableFilterSort('filterRow', 'edit');
		accordionMenu(1);
	});
	$("#editReset").on("click", function () {
		tableFilterSort('resetFilterRow', 'edit');
		accordionMenu(1);
	});
	//##### filter radio buttons #####
		//update
	$("#update_reset").on("click", function () {
		filterInput_hideall('entermenu_updatefilter_value_container');
	});
	$("#update_engNumb").on("click", function () {
		filterInputDropDown(1, "Update");
	});
	$("#update_engDesc").on("click", function () {
		filterInputDropDown(2, "Update");
	});
	$("#update_project").on("click", function () {
		filterInputDropDown(3, "Update");
	});
	$("#update_location").on("click", function () {
		filterInputDropDown(4, "Update");
	});
	$("#update_user").on("click", function () {
		filterInputDropDown(5, "Update");
	});
	$("#update_date").on("click", function () {
		filterInputDropDown(6, "Update");
	});
		//edit
	$("#edit_reset").on("click", function () {
		filterInput_hideall('entermenu_editfilter_value_container');
	});
	$("#edit_engNumb").on("click", function () {
		filterInputDropDown(1, "Edit");
	});
	$("#edit_engDesc").on("click", function () {
		filterInputDropDown(2, "Edit");
	});
	$("#edit_project").on("click", function () {
		filterInputDropDown(3, "Edit");
	});
	$("#edit_location").on("click", function () {
		filterInputDropDown(4, "Edit");
	});
	$("#edit_user").on("click", function () {
		filterInputDropDown(5, "Edit");
	});
	$("#edit_date").on("click", function () {
		filterInputDropDown(6, "Edit");
	});
}