function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayPIDinputs();
};

// For making aesthetic moves
//var t1 = 0, t2 = 0, t3 = 0, t4 = 0;
var timeoutArray = [];

// ##### display software I/O values #####
function displayIODetails() {
    var typeDdown = document.getElementById('testcellChangelog_item_dropDown');
    if (typeDdown.value === "Cell Controller") {
        ioInputs(true);
    }
    else {
        if (true) {

        }
        ioInputs(false);
    }
};

function ioInputs(enabled) {
    var pSwitchLabel = document.getElementById('testcellChangelog_pSwitch');
    var dSwitchLabel = document.getElementById('testcellChangelog_dSwitch');
    var slideDivs = [".variableDropDowns"];
    if (enabled) {
        conditionalDropDown('testcellChangelog', 'pSwitch', 'item', null, null, 0);
        conditionalDropDown('testcellChangelog', 'dSwitch', 'item', null, null, 0);
        for (var i = 0; i < slideDivs.length; i++) {
            timeoutArray.push(slideDownTimeout(slideDivs[i]));
        }
        pSwitchLabel.innerHTML = "I/O:";
        dSwitchLabel.innerHTML = "Channel number:";
        $(".variableDropDowns :input").prop("disabled", false);
        // Populate dropdowns
    }
    else {
        clearTimesAndSlideUp(slideDivs);

        $(".variableDropDowns :input").prop("disabled", true);
        // Populate dropdowns
    }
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
        $("#pidInputs").stop().slideDown(150);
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
        $("#pidInputs").stop().slideUp(150);
        pumaInputs(false);
    };
};

function pumaInputs(enabled) {
    var dTermText = document.getElementById('cellChangelogPID_pidD');
    var iTermText = document.getElementById('cellChangelogPID_pidI');
    var pSwitchLabel = document.getElementById('testcellChangelog_pSwitch');
    var dSwitchLabel = document.getElementById('testcellChangelog_dSwitch');
    var slideDivs = [".pumaSection1", ".pumaSection2", ".variableDropDowns", ".pumaSection4"];
    if (enabled) {
        var timeout = 1;
        var timoutAdd = 151;
        for (var i = 0; i < slideDivs.length; i++) {
            timeoutArray.push(slideDownTimeout(slideDivs[i], timeout));
            
            timeout = timeout + timoutAdd;// Needed to prevent jerky movements
        }
        dTermText.innerHTML = 'Td/T1<span style="color: red">*</span>:';
        iTermText.innerHTML = 'Ti [s]<span style="color: red">*</span>:';
        pSwitchLabel.innerHTML = "P switch:";
        dSwitchLabel.innerHTML = "D switch:";
        $(".puma :input").prop("disabled", false);
    }
    else {
        // Clears timeouts for sliders
        if (timeoutArray) {
            for (var i = 0; i < timeoutArray.length; i++) {
                clearTimeout(timeoutArray[i]);
            }
        };
        for (var i = 0; i < slideDivs.length; i++) {
            defaultSlideUp(slideDivs[i]);
        }
        $(".puma :input").prop("disabled", true);
        // Revert I and D labels
        iTermText.innerHTML = 'I<span style="color: red">*</span>:';
        dTermText.innerHTML = 'D<span style="color: red">*</span>:';
    };
};

function slideDownTimeout(section, timeout) {
    if (!timeout) {
        timeout = 0;
    }
    var uid = setTimeout(function () {
        $(section).slideDown(80, "swing");
    }, timeout);
    return uid;
};

function clearTimesAndSlideUp(slideDivs) {
    if (timeoutArray) {
        for (var i = 0; i < timeoutArray.length; i++) {
            clearTimeout(timeoutArray[i]);
        }
    };
    if (slideDivs) {
        for (var i = 0; i < slideDivs.length; i++) {
            defaultSlideUp(slideDivs[i]);
        }
    }
};

function defaultSlideUp(section) {
    $(section).slideUp(80, "swing");
};
