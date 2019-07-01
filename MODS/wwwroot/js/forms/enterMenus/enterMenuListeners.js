function enterMenuListeners() {
	//##### buttons #####
	//update
	$("#updateButton").on("click", function () {
		showUpdate();
	});
	//edit
	$("#editButton").on("click", function () {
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
	$("#fS_updateResetButton").on("click", function () {
		tableFilterSort('resetFilterRow', 'update');
		accordionMenu(0);
	});
	//edit
	$("#fS_editSubmit").on("click", function () {
		tableFilterSort('filterRow', 'edit');
		accordionMenu(1);
	});
	$("#fS_editResetButton").on("click", function () {
		tableFilterSort('resetFilterRow', 'edit');
		accordionMenu(1);
	});
}