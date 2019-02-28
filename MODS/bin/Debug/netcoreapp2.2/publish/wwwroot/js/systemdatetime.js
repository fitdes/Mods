// jQuery script to display system date and time in menu bars

function systemdatetime() {
	var d = new Date();
	var n = d.toLocaleString('en-GB', { timeZone: 'UTC' });
	$("#systemdate").text(n);
}
setInterval(systemdatetime, 1000);