// jQuery script to display system date and time in menu bars

function systemDateTime() {
    var d = new Date();
    var n = d.toLocaleString('en-GB', { timeZone: 'UTC' });
    $("#systemDateSpan").text(n);
}
setInterval(systemDateTime, 1000);