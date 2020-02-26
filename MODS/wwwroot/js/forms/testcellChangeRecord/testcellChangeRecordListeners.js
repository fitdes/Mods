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



