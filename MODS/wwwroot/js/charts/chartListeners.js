//function updateChart() {
//    $("#chart_channel_dropDown").on("click", function () {
//        var dropDownClicks = $(this).data("dropDownClicks");
//        if (dropDownClicks) {
//            // pull_data('chart_channel')

//        }
//        $(this).data("dropDownClicks", !dropDownClicks);
//    });
//};

function chartListeners() {
    // plot data
    $("#plot_data").on("click", function () {
        if ($("#from").val().length > 1 && $("#to").val().length > 1) {
            if (valiDates($("#from").val()) === true) {
                if (valiDates($("#to").val()) === true) {
                    AjaxPlotData()
                }
                else {
                    alert("Please enter valid end date")
                }
            }
            else {
                alert("Please enter valid start date")
            }
        }
        else {
            alert("Please fill in date range");
        }
    });
    // add series
    $("#chart_addSeries").on("click", function () {
        AjaxAddSeries()
    });
};

