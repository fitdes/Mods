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
var t0 = 0, t1 = 0, t2 = 0, t3 = 0, t4 = 0;
function pumaInputs(enabled) {    
    var dTermText = document.getElementById('cellChangelogPID_pidD');
    var iTermText = document.getElementById('cellChangelogPID_pidI');
    if (enabled) {
        dTermText.innerHTML = 'Td/T1<span style="color: red">*</span>:';
        iTermText.innerHTML = 'Ti [s]<span style="color: red">*</span>:';
        var timeout = 1;
        var timoutAdd = 151;
        t0 = setTimeout(function () {
            pumaSlideDown(".pumaSection")
        }, timeout);
        t1 = setTimeout(function () {
            pumaSlideDown(".pumaSection1")
        }, timeout);
        timeout = timeout + timoutAdd;
        t2 = setTimeout(function () {
            pumaSlideDown(".pumaSection2")
        }, timeout);
        timeout = timeout + timoutAdd;
        t3 = setTimeout(function () {
            pumaSlideDown(".pumaSection3")
        }, timeout);
        timeout = timeout + timoutAdd;
        t4 = setTimeout(function () {
            pumaSlideDown(".pumaSection4")
        }, timeout);
        $(".puma :input").prop("disabled", false);
    }
    else {
        if (t0) {
            clearTimeout(t0);
            clearTimeout(t1);
            clearTimeout(t2);
            clearTimeout(t3);
            clearTimeout(t4);
        };
        pumaSlideUp(".pumaSection");
        pumaSlideUp(".pumaSection1");
        pumaSlideUp(".pumaSection2");
        pumaSlideUp(".pumaSection3");
        pumaSlideUp(".pumaSection4");
        //$(".pumaSection").each(function (i) {
        //    $(this).slideUp(150);
        $(".puma :input").prop("disabled", true);
        //});
        // Revert I and D labels
        setTimeout(function () {
            iTermText.innerHTML = 'I<span style="color: red">*</span>:';
            dTermText.innerHTML = 'D<span style="color: red">*</span>:';
        }, 150);
    };
};

function pumaSlideDown(section) {
    $(section).stop().slideDown(100, "swing"); //(150, function(){        pumaSlideDown(".pumaSection2")    });
};

function pumaSlideUp(section) {
    $(section).stop().slideUp(100, "swing"); //, function () {        pumaSlideUp(".pumaSection2")    });
};