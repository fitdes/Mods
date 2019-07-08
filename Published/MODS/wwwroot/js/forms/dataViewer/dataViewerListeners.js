function dataViewerListeners() {
	//##### accordion menus #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordion_button").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
	$("#sortSubmit").on("click", function () {
		tableFilterSort('sort', null);
		accordionMenu(0);
	});
	$("#sortReset").on("click", function () {
		tableFilterSort('resetSort', null);
		accordionMenu(0);
	});
	$("#filterRowSubmit").on("click", function () {
		tableFilterSort('filterRow', null);
		accordionMenu(1);
	});
	$("#filterRowReset").on("click", function () {
		tableFilterSort('resetFilterRow', null);
		accordionMenu(1);
	});
	//##### filter radio buttons #####
	$("#eng_default").on("click", function () {
		filterInputHideAll('viewmenu_filter_value_container');
	});
	$("#eng_engNumb").on("click", function () {
		filterInputDropDown(0);
	});
	$("#eng_engDesc").on("click", function () {
		filterInputDropDown(1);
	});
	$("#eng_project").on("click", function () {
		filterInputDropDown(2);
	});
	$("#eng_location").on("click", function () {
		filterInputDropDown(3);
	});
	$("#eng_user").on("click", function () {
		filterInputDropDown(4);
	});
	$("#eng_date").on("click", function () {
		filterInputDropDown(5);
	});
	$("#eng_engType").on("click", function () {
		filterInputDropDown(6);
	});
}