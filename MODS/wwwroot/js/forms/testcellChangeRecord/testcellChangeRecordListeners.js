function testcellChangeRecordListeners() {
    //##### item listener #####
    $('#testcellChangelog_workType_dropDown').on("change", function () {
        conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0)
        displayInputs();
    });
    $('#locationDropDown').on("change", function () {
        displayInputs();
    });
    $('#testcellChangelog_item_dropDown').on("change", function () {
        if ($('#testcellChangelog_workType_dropDown').children("option").filter(":selected").text() == "Software") {
            displayIODetails();
        }
    });
    $('#testcellChangelog_chanName_dropDown').on("change", function () {
        // call Ajax to set Normname and new channel box properties
        checkChannelType();
        //ajaxChannelNames($('#testcellChangelog_chanName_dropDown').children("option").filter(":selected").text());
    });
    // Initialise
    checkChannelType();
};

function checkChannelType() {
    ajaxChannelNames($('#testcellChangelog_chanName_dropDown').children("option").filter(":selected").text());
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