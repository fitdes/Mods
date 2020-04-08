function engineTestRecordLoad(params) {
       
	//open first accordion menu
	accordionMenu(0);
	//disable inputs for multiple instances
	noOilSamples(0);
	engineTestRecordCylNo(true);
	//disable inputs
	oilSampleInputs(true);
	oilServiceInputs(true);
	healthChecksInputs(true);
	$("#engineTestRecord_location_input").prop("disabled", true);

	var debug = "debug";

    // Takes input from Projects source to auto-fill drop downs
	if (typeof params != null && params != "undefined") {
	    //setTimeout(function () { 	        
	        AutoPopulate(params);	    
	   // }, 350)

	}
}

function AutoPopulate(params) {
    setTimeout(function () {
        //$("#engineTestRecord_project_dropDown").SelectedValue = params.project;
        $("#engineTestRecord_project_dropDown option:contains(" + params.ProjectVal + ")").attr('selected', 'selected');
        //$("#engineTestRecord_engNum_dropDown").SelectedValue = params.engNum;
        $("#engineTestRecord_engNum_dropDown option:contains(" + params.EngineVal + ")").attr('selected', 'selected');
    }, 250);
    
}

function engineTestRecordCylNo(loadOrHide) {
	//default values
	if (loadOrHide === undefined) {
		loadOrHide = false;
	}
	//fn
	var cylNo;
	if (loadOrHide == true) {
		cylNo = 0;
	}
	else {
		cylNo = $("#engineTestRecord_cylNum_input").val();
	}
	if (!cylNo || cylNo == 0) {
		$("#engineTestRecord_cylinderNoMessage").show();
		$("#engineTestRecord_healthChecksDataDiv").hide();
		if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
			document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
		}
	} else {
		$("#engineTestRecord_cylinderNoMessage").hide();
		$("#engineTestRecord_healthChecksDataDiv").show();
	}
	for (var i = 1; i <= 12; i++) {
		if (i <= cylNo) {
			//show div
			$("#engineTestRecord_cylinderDiv" + i).prop("hidden", false);
			//enable inputs
			$("#engineTestRecord_healthChecksCompPressInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksLeakageInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugCondDropDown" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugFitTorqueInput" + i).prop("disabled", false);
			$("#engineTestRecord_healthChecksPlugGapInput" + i).prop("disabled", false);
		} else {
			$("#engineTestRecord_cylinderDiv" + i).prop("hidden", true);
			$("#engineTestRecord_healthChecksCompPressInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksLeakageInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugCondDropDown" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugFitTorqueInput" + i).prop("disabled", true);
			$("#engineTestRecord_healthChecksPlugGapInput" + i).prop("disabled", true);
		}
	}
	if (document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight) {
		document.getElementById("engineTestRecord_healthChecksAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_healthChecksAccordionPanel").scrollHeight + 20 + "px";
	}
}
function oilSampleInputs(hide) {
	$("#oilSampleDiv").prop("hidden", hide);
}
function oilServiceInputs(hide) {
	$("#oilServiceDiv").prop("hidden", hide);
	$("#engineTestRecord_oilServiceQuantityRemovedInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceQuantityAddedInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceTestNoInput").prop("disabled", hide);
	$("#engineTestRecord_oilServiceTechnicianDropDown").prop("disabled", hide);
}
function healthChecksInputs(hide) {
	$("#healthChecksDiv").prop("hidden", hide);
	$("#engineTestRecord_healthChecksTestNoInput").prop("disabled", hide);
	$("#engineTestRecord_healthChecksTestDetailsInput").prop("disabled", hide);
	//individual/per-cylinder inputs enabled/disabled in cylNo function above
}
function noOilSamples(number) {
    for (var i = 1; i <= 2; i++) {
        if (i <= number) {
            //div
            $("#engineTestRecord_oilSampleDiv" + i).prop("hidden", false);
            //inputs
            $("#engineTestRecord_oilSampleNoInput" + i).prop("disabled", false);
            $("#engineTestRecord_oilSampleTypeDropDown" + i).prop("disabled", false);
            $("#engineTestRecord_oilSampleTimeInput" + i).prop("disabled", false);
            $("#engineTestRecord_oilSampleTestNoInput" + i).prop("disabled", false);
            $("#engineTestRecord_oilSampleTechnicianDropDown" + i).prop("disabled", false);
            //add time
            oilSampleTime(i);
            //hr
            if (i == 2) {
                $("#engineTestRecord_oilSampleHr").prop("hidden", false);
            }
        } else {
            $("#engineTestRecord_oilSampleDiv" + i).prop("hidden", true);
            $("#engineTestRecord_oilSampleNoInput" + i).prop("disabled", true);
            $("#engineTestRecord_oilSampleTypeDropDown" + i).prop("disabled", true);
            $("#engineTestRecord_oilSampleTimeInput" + i).prop("disabled", true);
            $("#engineTestRecord_oilSampleTestNoInput" + i).prop("disabled", true);
            $("#engineTestRecord_oilSampleTechnicianDropDown" + i).prop("disabled", true);
            $("#engineTestRecord_oilSampleHr").prop("hidden", true);
        }
    }
    if (document.getElementById("engineTestRecord_oilSampleAccordionPanel").style.maxHeight) {
        document.getElementById("engineTestRecord_oilSampleAccordionPanel").style.maxHeight = document.getElementById("engineTestRecord_oilSampleAccordionPanel").scrollHeight + 20 + "px";
    }
}

function oilSampleTime(i) {
    $(function () {
        $("#engineTestRecord_oilSampleTimeInput"+i).timepicker({
            timeFormat: 'HH:mm:ss',
            interval: 30,
            minTime: '0',
            maxTime: '23:59',
            defaultTime: 'now',
            startTime: '0',
            dynamic: false,
            dropdown: true,
            scrollbar: true
        });
    });
}

