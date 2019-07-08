//js functions to make div hiding and showing work on enter menu
//only one div should be shown at a time --> need to both show the required table and hide the other one

function enterMenuListeners() {
	//##### buttons #####
	//update
	$("#updateButton").on("click", function () {
		showUpdate();
	});
	//edit
	$("#editButton").on("click", function () {
		showEdit();
	});
}

function showUpdate() {
	var update = document.getElementById("enterMenuUpdateDiv");
	var edit = document.getElementById("enterMenuEditDiv");
	if (update.style.display === "none") {
		if (edit.style.display != "none") {
			$(edit).slideToggle(500);
			setTimeout(function () { edit.style.display = "none"; }, 500);
		}
		$(update).slideToggle(500);
		update.style.display = "block";
		$("html, body").animate({ scrollTop: $("#enterMenuUpdateDiv").offset().top }, 500);	//scroll to show table
	} else {
		$(update).slideToggle(500);
		setTimeout(function () { update.style.display = "none"; }, 500);
	}
}
function showEdit() {
	var edit = document.getElementById("enterMenuEditDiv");
	var update = document.getElementById("enterMenuUpdateDiv");
	var check = false;
	if (edit.style.display === "none") {
		if (update.style.display != "none") {
			$(update).slideToggle(500);
			setTimeout(function () { update.style.display = "none"; }, 500);
			check = true;
		}
		$(edit).slideToggle(500);
		edit.style.display = "block";
		if (check) {	//only need to scroll if other table was displayed and has now been hidden
			setTimeout(function () { $("html, body").animate({ scrollTop: $("#enterMenuEditDiv").offset().top }, 500); }, 500)
		} else {
			$("html, body").animate({ scrollTop: $("#enterMenuEditDiv").offset().top }, 500);
		}
	} else {
		$(edit).slideToggle(500);
		setTimeout(function () { edit.style.display = "none"; }, 500);
	}
}
function showEditOnly() {
	var edit = document.getElementById("enterMenuEditDiv");
	if (edit.style.display === "none") {
		$(edit).slideToggle(500);
		edit.style.display = "block";
	} else {
		$(edit).slideToggle(500);
		setTimeout(function () { edit.style.display = "none"; }, 500);
	}
}