function conditionalAutoFill(formArea, target, condition1, componentNo) {
	//elements and values
	var targetElementName;
	var condition1ElementName;
	if (componentNo != null && componentNo > 0) {
		targetElementName = "#" + formArea + "_" + target + componentNo + "_input";
		condition1ElementName = "#" + formArea + "_" + condition1 + componentNo + "_dropDown";
	} else {
		targetElementName = "#" + formArea + "_" + target + "_input";
		condition1ElementName = "#" + formArea + "_" + condition1 + "_dropDown";
	}
	var condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
	var maxComponentNo = maxComponentNoFn(formArea);

	//ajax call setup
	var pathname = window.location.pathname;
	var handler = "?handler=AJAX";
	var actionpath = pathname + handler;

	//ajax call
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'POST',
		headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
		data: {
			type: "autoFill",
			target: formArea + "_" + target,
			condition1: condition1Value,
			condition2: null,
			componentNo: componentNo,
			maxComponentNo: maxComponentNo
		},
		success: function (data) {
			$(targetElementName).prop("disabled", false);
			$(targetElementName).val(data);
		},
		error: function () {
			alert("AJAX Request Failed");
		}
	});
}

function conditionalDropDown(formArea, target, condition1, condition2, condition3, componentNo) {
	//get target and condition element names and values
	var targetElementName;
	var condition1ElementName;
	var condition2ElementName;
	var condition3ElementName;
	if (componentNo != null && componentNo > 0) {
		targetElementName = "#" + formArea + "_" + target + componentNo + "_dropDown";
		condition1ElementName = "#" + formArea + "_" + condition1 + componentNo + "_dropDown";
		condition2ElementName = "#" + formArea + "_" + condition2 + componentNo + "_dropDown";
		condition3ElementName = "#" + formArea + "_" + condition3 + componentNo + "_dropDown";
	} else {
		targetElementName = "#" + formArea + "_" + target + "_dropDown";
		condition1ElementName = "#" + formArea + "_" + condition1 + "_dropDown";
		condition2ElementName = "#" + formArea + "_" + condition2 + "_dropDown";
		condition3ElementName = "#" + formArea + "_" + condition3 + "_dropDown";
	}

	//special case --> injector type
	if (formArea == "engineConfig_injector" && condition1 == "type") {
		condition1ElementName = "#engineConfig_injector_type_dropDown";
	}

	var condition1Value = $(condition1ElementName).children("option").filter(":selected").text();
	var condition2Value;
	if (condition2 != null) {
		condition2Value = $(condition2ElementName).children("option").filter(":selected").text();
	}
	var condition3Value;
	if (condition3 != null) {
		condition3Value = $(condition3ElementName).children("option").filter(":selected").text();
	}
	var maxComponentNo = maxComponentNoFn(formArea);

	//ajax call vars
	var pathname = window.location.pathname;
	var handler = "?handler=AJAX";
	var actionpath = pathname + handler;

	//ajax call
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'POST',
		headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
		data: {
			type: "dropDown",
			target: formArea + "_" + target,
			condition1: condition1Value,
			condition2: condition2Value,
			condition3: condition3Value,
			componentNo: componentNo,
			maxComponentNo: maxComponentNo
		},
		success: function (data) {
			$(targetElementName).prop("disabled", false);
			$(targetElementName).html(data);
			//conditionalDropDownFormatting(formArea, target, componentNo);
		},
		error: function () {
			alert("AJAX Request Failed, Contact Support");
		}
	});
}

