//functions to manage formatting of engine component forms during runtime

function newExistingValue(form, type, value) {
	var dropdown = "#" + form + "_" + type + "_dropDown";
	var input = "#" + form + "_" + type + "_input";
	var newbutton = "#" + form + "_" + type + "_newButton";
	var existingbutton = "#" + form + "_" + type + "_existingButton";

	if (value == "new") {
		$(dropdown).prop("disabled", true);
		$(dropdown).hide();
		$(newbutton).prop("disabled", true);
		$(newbutton).hide();
		$(input).show();
		$(input).prop("disabled", false);
		$(existingbutton).show();
		$(existingbutton).prop("disabled", false);
		//clear autofill inputs
		$("#" + form + "_manufacturerPn_input").val("");
		$("#" + form + "_" + "description_input").val("");
	} else if (value == "existing") {
		$(dropdown).prop("disabled", false);
		$(dropdown).show();
		$(newbutton).prop("disabled", false);
		$(newbutton).show();
		$(input).hide();
		$(input).prop("disabled", true);
		$(existingbutton).hide();
		$(existingbutton).prop("disabled", true);
	}	
}

function formSubmit() {
	if (!$('form').valid()) {
		$(".newComponent_addNewButton").css("margin-left", "23.5%");
		$(".newComponent_selectExistingButton").css("margin-left", "23.5%");
	}
}

/*function newHead() {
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
}*/