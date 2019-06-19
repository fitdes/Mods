function engineConfigEnterMenuListeners() {
	//##### filter radio buttons #####
		//update
	$("#fS_updateReset").on("click", function () {
		filterInputHideAll('fS_update');
	});
	$("#fS_updateEngNumb").on("click", function () {
		filterInputDropDown(1, "Update");
	});
	$("#fS_updateEngDesc").on("click", function () {
		filterInputDropDown(2, "Update");
	});
	$("#fS_updateProjectCode").on("click", function () {
		filterInputDropDown(3, "Update");
	});
	$("#fS_updateLocation").on("click", function () {
		filterInputDropDown(4, "Update");
	});
	$("#fS_updateUser").on("click", function () {
		filterInputDropDown(5, "Update");
	});
	$("#fS_updateDate").on("click", function () {
		filterInputDropDown(6, "Update");
	});
		//edit
	$("#fS_editReset").on("click", function () {
		filterInputHideAll('fS_edit');
	});
	$("#fS_editEngNumb").on("click", function () {
		filterInputDropDown(1, "Edit");
	});
	$("#fS_editEngDesc").on("click", function () {
		filterInputDropDown(2, "Edit");
	});
	$("#fS_editProjectCode").on("click", function () {
		filterInputDropDown(3, "Edit");
	});
	$("#fS_editLocation").on("click", function () {
		filterInputDropDown(4, "Edit");
	});
	$("#fS_editUser").on("click", function () {
		filterInputDropDown(5, "Edit");
	});
	$("#fS_editDate").on("click", function () {
		filterInputDropDown(6, "Edit");
	});
}