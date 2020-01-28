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

    $(".formSubmitButton").on("click", function () {

        if ($("#timelineFileInput").val() && $("#currentAlarmsFileInput").val()) {
            setTimeout(function () {
                accordionMenu(1);
                accordionMenu(2);
            }, 2000);
            
        }
    })
}