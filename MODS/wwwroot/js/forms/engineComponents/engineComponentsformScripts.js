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