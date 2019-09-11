//static listeners
function tableListeners(tableName) {
    //##### slider #####
    $("#fS_" + tableName + "RangeSlider").slider({
        range: true,
        min: 0,
        max: 500,
        values: [100, 400],
        value: 250,
        step: 0.01,
        slide: function (event, ui) {
            $("#fS_" + tableName + "RangeValue").html("Value Range: " + ui.values[0] + " to " + ui.values[1]);
        }
    });
    //set initial slider display values
    $("#fS_" + tableName + "RangeValue").html("Value Range: " + $("#fS_" + tableName + "RangeSlider").slider("values", 0) + " to " +
		$("#fS_" + tableName + "RangeSlider").slider("values", 1));

    //##### filter by value or range radio buttons #####
    $("input[type=radio][name=" + tableName + "ValueOrRangeInputs]").on("change", function () {
        var columnNo = $("input[type=radio][name=" + tableName + "FilterInputs]")
			.index($("input[type=radio][name=" + tableName + "FilterInputs]").filter(":checked")) - 1;
        filterDropDown(columnNo, tableName)
    });

    if (tableName == "single" || tableName == "edit" || tableName == "view") {	//to prevent two listeners getting attached to the same event
        //##### accordion menus #####
        //for (var i = 0; i <= 1; i++) {
        var j = 0;
        var accordion = $(".accordionButton").eq(j);
        //let j = i;
        $(accordion).on("click", function () { accordionMenu(j) });
        //  };
    };
    //##### submit/reset buttons #####
    $("#fS_" + tableName + "FilterSubmit").on("click", function () {
        tableFilterSort('filter', tableName);
        accordionMenu(0);
    });
    $("#fS_" + tableName + "FilterReset").on("click", function () {
        tableFilterSort('resetFilter', tableName);
        accordionMenu(0);
    });
    //##### filter radio buttons #####
    $("#" + tableName + "Filter").on("click", "#" + tableName + "Default", function () {
        filterDropDownHide(tableName);
    });
};

function tableListenersOilCoolant() {
    $("#editButton").on("click", function () {
        showEditOnly();
    });

    // for (var i = 0; i <= 1; i++) {
    var j = 0;
    var accordion = $(".accordionButton").eq(j);
    //let j = i;
    $(accordion).on("click", function () { accordionMenu(j) });
    // }

    $("#fS_editFilterSubmit").on("click", function () {
        tableFilterSort('filter', "edit");
        accordionMenu(0);
    });
    $("#fS_editFilterReset").on("click", function () {
        tableFilterSort('resetFilter', "edit");
        accordionMenu(0);
    });

    $("#editFilter").on("click", "#editDefault", function () {
        filterDropDownHide("edit");
    });
};

//function to generate sort/filter options
function generateSortFilter(tableName, sort) {
    if (sort === undefined) {
        sort = false;
    }
    //get table element
    var table = $("#" + tableName + "Table")[0];
    //get sort and filter div inner html
    if (sort == true) {
        var sortHtml = $("#" + tableName + "Sort").html();
    }
    var filterHtml = $("#" + tableName + "Filter").html();
    for (var i = 0; i < table.rows[0].cells.length; i++) {
        //get value
        var header = table.rows[0].cells[i].innerHTML;
        if (header != "Link") {
            //remove % signs
            //header = header.replace("%", "PCT");
            //add html and set
            if (sort == true) {
                sortHtml += "<label><input class=\"filterSortRadio\" name=\"" + tableName + "SortInputs\" type=\"radio\" value=\"" + header + "\" />" + header + "</label><br />";
                $("#" + tableName + "Sort").html(sortHtml);
            }
            filterHtml += "<label><input class=\"filterSortRadio\" id=\"" + tableName + header.replace(/ /g, "") + "\" name=\"" + tableName + "FilterInputs\" type=\"radio\" value=\"" + header + "\" />" + header.replace(/^ /, "") + "</label > <br />";
            $("#" + tableName + "Filter").html(filterHtml);
        }
    }
    //add listeners to the (filtering) radio buttons to make dropdowns appear/change dropdown values
    setTimeout(function () {

        // encapsulates js:ie fuckwittery
        var ieCells = table.getElementsByTagName('TH');
        var funcs = [];

        for (var loc_i = 0; loc_i < ieCells.length; loc_i++) {
            (function (i) {
                funcs[i] = function () {
                    var header = ieCells[i].innerHTML;
                    header = header.replace("%", "PCT");
                    $("#" + tableName + "Filter").on("click", "#" + tableName + header.replace(/ /g, ""), function () {
                        //filter by range check (value is/is not a number)
                        var allowFilterByRange = filterByRange(i, tableName);
                        //if filtering by range is allowed, show an option to do so
                        filterType(tableName, allowFilterByRange);
                        //filter values
                        filterDropDown(i, tableName);
                    });
                }
            })(loc_i);
        };

        for (var j = 0; j < ieCells.length; j++) {
            funcs[j]();
        };

        //for (var i = 0; i < table.rows[0].cells.length; i++) {
        //    //add listener for (filter) radio buttons
        //    var header = table.rows[0].cells[i].innerHTML;
        //    header = header.replace("%", "PCT");
        //    let j = i;
        //    $("#" + tableName + "Filter").on("click", "#" + tableName + header.replace(/ /g, ""), function () {
        //        //filter by range check (value is/is not a number)
        //        var allowFilterByRange = filterByRange(j, tableName);
        //        //if filtering by range is allowed, show an option to do so
        //        filterType(tableName, allowFilterByRange);
        //        //filter values
        //        filterDropDown(j, tableName);
        //    });
        //} 

    }, 1000);

    //add listeners to the table headers such that you can sort table by clicking on them
    addHeaderListeners(tableName, "ASC");
};

