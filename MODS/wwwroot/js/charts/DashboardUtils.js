function dateCorrector(datetime) {
    var _datetime = datetime.split('T');
    var _datetimeArr = _datetime[0].split('-');
    _datetime[0] = _datetimeArr[2] + "-" + _datetimeArr[1] + "-" + _datetimeArr[0];
    return _datetime;
}

function wrapMessage(str, NumWords) {
    var newStr = "";
    var arr = str.split(' ');
    for (var i = 0; i < arr.length; i++) {
        if (((i + 1) % (NumWords + 1)) == 0) {
            newStr = newStr.concat('\n')
        }
        newStr = newStr.concat(arr[i], ' ');
    }
    return newStr;
}

function padStartFunction() {               //Because padStart not natively available in IE
    if (!String.prototype.padStart) {
        String.prototype.padStart = function padStart(targetLength, padString) {
            targetLength = targetLength >> 0; //truncate if number, or convert non-number to 0;
            padString = String(padString !== undefined ? padString : ' ');
            if (this.length >= targetLength) {
                return String(this);
            } else {
                targetLength = targetLength - this.length;
                if (targetLength > padString.length) {
                    padString += padString.repeat(targetLength / padString.length); //append to original to ensure we are longer than needed
                }
                return padString.slice(0, targetLength) + String(this);
            }
        };
    }
}

function dateTimeCorrector(datetime) {
    var minutes = String(datetime.getMinutes()).padStart(2, '0');
    var hours = String(datetime.getHours()).padStart(2, '0');
    var days = String(datetime.getDate()).padStart(2, '0');
    var months = String(datetime.getMonth() + 1).padStart(2, '0');
    var years = datetime.getFullYear();
    var corrdatetime = years + '-' + months + '-' + days + 'T' + hours + ':' + minutes + ':00';
    return corrdatetime;
}