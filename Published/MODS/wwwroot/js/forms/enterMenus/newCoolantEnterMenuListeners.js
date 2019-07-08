function newCoolantEnterMenuListeners() {
	//##### buttons #####
	//edit
	$(".entermenu_editbutton").on("click", function () {
		showEditOnly();
	});
	//##### accordion buttons (filter menus) #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordion_button").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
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
	//edit
	$("#edit_reset").on("click", function () {
		filterInput_hideall('entermenu_editfilter_value_container');
	});
	$("#edit_type").on("click", function () {
		filterInputDropDown(1, "Edit");
	});
	$("#edit_coolantRatio").on("click", function () {
		filterInputDropDown(2, "Edit");
	});
	$("#edit_productCode").on("click", function () {
		filterInputDropDown(3, "Edit");
	});
}