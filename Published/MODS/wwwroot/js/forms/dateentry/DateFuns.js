function dateBetweenPicker(start, end) {
    //https://jqueryui.com/datepicker/
    var dateFormat = "dd/mm/yy",
        from = $(start)
            .datepicker({
                dateFormat: dateFormat,
                defaultDate: -1,
                changeMonth: true,
                changeYear: true,
                numberOfMonths: 1,
                minDate: new Date('2018-12-01'),
                maxDate: 0
            })
            .on("change", function () {
                to.datepicker("option", "minDate", getDate(this));
            }),        
        to = $(end)
            .datepicker({
                dateFormat: dateFormat,
                defaultDate: 0,
                changeMonth: true,
                changeYear: true,
                numberOfMonths: 1,
                minDate: new Date('2018-12-01'),
                maxDate: 0
            })
            .on("change", function () {
                from.datepicker("option", "maxDate", getDate(this));
            });
    function getDate(element) {
        var date;
        try {
            date = $.datepicker.parseDate(dateFormat, element.value);
        } catch (error) {
            date = null;
        }
        return date;
    }
    $(from).datepicker().datepicker('setDate', new Date());
    $(to).datepicker().datepicker('setDate', new Date());
};

function valiDates(inputText) {
    //https://www.w3resource.com/javascript/form/javascript-date-validation.php
    var dateformat = /^(0?[1-9]|[12][0-9]|3[01])[\/\-](0?[1-9]|1[012])[\/\-]\d{4}$/;
    if (inputText.match(dateformat)) {
        //Test which seperator is used '/' or '-'
        var opera1 = inputText.split('/');
        var opera2 = inputText.split('-');
        lopera1 = opera1.length;
        lopera2 = opera2.length;
        // Extract the string into month, date and year
        if (lopera1 > 1) {
            var pdate = inputText.split('/');
        }
        else if (lopera2 > 1) {
            var pdate = inputText.split('-');
        }
        var dd = parseInt(pdate[0]);
        var mm = parseInt(pdate[1]);
        var yy = parseInt(pdate[2]);
        // Create list of days of a month [assume there is no leap year by default]
        var ListofDays = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
        if (mm == 1 || mm > 2) {
            if (dd > ListofDays[mm - 1]) {
                return false;
            }
        }
        if (mm == 2) {
            var lyear = false;
            if ((!(yy % 4) && yy % 100) || !(yy % 400)) {
                lyear = true;
            }
            if ((lyear == false) && (dd >= 29)) {
                return false;
            }
            if ((lyear == true) && (dd > 29)) {
                return false;
            }
        }
    }
    else {
        return false;
    }
    return true;
}