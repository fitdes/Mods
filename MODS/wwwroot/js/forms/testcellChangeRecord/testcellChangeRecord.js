function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    displayPIDinputs();
};

var t1 = 0, t2 = 0, t3 = 0, t4 = 0;

// ##### display software I/O values #####
function displayIODetails() {
    var typeDdown = document.getElementById('testcellChangelog_item_dropDown');
    if (typeDdown.value === "Cell Controller") {
        ioInputs(true);
    }
    else {
        ioInputs(false);
    }
}

function pidInputs(enabled) {
    if (enabled) { }
    else { }
}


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
    if (enabled) {

        var timeout = 1;
        var timoutAdd = 151;
        t1 = slideDownTimeout(".pumaSection1", timeout);
        timeout = timeout + timoutAdd;
        t2 = slideDownTimeout(".pumaSection2", timeout);
        timeout = timeout + timoutAdd;
        t3 = slideDownTimeout(".pumaSection3", timeout);
        timeout = timeout + timoutAdd;
        t4 = slideDownTimeout(".pumaSection4", timeout);
        dTermText.innerHTML = 'Td/T1<span style="color: red">*</span>:';
        iTermText.innerHTML = 'Ti [s]<span style="color: red">*</span>:';
        $(".puma :input").prop("disabled", false);
    }
    else {
        if (t1) {
            clearTimeout(t1);
            clearTimeout(t2);
            clearTimeout(t3);
            clearTimeout(t4);
        };
        pumaSlideUp(".pumaSection1");
        pumaSlideUp(".pumaSection2");
        pumaSlideUp(".pumaSection3");
        pumaSlideUp(".pumaSection4");
        $(".puma :input").prop("disabled", true);
        // Revert I and D labels
        iTermText.innerHTML = 'I<span style="color: red">*</span>:';
        dTermText.innerHTML = 'D<span style="color: red">*</span>:';
    };
};

//function pumaSlideDown(section) {
//    $(section).slideDown(100, "swing");
//};
function slideDownTimeout(section, timeout) {
    var uid = setTimeout(function () {
        $(section).slideDown(80, "swing");
    }, timeout);
    return uid;
};

function pumaSlideUp(section) {
    $(section).slideUp(80, "swing");
};
