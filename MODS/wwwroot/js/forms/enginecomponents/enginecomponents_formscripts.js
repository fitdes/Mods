//functions to manage formatting of engine component forms during runtime
//code for pdfButton.js is in js/forms folder as it can apply to more than just engine component forms

function newHead() {
	var cylNo = $("#cylinders").val();
	if (!cylNo) {
		$("#newhead_message").show();
		$("#newhead_selection").hide();
		if (document.getElementById("newhead_accordion_panel").style.maxHeight) {
			document.getElementById("newhead_accordion_panel").style.maxHeight = document.getElementById("newhead_accordion_panel").scrollHeight + 20 + "px";
		}
		cylNo = 0;
	} else {
		$("#newhead_message").hide();
		$("#newhead_selection").show();
	}
	for (var i = 1; i <= 12; i++) {
		if (i <= cylNo) {
			$("#newhead" + i + "container").prop("hidden", false);
			$("#newhead_cylvol" + i).prop("disabled", false);
		}
		else {
			$("#newhead_cylvol" + i).prop("disabled", true);
			$("#newhead" + i + "container").prop("hidden", true);
		}
	}
	if (document.getElementById("newhead_accordion_panel").style.maxHeight) {
		document.getElementById("newhead_accordion_panel").style.maxHeight = document.getElementById("newhead_accordion_panel").scrollHeight + 20 + "px";
	}
}