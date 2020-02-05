function etsCheckerListeners() {

    //Accordian Buttons
    for (var i = 0; i <= 2; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    //Checkbox to check all cells
    //$("input[name='allCellsCheck']:checkbox").on("click", function () {
    //    if ($(this).prop("checked")) {
    //        for (var i = 1; i < 13; i++) {
    //            $("input[name='cell" + i + "Check']:checkbox").prop("checked", true);
    //        }
    //    } else {
    //        for (var i = 1; i < 13; i++) {
    //            $("input[name='cell" + i + "Check']:checkbox").prop("checked", false);
    //        }
    //    }
    //});

    $('#alarmsForm').submit(function (e) {
        e.preventDefault();
        etsAjax(new FormData(this));
    });

    $('#comparedTable_dropDown').on("change", function () {
        var value = $(this).val();
        if (value == "Conflicts Only") {
            $("#comparedTable tr").not(":first").filter(function () {
                var rowClassName = this.className;
                $(this).toggle(rowClassName.indexOf("allSame") == -1);
            });
        } else if (value == "Matched Only") {
            $("#comparedTable tr").not(":first").filter(function () {
                var rowClassName = this.className;
                $(this).toggle(rowClassName.indexOf("allSame") > -1);
            });
        } else {
            $("#comparedTable tr").not(":first").filter(function () {
                $(this).toggle(true);
            });
        }
        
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
                if (data == "noData") {
                    alert("Please Compare Alarms First");
                }
            },
            error: function () {
                alert("AJAX Request Failed");
            }
        });
    });
}