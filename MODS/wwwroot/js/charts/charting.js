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
    $("#plot_data").on("click", function () {
        LoadChartData()
    });
    var x = 1;
  //  $("#addDataSet").on("click", function () ));
};

