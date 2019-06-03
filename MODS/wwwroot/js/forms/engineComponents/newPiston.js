function pistonLoad(formType, pistonMeasCheck) {
	if (formType == "edt") {
		conditionalDropDown('newPiston', 'pn', 'manufacturer', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newPiston', 'description', 'pn', 0); }, 100);
		if (pistonMeasCheck == "True") {
			$("input:radio[name='PistonMeasCheck'][value='yes']").prop("checked", true);
			$("#newPiston_crevvol").prop("disabled", false);
			$("#newPiston_crevvol").prop("hidden", false);
			$("#newPiston_crevvoltitle").prop("hidden", false);
			$("#newPiston_buttgap").prop("disabled", false);
			$("#newPiston_buttgap").prop("hidden", false);
			$("#newPiston_buttgaptitle").prop("hidden", false);
			$("#newPiston_cylvol").prop("disabled", false);
			$("#newPiston_cylvol").prop("hidden", false);
			$("#newPiston_cylvoltitle").prop("hidden", false);
			$("#newPiston_ringgap").prop("disabled", false);
			$("#newPiston_ringgap").prop("hidden", false);
			$("#newPiston_ringgaptitle").prop("hidden", false);
			$("#newPiston_cylnum").prop("disabled", false);
			$("#newPiston_cylnum").prop("hidden", false);
			$("#newPiston_cylnumtitle").prop("hidden", false);
			$("#newPiston_hrmeas").prop("hidden", false);
		}
	}
	if (formType == "upd") {
		$("#newPiston_manufacturer_dropDown").prop("disabled", true);
		$("#newPiston_partNo_input").prop("readonly", true);
		$("#newPiston_partNo_input").removeClass("input");
		$("#newPiston_partNo_input").addClass("readonlyInput");
		$("#newPiston_description_input").prop("readonly", true);
		$("#newPiston_description_input").removeClass("input");
		$("#newPiston_description_input").addClass("readonlyInput");
	}
}
function pistonListeners(formType) {
	//##### pistonmeas inputs #####
	$("input:radio[name='PistonMeasCheck']").on("change", function () {
		if ($("input:radio[name='PistonMeasCheck']:checked").val() == "yes") {
			$("#newPiston_crevvol").prop("disabled", false);
			$("#newPiston_crevvol").prop("hidden", false);
			$("#newPiston_crevvoltitle").prop("hidden", false);
			$("#newPiston_buttgap").prop("disabled", false);
			$("#newPiston_buttgap").prop("hidden", false);
			$("#newPiston_buttgaptitle").prop("hidden", false);
			$("#newPiston_cylvol").prop("disabled", false);
			$("#newPiston_cylvol").prop("hidden", false);
			$("#newPiston_cylvoltitle").prop("hidden", false);
			$("#newPiston_ringgap").prop("disabled", false);
			$("#newPiston_ringgap").prop("hidden", false);
			$("#newPiston_ringgaptitle").prop("hidden", false);
			$("#newPiston_cylnum").prop("disabled", false);
			$("#newPiston_cylnum").prop("hidden", false);
			$("#newPiston_cylnumtitle").prop("hidden", false);
			$("#newPiston_hrmeas").prop("hidden", false);
		} else {
			$("#newPiston_crevvol").prop("disabled", true);
			$("#newPiston_crevvol").prop("hidden", true);
			$("#newPiston_crevvoltitle").prop("hidden", true);
			$("#newPiston_buttgap").prop("disabled", true);
			$("#newPiston_buttgap").prop("hidden", true);
			$("#newPiston_buttgaptitle").prop("hidden", true);
			$("#newPiston_cylvol").prop("disabled", true);
			$("#newPiston_cylvol").prop("hidden", true);
			$("#newPiston_cylvoltitle").prop("hidden", true);
			$("#newPiston_ringgap").prop("disabled", true);
			$("#newPiston_ringgap").prop("hidden", true);
			$("#newPiston_ringgaptitle").prop("hidden", true);
			$("#newPiston_cylnum").prop("disabled", true);
			$("#newPiston_cylnum").prop("hidden", true);
			$("#newPiston_cylnumtitle").prop("hidden", true);
			$("#newPiston_hrmeas").prop("hidden", true);
		}
	});

	//##### conditional dropdowns #####
	$("#newPiston_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newPiston', 'pn', 'manufacturer', null, null, 0);
			setTimeout(function () { conditionalAutoFill('newPiston', 'description', 'pn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### autofills #####
	$("#newPiston_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalAutoFill('newPiston', 'description', 'pn', 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newPiston_manufacturer_dropDown").prop("disabled", false); });
}