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
        //$("#pumaDInput").slideDown(250, function () {
        //    setTimeout(function () {
        //        $("#pumaInputs").slideDown(150)
        //    }, 151));
        var timeout = 1;
        var timoutAdd = 151;
        setTimeout(function () {
            pumaSlideDown(".pumaSection")
        }, timeout);
        setTimeout(function () {
            pumaSlideDown(".pumaSection1")
        }, timeout);
        timeout = timeout + timoutAdd;
        setTimeout(function () {
            pumaSlideDown(".pumaSection2")
        }, timeout);
        timeout = timeout + timoutAdd;
        setTimeout(function () {
            pumaSlideDown(".pumaSection3")
        }, timeout);
        timeout = timeout + timoutAdd;
        setTimeout(function () {
            pumaSlideDown(".pumaSection4")
        }, timeout);

        //$(".pumaSection").each(function (i) {
        //    //setTimeout(function () {
        //    //    $(this).slideDown(150)
        //    //}, 100);
        //    var $pumaDiv = $(this);
        //    setTimeout(function () {
        //        $($pumaDiv).slideDown(150);
        //    }
        //    , 750);
        //});
        $(".puma :input").prop("disabled", false);
    }
    else {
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
    clearTimeout([section]);
    $(section).stop(true, true).slideDown(100, "swing"); //(150, function(){        pumaSlideDown(".pumaSection2")    });
};

function pumaSlideUp(section) {
    clearTimeout([section]);
    $(section).stop(true, true).slideUp(100); //, function () {        pumaSlideUp(".pumaSection2")    });
};