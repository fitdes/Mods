function engineTestRecordLoad() {
	//open first accordion menu
	accordionMenu(0);
	//disable inputs for multiple instances
	noOilSamples(1);
	engineTestRecordCylNo(true);
	//disable inputs
	oilSampleInputs(true);
	oilServiceInputs(true);
	healthChecksInputs(true);
}
function engineTestRecordCylNo(load = false) {
	var cylNo;
	if (load == true) {
		cylNo = 0;
	}
	else {
		cylNo = $("#engineTestRecord_cylNum_input").val();
	}
	if (!cylNo || cylNo == 0) {
		$("#engineTestRecord_cylinderNoMessage").show();
		$("#engineTestRecord_healthChecksDataDiv").hide();
		if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
			document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
		}
	} else {
		$("#engineTestRecord_cylinderNoMessage").hide();
		$("#engineTestRecord_healthChecksDataDiv").show();
	}
	for (var i = 1; i <= 12; i++) {
		if (i <= cylNo) {
			//show div
			$("#engineTestRecord_cylinderDiv" + i).prop("hidden", false);
			//enable inputs
			$("#engineTestRecord_healthChecksCompPressInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksLeakageInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugCondDropDown" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugFitTorqueInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugGapInput" + i).prop("disabled", false);
		} else {
			$("#engineTestRecord_cylinderDiv" + i).prop("hidden", true);
			$("#engineTestRecord_healthChecksCompPressInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksLeakageInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugCondDropDown" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugFitTorqueInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugGapInput" + i).prop("disabled", true);
		}
	}
	if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
		document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
	}
}
function oilSampleInputs(hide) {
	//hide/show div
	$("#oilSampleDiv").prop("hidden", hide);
	//disable/enable inputs
	for (var i = 1; i <= 2; i++) {
		$("#engineTestRecord_oilSampleNoInput" + i).prop("disabled", hide);
		$("#engineTestRecord_oilSampleTypeDropDown" + i).prop("disabled", hide);
		$("#engineTestRecord_oilSampleTimeInput" + i).prop("disabled", hide);
		$("#engineTestRecord_oilSampleTestNoInput" + i).prop("disabled", hide);
		$("#engineTestRecord_oilSampleTechnicianDropDown" + i).prop("disabled", hide);
	}
}
function oilServiceInputs(hide) {
	$("#oilServiceDiv").prop("hidden", hide);
	$("#engineTestRecord_oilServiceQuantityRemovedInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceQuantityAddedInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceQuantityTestNoInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceQuantityTechnicianDropDown").prop("disabled", hide);
}
function healthChecksInputs(hide) {
	$("#healthChecksDiv").prop("hidden", hide);
	$("#engineTestRecord_healthChecksTestNoInput").prop("disabled", hide);
	$("#engineTestRecord_healthChecksTestDetailsInput").prop("disabled", hide);
	for (var i = 1; i <= 12; i++) {
		$("#engineTestRecord_healthChecksCompPressInput" + i).prop("disabled", hide);
		$("#engineTestRecord_healthChecksLeakageInput" + i).prop("disabled", hide);
		$("#engineTestRecord_healthChecksPlugCondDropDown" + i).prop("disabled", hide);
		$("#engineTestRecord_healthChecksPlugFitTorqueInput" + i).prop("disabled", hide);
		$("#engineTestRecord_healthChecksPlugGapInput" + i).prop("disabled", hide);
	}
}
function noOilSamples(number) {
	for (var i = 1; i <= 2; i++) {
		if (i <= number) {
			//div
			$("#engineTestRecord_oilSampleDiv" + i).prop("hidden", false);
			//inputs
			$("#engineTestRecord_oilSampleNoInput" + i).prop("disabled", false);
			$("#engineTestRecord_oilSampleTypeDropDown" + i).prop("disabled", false);
			$("#engineTestRecord_oilSampleTimeInput" + i).prop("disabled", false);
			$("#engineTestRecord_oilSampleTestNoInput" + i).prop("disabled", false);
			$("#engineTestRecord_oilSampleTechnicianDropDown" + i).prop("disabled", false);
			//hr
			if (i == 2) {
				$("#engineTestRecord_oilSampleHr").prop("hidden", false);
			}
		} else {
			$("#engineTestRecord_oilSampleDiv" + i).prop("hidden", true);
			$("#engineTestRecord_oilSampleNoInput" + i).prop("disabled", true);
			$("#engineTestRecord_oilSampleTypeDropDown" + i).prop("disabled", true);
			$("#engineTestRecord_oilSampleTimeInput" + i).prop("disabled", true);
			$("#engineTestRecord_oilSampleTestNoInput" + i).prop("disabled", true);
			$("#engineTestRecord_oilSampleTechnicianDropDown" + i).prop("disabled", true);
			$("#engineTestRecord_oilSampleHr").prop("hidden", true);
		}
	}
	if (document.getElementById("engineTestRecord_oilSampleAccordionPanel").style.maxHeight) {
		document.getElementById("engineTestRecord_oilSampleAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_oilSampleAccordionPanel").scrollHeight + 20 + "px";
	}
}