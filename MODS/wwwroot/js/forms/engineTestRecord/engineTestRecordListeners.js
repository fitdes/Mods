function engineTestRecordListeners() {

    //##### date picker #####
    $(function () {
        $("#fuelTank_datePicker").datepicker({
            dateFormat: "dd-mm-yy",
            maxDate: "+0Y +0M + 0D"	//set max date as today
        });
    });

    //##### time picker #####
    $(function () {
        $("#fuelTank_timePicker").timepicker({
            timeFormat: 'HH:mm:ss',
            interval: 30,
            minTime: '0',
            maxTime: '23:59',
            defaultTime: '0',
            startTime: '0',
            dynamic: false,
            dropdown: true,
            scrollbar: true
        });
    });


    //##### accordion menus #####
    for (var i = 0; i <= 6; i++) {
        var accordion = $(".accordionButton").eq(i);
        let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
    }

    //##### checkboxes #####
    $("input[name='oilSampleCheck']:checkbox").on("click", function () {
        if ($(this).prop("checked")) {
            oilSampleInputs(false);
            noOilSamples(1);
        }
        else {
            oilSampleInputs(true);
            noOilSamples(0);
        }
    });

    $("input[name='oilServiceCheck']:checkbox").on("click", function () {
        if ($(this).prop("checked")) {
            oilServiceInputs(false);
        }
        else {
            oilServiceInputs(true);
        }
    });
    $("input[name='healthChecksCheck']:checkbox").on("click", function () {
        if ($(this).prop("checked")) {
            //set cylinder number as value for cylinders
            engineTestRecordCylNo();
            healthChecksInputs(false);
        }
        else {
            engineTestRecordCylNo(true);
            healthChecksInputs(true);
        }
    });

    // ##### engine config form #####
    $("input[name='hardwareChangeCheck']:radio").on("click", function () {
        if ($(this).val() == "yes") {
            redirectEngineConfig();
        }
    });

    ////##### add focus/focusout events to dropdowns #####
    //$("select.formInput").on("focus", function () {
    //	$(this).data("previousValue", $(this).val());
    //    $(this).prop("selectedIndex", -1);
    //});
    //$("select.formInput").on("focusout", function () {
    //	if ($(this).prop("selectedIndex") == -1) {
    //		$(this).val($(this).data("previousValue"));
    //    }
    //});

    //##### auto padding/rounding to decimals
    $(".round1dp, .round2dp").on("focusout", function () {
        var number = parseFloat($(this).val());
        var classname = this.className;
        var i = classname[classname.indexOf('round') + 5];
        var roundednumber = number.toFixed(i);
        if (roundednumber != "NaN") {
            $(this).val(roundednumber);
        };
    });

    // ##### dropdowns and autofills #####
    $("#engineTestRecord_project_dropDown").on("change", function () {
        ProjectSelect();
        //conditionalDropDown('engineTestRecord', 'engNum', 'project', null, null, 0)
        //setTimeout(function () { $("#engineTestRecord_engNum_dropDown").trigger("change"); }, 100);
    });

    $("#engineTestRecord_engNum_dropDown").on("change", function () {
        //engine data autofills
        conditionalAutoFill('engineTestRecord', 'engType', 'engNum', 0, false, false);
        conditionalAutoFill('engineTestRecord', 'cylNum', 'engNum', 0, false, false);
        //test record autofills
        conditionalAutoFill('engineTestRecord', 'emsCal', 'engNum', 0, false);
        conditionalAutoFill('engineTestRecord', 'location', 'engNum', 0, false, false);
        //build tank dropdown with correct selected value
        if ($(this).val()) {
            testRecordLoadTank($(this).val());
        }
        //form submit button and associated text etc.
        $("#engineTestRecord_submit_div").prop("hidden", false);
        $("#submit_hr").prop("hidden", false);
        $("#required_div").prop("hidden", false);
        //show test record div and open it
        $("#testRecordDiv").prop("hidden", false);
        if (!($("#engineTestRecord_testRecordAccordionPanel").height() > 0)) {
            accordionMenu(1);
        }
        //test record history table --> unhide container and send ajax call
        $("#engineTestRecord_testRecordHistoryDropDown").val("Test Records Only").change();
        $("#oilSamplesWarning").prop("hidden", true);
        if ($(this).val()) {
            tableTestRecord($(this).val(), $("#engineTestRecord_project_dropDown").val());
        }
        setTimeout(function () {
            if ($("input[name='healthChecksCheck']:checkbox").prop("checked")) {
                //hide/show health check inputs based on number of cylinders
                engineTestRecordCylNo();
            }
            //re-disable location input --> enabled for tank type check (ajax)
            $("#engineTestRecord_location_input").prop("disabled", true);
        }, 500);
    });

    $("#engineTestRecord_testRecordHistoryDropDown").on("change", function () {
        tableTestRecord($("#engineTestRecord_engNum_dropDown").val(), $("#engineTestRecord_project_dropDown").val());
        //hide or show oil samples warning
        if ($(this).val() == "Oil Samples") {
            $("#oilSamplesWarning").prop("hidden", false);
        }
        else {
            $("#oilSamplesWarning").prop("hidden", true);
        }
        //change warning value
        var warningVal;
        switch ($(this).val()) {
            case "Test Records Only":
                warningVal = "Test Record History"
                document.getElementById("singleTable").className = "TestRecTable"
                break;
            case "Engine Health Checks":
                warningVal = "Engine Health Check History"
                document.getElementById("singleTable").className = "EngHealthTable"
                break;
            case "Oil Samples":
                warningVal = "Oil Sample History"
                document.getElementById("singleTable").className = "OilSampleTable"
                break;
            default:
                warningVal = $(this).val() + "History";
                document.getElementById("singleTable").className = ""
                break;
        }
        $("#testRecordTableType").text(warningVal);
    });

    // ##### number of oil samples #####
    $("input[name='noOilSamples']:radio").on("change", function () {
        noOilSamples($(this).val());
    });

    // ##### fuel tank #####
    $("#engineTestRecord_tank_dropDown").on("change", function () {
        testRecordCheckTank();
    });

    // ##### download data #####
    $("#exportbtn").on("click", function () {
        tableDownload();
    });

    // ##### submit button #####
    $("#engineTestRecord_submit").on("click", function () {
        $("#engineTestRecord_location_input").prop("disabled", false);
    });

    setTimeout(function () { ProjectSelect(); }, 250);

}

function ProjectSelect() {
    conditionalDropDown('engineTestRecord', 'engNum', 'project', null, null, 0)
    setTimeout(function () { $("#engineTestRecord_engNum_dropDown").trigger("change"); }, 150);
}