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

        setTimeout(function () {
            pumaSlideDown(".pumaSection1")
        }, 1);
        setTimeout(function () {
            pumaSlideDown(".pumaSection2")
        }, 162);
        setTimeout(function () {
            pumaSlideDown(".pumaSection3")
        }, 352);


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
        $(".pumaSection1").slideUp(150);
        pumaSlideUp(".pumaSection2");
        pumaSlideUp(".pumaSection3");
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
    $(section).slideDown(150); //(150, function(){        pumaSlideDown(".pumaSection2")    });
};

function pumaSlideUp(section) {
    $(section).slideUp(150); //, function () {        pumaSlideUp(".pumaSection2")    });
};