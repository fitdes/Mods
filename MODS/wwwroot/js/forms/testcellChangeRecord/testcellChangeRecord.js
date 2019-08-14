function testcellChangeRecordLoad() {
    //pre-load Item list
    conditionalDropDown('testcellChangelog', 'item', 'workType', null, null, 0);
    onLoadPIDinputs();
};

function onLoadPIDinputs() {
    displayPIDinputs(true)
};

// ##### display PID inputs #####
function displayPIDinputs(firstLoad) {
    var typeDdown = document.getElementById('testcellChangelog_workType_dropDown');
    if (typeDdown.value === "PID Tuning") {
        pidInputs(true, firstLoad);
        var locDdown = document.getElementById('locationDropDown').value;
        if (locDdown === "Cell01" || locDdown === "Cell02" || locDdown === "Cell09" || locDdown === "Cell10") {
            pumaInputs(true, firstLoad);
        }
        else {
            pumaInputs(false, firstLoad);
        }
    }
    else {
        pidInputs(false, firstLoad);
        pumaInputs(false, firstLoad);
    }
};

function pidInputs(enabled, firstLoad) {
    if (enabled) {
        $("#pidInputs :input").prop("disabled", false);
        if (firstLoad) {
            document.getElementById('pidInputs').style.visibility = 'visible';
            //document.getElementById('blanks').style.visibility = 'hidden';
           // document.getElementById('blanks').style.display = 'none';
        }
        else {
            //document.getElementById('pidInputs').style.visibility = 'visible';
            //$("#blanks").slideUp("slow");
            $("#pidInputs").slideDown("slow");
        };
    }
    else {
        $("#pidInputs :input").prop("disabled", true);
        //document.getElementById('pidInputs').style.visibility = 'hidden';
        setTimeout(function () { $("#pidInputs").slideUp("slow") }, 10);
         //$("#blanks").slideDown("slow");
    };
};

function pumaInputs(enabled, firstLoad) {
    if (enabled) {
        if (firstLoad) {
            //document.getElementById('pumaInputs').style.visibility = 'visible';
            //document.getElementById('pumaXInputs').style.display = 'inline';
            $("#pumaInputs").show();
            $("#pumaXInputs").show();
        }
        else {
            //setTimeout(function () { $("#pumaInputs").hide().slideDown("slow") }, 100);
            //setTimeout(function () { $("#pumaXInputs").hide().slideDown("slow") }, 250);
            //setTimeout(function () { document.getElementById('pumaInputs').style.visibility = 'visible' }, 200);

      ////      $("#pumaInputs").slideDown("slow", function () { $("#pumaXInputs").slideDown("slow") }).delay(500);
           // if (document.getElementById('pumaInputs').display == 'none') {
                $("#pumaInputs").css('display', 'none');
                $("#pumaXInputs").css('display', 'none');
                $("#pumaInputs").slideDown("slow");
                $("#pumaXInputs").slideDown("slow");
                $("#pumaInputs").css('display', 'block');
                $("#pumaXInputs").css('display', 'block');
            //}
            //document.getElementById('pumaInputs').style.visibility = 'visible' ;
            //setTimeout(function () { $("#pumaXInputs").slideDown("slow") }, 250);
            //setTimeout(function () { document.getElementById('pumaInputs').style.visibility = 'visible' }, 200);
        };
        $("#pumaInputs :input").prop("disabled", false);
        $("#pumaXInputs :input").prop("disabled", false);
    ////    $("#pumaXInputs :input").prop("disabled", false);
    }
    else {
        if (firstLoad) {
            //document.getElementById('pumaInputs').style.visibility = 'hidden';
            //document.getElementById('pumaXInputs').style.display = 'none';
            $("#pumaInputs").hide();
            $("#pumaXInputs").hide();
        }
        else {
            $("#pumaInputs").slideUp("slow");
            $("#pumaXInputs").slideUp("slow");
        };
        $("#pumaInputs :input").prop("disabled", true);
        $("#pumaXInputs :input").prop("disabled", true);
    };
};