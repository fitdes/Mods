function testcellChangeRecordListeners() {
    //##### item listener #####
    $('#testcellChangelog_workType_dropDown').on("change", function () {
        conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0)
        displayPIDinputs();
    });
    $('#locationDropDown').on("change", function () {
        displayPIDinputs();
    });
    $('#testcellChangelog_item_dropDown').on("change", function () {
        if ($('#testcellChangelog_workType_dropDown').children("option").filter(":selected").text() == "Software") {
            displayIODetails();
        }
    });

};

//// code below from Ben to allow proper selection of drop-down value
//    $('#testcellChangelog_workType_dropDown').on("focus", function () {
//        //$('#testcellChangelog_workType_dropDown').on("change", function () {
//        $(this).data("previousValue", $(this).val());
//        $(this).prop("selectedIndex", -1);
//    });
//    $('#testcellChangelog_workType_dropDown').on("focusout", function () {
//        if ($(this).prop("selectedIndex") == -1) {
//            $(this).val($(this).data("previousValue"));
//        };
//        conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0)
//        displayPIDinputs()
//    });
//};
//        //   var dropDownClicks = $(this).data("dropDownClicks");
//        //     if (dropDownClicks) {
//        //conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0)
//        //displayPIDinputs()
//        //     };
//        //   $(this).data("dropDownClicks", !dropDownClicks);
////    });
////};

//    function dropDownSelect(thing) {
//        $("select.formInput").on("focus", function () {
//            $(this).data("previousValue", $(this).val());
//            $(this).prop("selectedIndex", -1);
//        });
//        $("select.formInput").on("focusout", function () {
//            if ($(this).prop("selectedIndex") == -1) {
//                $(this).val($(this).data("previousValue"));
//            }
//        });
//    };