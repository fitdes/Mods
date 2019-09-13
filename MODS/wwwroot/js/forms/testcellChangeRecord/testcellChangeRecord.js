function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayInputs();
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
    var descriptionSection = document.getElementById('pidDescription');
    var slideDivs = ["#cellControllerDescription"];
    if (enabled) {
        //for (var i = 0; i < slideDivs.length; i++) {
        //    timeoutArray.push(slideDownTimeout(slideDivs[i]));
        //}
        $("#cellControllerDescription").stop().slideDown(150);

        $(".cellControllerDropDowns :input").prop("disabled", false);
    }
    else {
        clearTimesAndSlideUp(slideDivs);
        $(".cellControllerDropDowns :input").prop("disabled", true);
    };
};

// ##### display PID inputs #####
function displayInputs() {
    var typeDdown = document.getElementById('testcellChangelog_workType_dropDown');
    if (typeDdown.value === "PID Tuning") {
        pidInputs(true);
        ioInputs(false);
    }
    else if (typeDdown.value === "Software") {
        displayIODetails();
        pidInputs(false);
    }
    else {
        pidInputs(false);
        ioInputs(false);
    }
};

function pidInputs(enabled) {
  //  ioInputs(!enabled);
    if (enabled) {
        $("#pidDescription :input").prop("disabled", false);
        $("#pidDescription").stop().slideDown(150);
        var locDdown = document.getElementById('locationDropDown').value;
        if (locDdown === "Cell01" || locDdown === "Cell02" || locDdown === "Cell09" || locDdown === "Cell10") {
            pumaInputs(true);
        }
        else {
            pumaInputs(false);
        }
    }
    else {
        $("#pidDescription :input").prop("disabled", true);
        $("#pidDescription").stop().slideUp(150);
        pumaInputs(false);
    };
};

function pumaInputs(enabled) {
    var dTermText = document.getElementById('cellChangelogPID_pidD');
    var iTermText = document.getElementById('cellChangelogPID_pidI');
    var slideDivs = [".pumaSection4", ".pumaSection2", ".variableDropDowns"];
    if (enabled) {
        setTimeout(function () { // needed else will be ignored
            var timeout = 1;
            var timoutAdd = 151;
            for (var i = 0; i < slideDivs.length; i++) {
                timeoutArray.push(slideDownTimeout(slideDivs[i], timeout));

                timeout = timeout + timoutAdd;// Needed to prevent jerky movements
            }
        }, 150);
        dTermText.innerHTML = 'Td/T1<span style="color: red">*</span>:';
        iTermText.innerHTML = 'Ti [s]<span style="color: red">*</span>:';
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

function chanNameBoxes(isNorm) {
    var nameType = document.getElementById('testcellChangelog_normNameFlag');
    var newName = document.getElementById('testcellChangelog_newChannel');
    if (isNorm === "true") {
        nameType.innerHTML = 'MAHLE Standard';
        newName.style.visibility = "hidden";
    }
    else if (isNorm.indexOf("other") !== -1) {
        nameType.innerHTML = 'Please Enter Channel →';
        newName.style.visibility = "visible";
    }
    else {
        nameType.innerHTML = 'Uncontrolled / Temporary';
        newName.style.visibility = "hidden";
    };
};