$(function () {
	var pathname = window.location.pathname;
	var handler = "?handler=Redirect";
	var actionpath = pathname + handler;
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'GET',
		success: function (data) {
			if (data != 0) {
				window.location.replace("/LoginLogout/AccessDenied");
			}
		},
		error: function () {
			alert("AJAX Request Failed, Contact Support");
		}
	});
});