//add table listeners
function addHeaderListeners(tableName) {
    var table = $("#" + tableName + "Table")[0];
    var ieCells = table.getElementsByTagName('TH');
    var funcs = [];

    for (var loc_i = 0; loc_i < ieCells.length; loc_i++) {
        (function (i) {
            funcs[i] = function () {
                $(ieCells[i]).on("click", function () {
                    //sort the table
                    tableFilterSort('sort', tableName, $(this).html());
                });
            }
        })(loc_i);
    };

    //for (var i = 0; i < ieCells.length; i++) {
    //    let j = i;
    //    $(ieCells[j]).on("click", function () {
    //        //sort the table
    //        tableFilterSort('sort', tableName, $(this).html());
    //    });
    //}

    for (var j = 0; j < ieCells.length; j++) {
        funcs[j]();
    };
};

function filterType(tableName, allowFilterByRange) {
    var container = $("#fS_" + tableName + "ValueOrRange")[0];
    //hide/unhide container
    if (allowFilterByRange) {
        $(container).show();
    }
    else {
        $("input[type=radio][name=" + tableName + "ValueOrRangeInputs]")
			.filter("[value=value]").prop("checked", true);
        $(container).hide();
    }
};

//function to show filter value dropdown or range selector
function filterDropDown(columnNo, tableName) {
    //get html elements
    var filterType = $("input[type=radio][name=" + tableName + "ValueOrRangeInputs]:checked").val();
    var table = $("#" + tableName + 'Table')[0];
    var container = $("#fS_" + tableName + "ValueSelection")[0];
    var valueContainer = $("#fS_" + tableName + "Value")[0];
    var rangeContainer = $("#fS_" + tableName + "Range")[0];
    //show container
    $(container).show();
    //value
    if (filterType == "value") {
        //hide range div
        $(rangeContainer).hide();
        //unhide value div
        $(valueContainer).show();
        //clear old dropdown options
        var dropdown = $("#fS_" + tableName + "Select")[0];
        for (var x = dropdown.options.length - 1; x >= 0; x--) {
            dropdown.remove(x)
        }
        //add new options to dropdown (from table)
        var options = [];
        var i = 0;
        for (var r = 1, n = table.rows.length; r < n; r++) {
            var value = table.rows[r].cells[columnNo].innerHTML;
            //check if value is already displayed
            if (arrayContains(options, value) != true) {
                //if not, add to array
                options[i] = value;
                i++;
            }
        }
        //sort array in numerical/alphabetical order
        options.sort(naturalCompare);
        for (var u = 0; u < options.length; u++) {
            //create dropdown option
            var valueOption = document.createElement('option');
            valueOption.text = options[u];
            valueOption.value = options[u];
            dropdown.add(valueOption);
        }
        //remove submit button event listener and add a new one
        $("#fS_" + tableName + "FilterSubmit").off("click");
        $("#fS_" + tableName + "FilterSubmit").on("click", function () {
            tableFilterSort('filter', tableName);
            accordionMenu(0);
        });
    }
        //range
    else if (filterType == "range") {
        //hide value div
        $(valueContainer).hide();
        //show range div
        $(rangeContainer).show();
        //set slider values based on table column values
        //get values
        var options = [];
        var i = 0;
        for (var r = 1, n = table.rows.length; r < n; r++) {
            var value = table.rows[r].cells[columnNo].innerHTML;
            if (arrayContains(options, value) != true) {
                options[i] = value;
                i++;
            }
        }
        //sort
        options.sort(naturalCompare);
        //get largest and smallest values
        var minVal = options[0];
        var maxVal = options[options.length - 1];
        //change slider min and max values
        $("#fS_" + tableName + "RangeSlider").slider("option", "min", Number(minVal));
        $("#fS_" + tableName + "RangeSlider").slider("option", "max", Number(maxVal));
        $("#fS_" + tableName + "RangeSlider").slider("option", "values", [Number(minVal), Number(maxVal)]);
        //change slider increments based on values in column
        $("#fS_" + tableName + "RangeSlider").slider("option", "step",
		//	(1 / (1 * Math.pow(10, minVal.includes(".") ? minVal.split(".")[1].length : 0))));
        	(1 / (1 * Math.pow(10, minVal.indexOf(".") >= 0 ? minVal.split(".")[1].length : 0))));
        //set initial slider display value
        $("#fS_" + tableName + "RangeValue").html("Value Range: " + $("#fS_" + tableName + "RangeSlider").slider("values", 0) + " to " +
			$("#fS_" + tableName + "RangeSlider").slider("values", 1));
        //remove old submit button listener and add a new one instead
        $("#fS_" + tableName + "FilterSubmit").off("click");
        $("#fS_" + tableName + "FilterSubmit").on("click", function () {
            tableFilterSort('filterByRange', tableName);
            accordionMenu(0);
        });
    }
};
function filterDropDownHide(tableName) {
    var container = $("#fS_" + tableName + "ValueSelection")[0];
    var valueOrRangeDiv = $("#fS_" + tableName + "ValueOrRange")[0];
    var valueDiv = $("#fS_" + tableName + "Value")[0];
    var rangeDiv = $("#fS_" + tableName + "Range")[0];
    $(container).hide();
    $(valueOrRangeDiv).hide();
    $(valueDiv).hide();
    $(rangeDiv).hide();
};

