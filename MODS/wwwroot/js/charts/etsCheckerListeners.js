function etsCheckerListeners() {

    //Accordian Buttons
    for (var i = 0; i <= 2; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    //var currentinput = document.getelementbyid('currentalarmsfileinput');
    //document.body.onfocus = function () {
    //    if (currentinput.value.length) {
    //        alert("file");
    //    } else {
    //        alert("no file");
    //    }
    //    document.body.onfocus = null;
    //}
    $('#currentAlarmsFileInput').on("click", function () {
        var currentLabel = document.getElementById("CurrentFileLabel");
        currentLabel.innerHTML = "Click here to choose file";
        this.value = "";
    })

    $('#currentAlarmsFileInput').change(function () {
        if (this.files[0]) {
            var filename = this.files[0].name;
            var currentLabel = document.getElementById("CurrentFileLabel");
            currentLabel.innerHTML = filename;
        }
    })

    $('#timelineFileInput').on("click", function () {
        var ETSLabel = document.getElementById("ETSFileLabel");
        ETSLabel.innerHTML = "Click here to choose file";
        this.value = "";
    })

    $('#timelineFileInput').change(function () {
        if (this.files[0]) {
            var filename = this.files[0].name;
            var currentLabel = document.getElementById("ETSFileLabel");
            currentLabel.innerHTML = filename;
        }
        
    })

    $('#alarmsForm').submit(function (e) {
        e.preventDefault();
        var button = document.getElementById("compare_btn");
        button.innerHTML = "Comparing...";
        var span = document.getElementById("savedMessage");
        span.innerHTML = "";

        var comparedAccBtn_class = document.getElementById("compared_accordion_btn").className;
        if (comparedAccBtn_class.indexOf('aB_active') > -1) {
            accordionMenu(1);
        }
        var extraAccBtn_class = document.getElementById("extra_accordion_btn").className;
        if (extraAccBtn_class.indexOf('aB_active') > -1) {
            accordionMenu(2);
        }

        etsAjax(new FormData(this));
    });

    $('#ETSchecker_filter_dropDown').on("change", function () {
        conflictFilter($(this).val());
    });

    $('#saveButton').on("click", function () {
        var pathname = window.location.pathname;
        var handler = "?handler=Save";
        var actionpath = pathname + handler;

        $.ajax({
            url: actionpath,
            type: 'POST',
            headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
            dataType: 'json',
            success: function (data) {
                var span = document.getElementById("savedMessage");
                if (data == "noData") {
                    span.innerHTML = "Please Compare Alarms First";
                    span.style.color = 'red';
                }
                else {
                    span.style.color = 'black';
                    if (span.innerHTML.indexOf('ukmptnhc0101') > -1) {
                        span.innerHTML = "";
                        setTimeout(function () {
                        span.innerHTML = data;
                        }, 500);
                    } else {
                        span.innerHTML = data;
                    }
                }
            },
            error: function () {
                alert("AJAX Request Failed");
            }
        });
    });
}