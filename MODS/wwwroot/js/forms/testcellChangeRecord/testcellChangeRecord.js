function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayPIDinputs();
};

//function onLoadPIDinputs() {
//    displayPIDinputs()
//};

// ##### display PID inputs #####
function displayPIDinputs() {
    var typeDdown = document.getElementById('testcellChangelog_workType_dropDown');

    if (typeDdown.value === "PID Tuning") {
        pidInputs(true);
        
    }
    else {
        pidInputs(false);
        
    }
};

function pidInputs(enabled) {
    if (enabled) {
        $("#pidInputs :input").prop("disabled", false);
        $("#pidInputs").slideDown(150);
        var locDdown = document.getElementById('locationDropDown').value;
        if (locDdown === "Cell01" || locDdown === "Cell02" || locDdown === "Cell09" || locDdown === "Cell10") {
            setTimeout(function () { pumaInputs(true) }, 201);
        }
        else {
            pumaInputs(false);
        }
    }
    else {
        $("#pidInputs :input").prop("disabled", true);
        $("#pidInputs").slideUp(150);
        pumaInputs(false);
    };
};

function pumaInputs(enabled) {
    if (enabled) {
        $("#pumaInputs").slideDown(150);
        $("#pumaInputs :input").prop("disabled", false);
    }
    else {
        $("#pumaInputs").slideUp(150);
        $("#pumaInputs :input").prop("disabled", true);
    };
};