function engineTestRecordLoad() {
	//open first accordion menu
	accordionMenu(0);
}
function cylinderNo() {
	var cylNo = $("#engineTestRecord_cylNum_input").val();
	if (!cylNo) {
		$("#engineTestRecord_cylinderNoMessage").show();
		$("#engineTestRecord_healthChecksDataDiv").hide();
		if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
			document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
		}
		break;
	} else {
		$("#engineTestRecord_cylinderNoMessage").hide();
		$("#engineTestRecord_healthChecksDataDiv").show();
	}
	for (var i = 1; i <= 12; i++) {
		if (i <= cylNo) {
			//show div
			//enable inputs
			//remove readonly classes
			//red asterisks
		} else {
			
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