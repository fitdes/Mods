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