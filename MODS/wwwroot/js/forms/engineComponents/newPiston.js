function pistonLoad(formType, pistonMeasCheck) {
	if (formType == "edt") {
		$("#newPiston_description_input").prop("readonly", true);
		$("#newPiston_description_input").addClass("fI_readOnly");
		conditionalDropDown('newPiston', 'pn', 'manufacturer', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newPiston', 'description', 'pn', 0, false, false); }, 100);
		if (pistonMeasCheck == "True") {
			$("input:radio[name='pistonMeasCheck'][value='yes']").prop("checked", true);
			$("#newPistonCrevVolInput").prop("disabled", false);
			$("#newPistonCrevVolInput").prop("hidden", false);
			$("#newPistonCrevVolDiv").prop("hidden", false);
			$("#newPistonButtGapInput").prop("disabled", false);
			$("#newPistonButtGapInput").prop("hidden", false);
			$("#newPistonButtGapDiv").prop("hidden", false);
			$("#newPistonCylVolInput").prop("disabled", false);
			$("#newPistonCylVolInput").prop("hidden", false);
			$("#newPistonCylVolDiv").prop("hidden", false);
			$("#newPistonRingGapInput").prop("disabled", false);
			$("#newPistonRingGapInput").prop("hidden", false);
			$("#newPistonRingGapDiv").prop("hidden", false);
			$("#newPistonCylNumInput").prop("disabled", false);
			$("#newPistonCylNumInput").prop("hidden", false);
			$("#newPistonCylNumDiv").prop("hidden", false);
			$("#newPistonHr").prop("hidden", false);
		}
	}
	if (formType == "upd") {
		$("#newPiston_manufacturer_dropDown").prop("disabled", true);
		$("#newPiston_manufacturer_dropDown").addClass("fI_readOnly");
		$("#newPiston_pn_input").prop("readonly", true);
		$("#newPiston_pn_input").addClass("fI_readOnly");
		$("#newPiston_description_input").prop("readonly", true);
		$("#newPiston_description_input").addClass("fI_readOnly");
	}
}
function pistonListeners(formType) {
	//##### pistonmeas inputs #####
	$("input:radio[name='pistonMeasCheck']").on("change", function () {
		if ($("input:radio[name='pistonMeasCheck']:checked").val() == "yes") {
			$("#newPistonCrevVolInput").prop("disabled", false);
			$("#newPistonCrevVolInput").prop("hidden", false);
			$("#newPistonCrevVolDiv").prop("hidden", false);
			$("#newPistonButtGapInput").prop("disabled", false);
			$("#newPistonButtGapInput").prop("hidden", false);
			$("#newPistonButtGapDiv").prop("hidden", false);
			$("#newPistonCylVolInput").prop("disabled", false);
			$("#newPistonCylVolInput").prop("hidden", false);
			$("#newPistonCylVolDiv").prop("hidden", false);
			$("#newPistonRingGapInput").prop("disabled", false);
			$("#newPistonRingGapInput").prop("hidden", false);
			$("#newPistonRingGapDiv").prop("hidden", false);
			$("#newPistonCylNumInput").prop("disabled", false);
			$("#newPistonCylNumInput").prop("hidden", false);
			$("#newPistonCylNumDiv").prop("hidden", false);
			$("#newPistonHr").prop("hidden", false);
		} else {
			$("#newPistonCrevVolInput").prop("disabled", true);
			$("#newPistonCrevVolInput").prop("hidden", true);
			$("#newPistonCrevVolDiv").prop("hidden", true);
			$("#newPistonButtGapInput").prop("disabled", true);
			$("#newPistonButtGapInput").prop("hidden", true);
			$("#newPistonButtGapDiv").prop("hidden", true);
			$("#newPistonCylVolInput").prop("disabled", true);
			$("#newPistonCylVolInput").prop("hidden", true);
			$("#newPistonCylVolDiv").prop("hidden", true);
			$("#newPistonRingGapInput").prop("disabled", true);
			$("#newPistonRingGapInput").prop("hidden", true);
			$("#newPistonRingGapDiv").prop("hidden", true);
			$("#newPistonCylNumInput").prop("disabled", true);
			$("#newPistonCylNumInput").prop("hidden", true);
			$("#newPistonCylNumDiv").prop("hidden", true);
			$("#newPistonHr").prop("hidden", true);
		}
	});

	//##### add focus event to dropdowns #####
	//$("select.formInput").on("focus", function () {
	//	$(this).data("previousValue", $(this).val());
	//	$(this).prop("selectedIndex", -1);
	//});
	//$("select.formInput").on("focusout", function () {
	//	if ($(this).prop("selectedIndex") == -1) {
	//		$(this).val($(this).data("previousValue"));
	//	}
	//});

	if (formType == "edt") {
		//##### conditional dropdowns #####
		$("#newPiston_manufacturer_dropDown").on("change", function () {
			conditionalDropDown('newPiston', 'pn', 'manufacturer', null, null, 0);
			setTimeout(function () { $("#newPiston_pn_dropDown").trigger("change"); }, 100);
		});
		//##### autofills #####
		$("#newPiston_pn_dropDown").on("change", function () {
			conditionalAutoFill('newPiston', 'description', 'pn', 0, false, false);
		});
	}

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newPiston_manufacturer_dropDown").prop("disabled", false); });
}