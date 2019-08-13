function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayPIDinputs();
}

// ##### display PID inputs #####
function displayPIDinputs() {
    var typeDdown = document.getElementById('testcellChangelog_workType_dropDown');
    if (typeDdown.value === "PID Tuning") {
        document.getElementById('pidInputs').style.visibility = 'visible';
        $("#pidInputs :input").prop("disabled", false);
    }
    else {
        document.getElementById('pidInputs').style.visibility = 'hidden';
        $("#pidInputs :input").prop("disabled", true);
    }
}