function maxComponentNoFn(formArea) {
	var maxComponentNo;
	switch (formArea) {
		case "engineConfig_head":
			maxComponentNo = $("input:radio[name='Head_Count.Count']:checked").val();
			break;
		case "engineConfig_cam":
			maxComponentNo = $("input:radio[name='Cam_Count.Count']:checked").val();
			break;
		case "engineConfig_piston":
			//same as cylinderNo
			maxComponentNo = $("#engineConfig_cylinders").val();
			break;
		case "engineConfig_injector":
			//cylinderNo * injectors per cylinder
			var cylNo = $("#engineConfig_cylinders").val();
			var perCyl = $("input:radio[name='Injector_ConfigData.PerCylinder']:checked").val();
			if (!cylNo) {
				maxComponentNo = perCyl;
			} else {
				maxComponentNo = cylNo * perCyl;
			}			
			break;
		case "engineConfig_boost":
			maxComponentNo = $("input:radio[name='Boost_Count.Count']:checked").val();
			break;
		default:
			maxComponentNo = 0;
			break;
	}
	return maxComponentNo;
}

function redirect(type) {
	//call server-side page handler then redirect to another page --> allows setting of session variables etc. at same time
	var component;
	switch (type) {
		case "engineConfig_head":
			component = "Head";
			break;
		case "engineConfig_cam":
			component = "Cam";
			break;
		case "engineConfig_piston":
			component = "Piston";
			break;
		case "engineConfig_injector":
			component = "Injector";
			break;
		case "engineConfig_boost":
			component = "Boost";
			break;
	}
	window.open("/Services/EngineComponents/" + component + "/New" + component + "_EnterMenu", "_blank");
	var pathname = window.location.pathname;
	var handler = "?handler=AJAXRedirect";
	var actionpath = pathname + handler;
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'POST',
		headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
		data: {
			type: type
		},
		error: function () {
			alert("AJAX Request Failed");
		}
	});
}

function tableFilterSort(method, table) {
	//programatic
	var col = null;
	var value = null;
	if (method == "filterRow") {
		switch (table) {
			case "update":
				col = $("input[name='Update_Filter.Type']:checked").val();
				value = $("#updatefilter_value_select").val();
				break;
			case "edit":
				col = $("input[name='Edit_Filter.Type']:checked").val();
				value = $("#editfilter_value_select").val();
				break;
			default:
				col = $("input[name='Filter_Inputs.Type']:checked").val();
				value = $("#filter_value_select").val();
				break;
		}
	}
	else if (method == "sort") {
		col = $("input[name='Sort_Inputs.Type']:checked").val();
		value = $("input[name='Sort_Inputs.Order']:checked").val();
	}
	else if (method == "filterColumn") {

	}
	var pathname = window.location.pathname;
	var handler = "?handler=BuildTable";
	var actionpath = pathname + handler;
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'POST',
		headers: { "RequestVerificationToken": $('input[name="__RequestVerificationToken"]').val() },
		data: {
			method: method,
			col: col,
			value: value,
			table: table
		},
		success: function (data) {
			var dataArr = $.parseJSON(data);
			switch (table) {
				case "update":
					$("#updatetable").html(dataArr[0]);
					$("#filterRowUpdateString").html(dataArr[1]);
					if (method == "resetFilterRow") {
						$("input[name='Update_Filter.Type']").val(["default"]);
						filterInputHideAll('updatefilter_value_container');
					}
					break;
				case "edit":
					$("#edittable").html(dataArr[0]);
					$("#filterRowEditString").html(dataArr[1]);
					if (method == "resetFilterRow") {
						$("input[name='Edit_Filter.Type']").val(["default"]);
						filterInputHideAll('editfilter_value_container');
					}
					break;
					break;
				default:
					$("#viewmenu_table").html(dataArr[0]);
					if (method == "filterRow" || method == "resetFilterRow") {
						$("#filterRowString").html(dataArr[1]);
						if (method == "resetFilterRow") {
							$("input[name='Filter_Inputs.Type']").val(["default"]);
							filterInputHideAll('filter_value_container');
						}
					}
					else if (method == "sort" || method == "resetSort") {
						$("#sortString").html(dataArr[1]);
						if (method == "resetSort") {
							$("input[name='Sort_Inputs.Type']").val(["default"]);
						}
					}
					else if (method == "filterColumn" || method == "resetFilterColumn") {
						$("#filterColumnString").html(dataArr[1]);
						//checked
					}
					break;
			}
		},
		error: function () {
			alert("AJAX Request Failed");
		}
	});
}