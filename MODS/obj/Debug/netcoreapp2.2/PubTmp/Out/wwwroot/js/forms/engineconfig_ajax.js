function conditionalDropDown(target, cond1, cond2, iboost, load = false) {
	//get target and conditions
	var cond1_element;
	var cond1_value;
	var cond2_element;
	var cond2_value;
	var target_element;
	switch (target) {
		case "boostcust":
			cond1_element = document.getElementById("boost" + iboost + "type");
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			//cond2 null
			target_element = document.getElementById("boost" + iboost + "cust");
			break;
		case "boostsn":
			cond1_element = document.getElementById("boost" + iboost + "type");
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			cond2_element = document.getElementById("boost" + iboost + "cust");
			cond2_value = $(cond2_element).val();
			target_element = document.getElementById("boost" + iboost + "sn");
			break;
		default:
			cond1_element = document.getElementById(cond1);
			cond1_value = cond1_element.options[cond1_element.selectedIndex].text;
			if (cond2 != null) {
				cond2_element = cond2_element = document.getElementById(cond2);
				cond2_value = cond2_element.options[cond2_element.selectedIndex].text;
			} else {
				cond2_value = null;
			}
			target_element = document.getElementById(target);
			break;
	}
	var maximum_boostno = $("input:radio[name='Boost_No.Number']:checked").val()
	//ajax call vars
	var pathname = window.location.pathname;
	var handler = "?handler=ConditionalDD";
	var actionpath = pathname + handler;
	//jquery ajax call
	$.ajax({
		dataType: 'json',
		url: actionpath,
		type: 'GET',
		//data as { parameter: value }
		data: {
			type: target,	//make sure target value (html element id of target) is same as switch/case statement value on server side
			condition1: cond1_value,
			condition2: cond2_value,
			boostno: iboost,
			maxboost: maximum_boostno,
			loadbool: load
		},
		//send verification token
		beforeSend: function (xhr) {
			xhr.setRequestHeader("XSRF-TOKEN",
				$('input:hidden[name="__RequestVerificationToken"]').val());
		},
		success: function (data) {
			//set data as html (even if null --> no options)
			target_element.removeAttribute("disabled");
			$(target_element).html(data);
			target_element.activate;
			switch (target) {	//ensure inputs depending on output of null dropdowns are cleared too, enable menu options as required
				case "oiltype":
					document.getElementById("oilgrade").innerHTML = null;
					break;
				case "boostcust":
					$("input:radio[name='boost" + iboost + "_pnchoice'][value='existing']").prop("checked", true);
					$(".boost" + iboost + "_pnchoice_radio").prop("disabled", false);
					$("#boost" + iboost + "existing_pn_label").css({ "color": "black" });
					$("#boost" + iboost + "new_pn_label").css({ "color": "black" });
					document.getElementById("boost" + iboost + "sn").innerHTML = null;
					break;
				case "boostsn":
					$("input:radio[name='boost" + iboost + "_snchoice'][value='existing']").prop("checked", true);
					$(".boost" + iboost + "_snchoice_radio").prop("disabled", false);
					$("#boost" + iboost + "existing_sn_label").css({ "color": "black" });
					$("#boost" + iboost + "new_sn_label").css({ "color": "black" });
					break;
				default:
					break;
			}
		},
		error: function () {
			alert("AJAX Request Failed, Contact Support");
		}
	});
}