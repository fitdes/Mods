function dataViewerListeners() {
	//##### accordion menus #####
	for (var i = 0; i <= 1; i++) {
		var accordion = $(".accordionButton").eq(i);
		let j = i;
		$(accordion).on("click", function () { accordionMenu(j) });
	}
	//##### submit/reset buttons #####
	$("#fS_sortSubmit").on("click", function () {
		tableFilterSort('sort', null);
		accordionMenu(0);
	});
	$("#fS_sortReset").on("click", function () {
		tableFilterSort('resetSort', null);
		accordionMenu(0);
	});
	$("#fS_filterRowSubmit").on("click", function () {
		tableFilterSort('filterRow', null);
		accordionMenu(1);
	});
	$("#fS_filterRowReset").on("click", function () {
		tableFilterSort('resetFilterRow', null);
		accordionMenu(1);
	});
	//##### filter radio buttons #####
	$("#eng_default").on("click", function () {
		filterInputHideAll('fS_filter');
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