function headLoad(formType, cylNo) {
	if (formType == "edt") {
		conditionalDropDown('newHead', 'pn', 'manufacturer', null, null, 0);
		setTimeout(function () { conditionalAutoFill('newHead', 'description', 'pn', 0); }, 200);
		if (cylNo > 0) {
			$("input:radio[name='HeadMeasCheck'][value='yes']").prop("checked", true);
			$("#newhead_cylinders").prop("disabled", false);
			$("#newhead_cylinders").prop("hidden", false);
			$("#newhead_cylinderstitle").prop("hidden", false);
			$("#newhead_hrtop").prop("hidden", false);
			$("#newhead_hrbottom").prop("hidden", false);
			for (var i = 1; i <= 12; i++) {
				if (i <= cylNo) {
					$("#newhead_cylvoltitle" + i).prop("hidden", false);
					$("#newhead_cylvol" + i).prop("disabled", false);
					$("#newhead_cylvol" + i).prop("hidden", false);
					$("#newhead_hr" + i).prop("hidden", false);
				}
				else {
					$("#newhead_cylvoltitle" + i).prop("hidden", true);
					$("#newhead_cylvol" + i).prop("disabled", true);
					$("#newhead_cylvol" + i).prop("hidden", true);
					$("#newhead_hr" + i).prop("hidden", true);
				}
			}
		}
		else if (formType == "upd") {
			$("#newHead_manufacturer_dropDown").prop("disabled", true);
			$("#newHead_partNo_input").prop("readonly", true);
			$("#newHead_partNo_input").removeClass("input");
			$("#newHead_partNo_input").addClass("readonlyInput");
			$("#newHead_description_input").prop("readonly", true);
			$("#newHead_description_input").removeClass("input");
			$("#newHead_description_input").addClass("readonlyInput");
		}
	}
}
function headListeners(formType) {
	//##### headmeas inputs #####
	//enter data - show cylno input
	$("input:radio[name='HeadMeasCheck']").on("change", function () {
		if ($("input:radio[name='HeadMeasCheck']:checked").val() == "yes") {
			$("#newhead_cylinders").prop("disabled", false);
			$("#newhead_cylinders").prop("hidden", false);
			$("#newhead_cylinders").val(0);
			$("#newhead_cylinderstitle").prop("hidden", false);
			$("#newhead_hrbottom").prop("hidden", false);
		} else {
			$("#newhead_cylinders").prop("disabled", true);
			$("#newhead_cylinders").prop("hidden", true);
			$("#newhead_cylinders").val(0);
			$("#newhead_cylinderstitle").prop("hidden", true);
			for (var i = 1; i <= 12; i++) {
				$("#newhead_cylvoltitle" + i).prop("hidden", true);
				$("#newhead_cylvol" + i).prop("disabled", true);
				$("#newhead_cylvol" + i).prop("hidden", true);
				$("#newhead_cylvol" + i).val("");
				$("#newhead_hr" + i).prop("hidden", true);
			}
			$("#newhead_hrtop").prop("hidden", true);
			$("#newhead_hrbottom").prop("hidden", true);
		}
	});

	//cyl no - show required number of cylvol inputs
	$("#newhead_cylinders").on("change keyup", function () {
		var cylNo = $("#newhead_cylinders").val();
		if (cylNo > 0) {
			$("#newhead_hrtop").prop("hidden", false);
			$("#newhead_hrbottom").prop("hidden", false);
		} else {
			$("#newhead_hrtop").prop("hidden", true);
			$("#newhead_hrbottom").prop("hidden", true);
		}
		for (var i = 1; i <= 12; i++) {
			if (i <= cylNo) {
				$("#newhead_cylvoltitle" + i).prop("hidden", false);
				$("#newhead_cylvol" + i).prop("disabled", false);
				$("#newhead_cylvol" + i).prop("hidden", false);
				$("#newhead_hr" + i).prop("hidden", false);
			}
			else {
				$("#newhead_cylvoltitle" + i).prop("hidden", true);
				$("#newhead_cylvol" + i).prop("disabled", true);
				$("#newhead_cylvol" + i).prop("hidden", true);
				$("#newhead_cylvol" + i).val("");
				$("#newhead_hr" + i).prop("hidden", true);
			}
		}
	});

	//##### conditional dropdowns #####
	$("#newHead_manufacturer_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalDropDown('newHead', 'pn', 'manufacturer', null, null, 0);
			setTimeout(function () { conditionalAutoFill('newHead', 'description', 'pn', 0); }, 100);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### autofills #####
	$("#newHead_pn_dropDown").on("click", function () {
		var dropDownClicks = $(this).data("dropDownClicks");
		if (dropDownClicks && formType == "edt") {
			conditionalAutoFill('newHead', 'description', 'pn', 0);
		}
		$(this).data("dropDownClicks", !dropDownClicks);
	});

	//##### form submission #####
	$("#engineComponentSubmit").on("click", function () { $("#newHead_manufacturer_dropDown").prop("disabled", false); });
}