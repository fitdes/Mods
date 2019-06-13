function newCoolantEnterMenuListeners() {
	//##### buttons #####
	//edit
	$(".entermenu_editbutton").on("click", function () {
		showEditOnly();
	});
	//##### accordion buttons (filter menus) #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
	//edit
	$("#fS_editSubmit").on("click", function () {
		tableFilterSort('filterRow', 'edit');
		accordionMenu(1);
	});
	$("#fS_editResetButton").on("click", function () {
		tableFilterSort('resetFilterRow', 'edit');
		accordionMenu(1);
	});
	//##### filter radio buttons #####
	//edit
	$("#fS_editReset").on("click", function () {
		filterInputHideAll('fS_edit');
	});
	$("#fS_editType").on("click", function () {
		filterInputDropDown(1, "Edit");
	});
	$("#fS_editCoolantRatio").on("click", function () {
		filterInputDropDown(2, "Edit");
	});
	$("#fS_editProductCode").on("click", function () {
		filterInputDropDown(3, "Edit");
	});
}