//filtering functions
function arrayContains(array, value) {
    var i = array.length;
    while (i--) {
        if (array[i] === value) {
            return true;
        }
    }
    return false;
};
function naturalCompare(a, b) { //sort arrays of numbers or strings using regular expressions --> no, i don't know how it works either
    var ax = [], bx = [];
    a.replace(/(\d+)|(\D+)/g, function (_, $1, $2) { ax.push([$1 || Infinity, $2 || ""]) });
    b.replace(/(\d+)|(\D+)/g, function (_, $1, $2) { bx.push([$1 || Infinity, $2 || ""]) });
    while (ax.length && bx.length) {
        var an = ax.shift();
        var bn = bx.shift();
        var nn = (an[0] - bn[0]) || an[1].localeCompare(bn[1]);
        if (nn) return nn;
    }
    return ax.length - bx.length;
};

//filtering by a range of values
function filterByRange(columnNo, tableName) {
    var allowFilterByRange = true;
    //get first value from column and check if it's a number --> either allow or disallow sorting by range
    var table = $("#" + tableName + "Table")[0];

    // Toms Bit
    var rowCount = table.rows.length;
    var funcs = [];

    for (var loc_i = 0; loc_i < rowCount; loc_i++) {
        (function (i) {
            funcs[i] = function () {
                var firstCol = $(table.rows[i].cells[columnNo])[0];
                var firstColumnVal = $(firstCol).html();
                if (isNaN(firstColumnVal)) {
                    allowFilterByRange = false;
                    //break
                }
            }
        })(loc_i);
    };

    //for (var i = 1; i < rowCount; i++) {
    //    let j = i;
    //    var firstCol = $(table.rows[j].cells[columnNo])[0];
    //    var firstColumnVal = $(firstCol).html();
    //    if (isNaN(firstColumnVal)) {
    //        allowFilterByRange = false;
    //        break;
    //    }
    //};
    for (var j = 0; j < rowCount; j++) {
        funcs[j]();
    };
    // Toms Bit

    //var firstCol = $(table.rows[1].cells[columnNo])[0];
    //var firstColumnVal = $(firstCol).html();
    //if (!Number.isNaN(firstColumnVal)) {
    //    allowFilterByRange = true;
    //}
    return allowFilterByRange;
};

//decimal places
Number.prototype.noDecimalPlaces = function () {
    if (Math.floor(this.valueOf()) === this.valueOf()) return 0;
    return this.toString().split(".")[1].length || 0;
};