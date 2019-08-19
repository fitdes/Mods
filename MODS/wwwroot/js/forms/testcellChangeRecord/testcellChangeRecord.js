function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayPIDinputs();
};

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
            pumaInputs(true);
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
    var dTermText = document.getElementById('cellChangelogPID_pidD');
    var iTermText = document.getElementById('cellChangelogPID_pidI');
    if (enabled) {
        dTermText.innerHTML = 'Td/T1<span style="color: red">*</span>:';
        iTermText.innerHTML = 'Ti [s]<span style="color: red">*</span>:';
        $("#pumaDInput").slideDown(150, function () {
            setTimeout(function () {
                $("#pumaInputs").slideDown(150)
            }, 151)
        }
        );
        $("#pumaInputs :input").prop("disabled", false);
    }
    else {
        $("#pumaInputs").slideUp(150);
        $("#pumaDInput").slideUp(150);
        $("#pumaInputs :input").prop("disabled", true);
        setTimeout(function () {
            dTermText.innerHTML = 'D<span style="color: red">*</span>:';
            iTermText.innerHTML = 'I<span style="color: red">*</span>:';
        }, 150);
    };
};