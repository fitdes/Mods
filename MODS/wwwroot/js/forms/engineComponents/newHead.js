function headLoad(formType, cylNo) {
	if (formType == "edt") {
		$("#newHead_description_input").prop("readonly", true);
		$("#newHead_description_input").addClass("fI_readOnly");
		conditionalDropDown('newHead', 'pn', 'manufacturer', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newHead', 'description', 'pn', 0, false, false); }, 100);
		if (cylNo > 0) {
			$("input:radio[name='headMeasCheck'][value='yes']").prop("checked", true);
			$("#newHeadCylNoInput").prop("disabled", false);
			$("#newHeadCylNoInput").prop("hidden", false);
			$("#newHeadCylNoDiv").prop("hidden", false);
			$("#newHeadTopHr").prop("hidden", false);
			$("#newHeadBottomHr").prop("hidden", false);
			for (var i = 1; i <= 12; i++) {
				if (i <= cylNo) {
					$("#newHeadCylVolDiv" + i).prop("hidden", false);
					$("#newHeadCylVolInput" + i).prop("disabled", false);
					$("#newHeadCylVolInput" + i).prop("hidden", false);
				}
				else {
					$("#newHeadCylVolDiv" + i).prop("hidden", true);
					$("#newHeadCylVolInput" + i).prop("disabled", true);
					$("#newHeadCylVolInput" + i).prop("hidden", true);
				}
			}
		}
	}
	else if (formType == "upd") {
		$("#newHead_manufacturer_dropDown").prop("disabled", true);
		$("#newHead_manufacturer_dropDown").addClass("fI_readOnly");
		$("#newHead_pn_input").prop("readonly", true);
		$("#newHead_pn_input").addClass("fI_readOnly");
		$("#newHead_description_input").prop("readonly", true);
		$("#newHead_description_input").addClass("fI_readOnly");
	}
}
function headListeners(formType) {
	//##### headmeas inputs #####
	//enter data - show cylno input
	$("input:radio[name='headMeasCheck']").on("change", function () {
		if ($("input:radio[name='headMeasCheck']:checked").val() == "yes") {
			$("#newHeadCylNoInput").prop("disabled", false);
			$("#newHeadCylNoInput").prop("hidden", false);
			$("#newHeadCylNoInput").val(0);
			$("#newHeadCylNoDiv").prop("hidden", false);
			$("#newHeadBottomHr").prop("hidden", false);
		} else {
			$("#newHeadCylNoInput").prop("disabled", true);
			$("#newHeadCylNoInput").prop("hidden", true);
			$("#newHeadCylNoInput").val(0);
			$("#newHeadCylNoDiv").prop("hidden", true);
			for (var i = 1; i <= 12; i++) {
				$("#newHeadCylVolDiv" + i).prop("hidden", true);
				$("#newHeadCylVolInput" + i).prop("disabled", true);
				$("#newHeadCylVolInput" + i).prop("hidden", true);
				$("#newHeadCylVolInput" + i).val("");
			}
			$("#newHeadTopHr").prop("hidden", true);
			$("#newHeadBottomHr").prop("hidden", true);
		}
	});

	//cyl no - show required number of cylvol inputs
	$("#newHeadCylNoInput").on("change keyup", function () {
		var cylNo = $("#newHeadCylNoInput").val();
		if (cylNo > 0) {
			$("#newHeadTopHr").prop("hidden", false);
			$("#newHeadBottomHr").prop("hidden", false);
		} else {
			$("#newHeadTopHr").prop("hidden", true);
			$("#newHeadBottomHr").prop("hidden", true);
		}
		for (var i = 1; i <= 12; i++) {
			if (i <= cylNo) {
				$("#newHeadCylVolDiv" + i).prop("hidden", false);
				$("#newHeadCylVolInput" + i).prop("disabled", false);
				$("#newHeadCylVolInput" + i).prop("hidden", false);
			}
			else {
				$("#newHeadCylVolDiv" + i).prop("hidden", true);
				$("#newHeadCylVolInput" + i).prop("disabled", true);
				$("#newHeadCylVolInput" + i).prop("hidden", true);
				$("#newHeadCylVolInput" + i).val("");
			}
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
		$("#newHead_manufacturer_dropDown").on("change", function () {
			conditionalDropDown('newHead', 'pn', 'manufacturer', null, null, 0);
			setTimeout(function () { $("#newHead_pn_dropDown").trigger("change"); }, 100);
		});

		//##### autofills #####
		$("#newHead_pn_dropDown").on("change", function () {
			conditionalAutoFill('newHead', 'description', 'pn', 0, false, false);
		});
	}

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newHead_manufacturer_dropDown").prop("disabled", false); });
}