function engineTestRecordLoad() {
	//open first accordion menu
	accordionMenu(0);
	noOilSamples(1);
	engineTestRecordCylNo(true);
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
			$("#engineTestRecord_cylinderCompPressInput" + i).prop("disabled", false);
			$("#engineTestRecord_cylinderLeakageInput" + i).prop("disabled", false);
			$("#engineTestRecord_cylinderPlugCondInput" + i).prop("disabled", false);
			$("#engineTestRecord_cylinderPlugFitTorqueInput" + i).prop("disabled", false);
			$("#engineTestRecord_cylinderPlugGapInput" + i).prop("disabled", false);
		} else {
			$("#engineTestRecord_cylinderDiv" + i).prop("hidden", true);
			$("#engineTestRecord_cylinderCompPressInput" + i).prop("disabled", true);
			$("#engineTestRecord_cylinderLeakageInput" + i).prop("disabled", true);
			$("#engineTestRecord_cylinderPlugCondInput" + i).prop("disabled", true);
			$("#engineTestRecord_cylinderPlugFitTorqueInput" + i).prop("disabled", true);
			$("#engineTestRecord_cylinderPlugGapInput" + i).prop("disabled", true);
		}
	}
	if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
		document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
	}
}
function oilSampleInputs(hide) {
	$("#oilSampleDiv").prop("hidden", hide);
	//hide/disable inputs
}
function oilServiceInputs(hide) {
	$("#oilServiceDiv").prop("hidden", hide);
}
function healthChecksInputs(hide) {
	$("#healthChecksDiv").prop("hidden", hide);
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