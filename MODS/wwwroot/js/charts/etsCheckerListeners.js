function etsCheckerListeners() {

    //Accordian Buttons
    for (var i = 0; i <= 2; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    //Checkbox to check all cells
    $("input[name='allCellsCheck']:checkbox").on("click", function () {
        if ($(this).prop("checked")) {
            for (var i = 1; i < 13; i++) {
                $("input[name='cell" + i + "Check']:checkbox").prop("checked", true);
            }
        } else {
            for (var i = 1; i < 13; i++) {
                $("input[name='cell" + i + "Check']:checkbox").prop("checked", false);
            }
        }
    });


    $('#alarmsForm').submit(function (e) {
        e.preventDefault();

        var pathname = window.location.pathname;
        var handler = "?handler=Submit";
        var actionpath = pathname + handler;

        $.ajax({
            url: actionpath,
            type: 'POST',
            cache: false,
            data: new FormData(this),
            contentType: false,
            processData: false,
            success: function (data) {
                if (data == "") {

                } else if (data == "InvalidETS") {
                    alert("Invalid ETS, please choose another file or select another cell");
                } else if (data == "InvalidCurrent") {
                    alert("Invalid current alarms, please choose another file or select another cell");
                } else {
                    accordionMenu(1);
                    accordionMenu(2);
                }
            },
            error: function (xhr, error, status) {
                alert("Failed");
            }
        });
    });
        //var form = $('form');
    //    var formData = new FormData($('#alarmsForm'));
    //    //var request = new XMLHttpRequest();
    //    //request.open("POST", "Submit");
    //    //request.send(formData);

    //    var pathname = window.location.pathname;
    //    var handler = "?handler=Submit";
    //    var actionpath = pathname + handler;

    //    //var request = new XMLHttpRequest();
    //    //request.open("POST", actionpath);
    //    //request.send(formData);

    //    $.ajax({
    //        dataType: 'json',
    //        url: actionpath,
    //        type: 'POST',
    //        enctype: 'multipart/form-data',
    //        proccessData: false,
    //        contentType: false,
    //        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
    //        data: {
    //            data: formData
    //        },
    //        success: function (data) {
    //            alert("Success");
    //        },
    //        error: function () {
    //            alert("AJAX Request Failed");
    //        }
    //    });
    //})

    //$(".formSubmitButton").on("click", function (evt) {
    //    evt.preventDefault();
    //    var form = $('form')[0];
    //    var data = new FormData(form);

    //    var pathname = window.location.pathname;
    //    var handler = "?handler=Compare";
    //    var actionpath = pathname + handler;

    //    $.ajax({
    //        dataType: 'json',
    //        url: actionpath,
    //        type: 'POST',
    //        enctype: 'multipart/form-data',
    //        proccessData: false,
    //        contentType: false,
    //        headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
    //        data: {
    //            data: data
    //        },
    //        success: function (data) {
    //            alert("Success");
    //        },
    //        error: function () {
    //            alert("AJAX Request Failed");
    //        }
    //    });
    //});
}