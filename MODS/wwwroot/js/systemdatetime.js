// jQuery script to display system date and time in menu bars

function systemDateTime() {
    var d = new Date();
	var n = d.toLocaleString('en-GB');
    $("#systemDateSpan").text(n);
}
systemDateTime();
setInterval(systemDateTime, 1000);